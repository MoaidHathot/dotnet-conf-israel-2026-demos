#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Resets the demos to a clean state: stops leftover demo processes, restores every demo file,
    removes generated files and clears the environment variables the demos set.

.DESCRIPTION
    Run it from the terminal you present from, before the talk and between demos:

        ./reset.ps1          (from the demo folder)
        ../reset.ps1         (from inside a topic folder)

    1. Stops leftover demo processes:
         - file-based apps started from these demo folders that are still running, for example the
           web app from folder 04 still holding port 5050, or a step still waiting for Enter;
         - the 'ping 127.0.0.1' processes that the Process demos (folder 05) start;
         - MCP servers from folder 16 whose client didn't shut them down.
    2. Restores every demo file to its committed state. Nothing is thrown away: local changes
       (live edits, 'dotnet format', 'dotnet reference add', ...) are saved with 'git stash',
       so 'git stash pop' brings them back.
    3. Removes generated files: *.log files (Tee-Object in folder 15) and 'artifacts' folders
       ('dotnet publish' or 'dotnet pack' of a file-based app). Also removes folder 16's tools
       (MiddleEarth.Palantir*) from the NuGet cache, so the next 'dnx' downloads them again: the
       old approval prompt in folder 16, step 01, only appears for tools that aren't cached.
    4. Rebuilds what the reset touched, so nothing compiles on stage: the restored steps,
       libs/Palantir.dll (used by '#:include libs/Palantir.dll') when it's missing or its source was restored,
       and folder 16's packages in nupkg/ when they're missing or their sources were restored.
    5. Clears the environment variables the demos set in the session, for example DOTNET_CLI_ENABLEAOT
       (fast launch demo) or RING_BEARER (the 'old way' before 'dotnet run -e'). This only affects your
       session when you run the script directly (./reset.ps1), not through 'pwsh -File'.
    6. Switches the console to UTF-8, so the Dumpify tables look the same on every run. In a legacy code
       page (for example 437) Dumpify falls back to square borders, and since .NET 11's fast launch path
       keeps the console's code page while the managed 'dotnet run' path switches to UTF-8, the tables
       would change shape between runs.

.PARAMETER Prewarm
    Also run ./prewarm.ps1 at the end: rebuild and verify every step (takes several minutes).

.EXAMPLE
    ./reset.ps1

.EXAMPLE
    ./reset.ps1 -WhatIf
    Shows what would be stopped, restored, removed, rebuilt and cleared, without doing any of it.

.EXAMPLE
    ./reset.ps1 -Prewarm
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [switch]$Prewarm
)

$ErrorActionPreference = 'Stop'
$demoRoot = $PSScriptRoot
$includeFolder = Join-Path $demoRoot '02 - File-based Apps - Include'
$palantirSource = '02 - File-based Apps - Include/lib/Palantir.cs'
$toolsFolderName = '16 - dnx and .NET Tools'
$toolsFolder = Join-Path $demoRoot $toolsFolderName
$dnxPackageIds = @('middleearth.palantir', 'middleearth.palantir.mcp')
$demoPort = 5050
$demoVariables = @(
    'RING_BEARER', 'DESTINATION', 'QUEST',
    'FORCE_COLOR', 'NO_COLOR', 'DOTNET_SYSTEM_CONSOLE_ALLOW_ANSI_COLOR_REDIRECTION',
    'DOTNET_CLI_ENABLEAOT', 'DOTNET_LAUNCH_PROFILE'
)

$demoFolders = @(Get-ChildItem -LiteralPath $demoRoot -Directory | Sort-Object Name)
$stepNames = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
foreach ($folder in $demoFolders) {
    foreach ($step in Get-ChildItem -LiteralPath $folder.FullName -Filter *.cs -File) {
        [void]$stepNames.Add($step.BaseName)
    }
}

Write-Host 'Stopping leftover demo processes...' -ForegroundColor Cyan
$runfileCache = Join-Path ([System.IO.Path]::GetTempPath()) 'dotnet' 'runfile'
$demoApps = @(Get-Process | Where-Object {
        $_.ProcessName -match '^\d\d - ' -and
        $_.Path -and
        $_.Path.StartsWith($runfileCache, [System.StringComparison]::OrdinalIgnoreCase) -and
        $stepNames.Contains([System.IO.Path]::GetFileNameWithoutExtension($_.Path))
    })

foreach ($app in $demoApps) {
    $description = "$($app.ProcessName) (PID $($app.Id))"
    if ($PSCmdlet.ShouldProcess($description, 'Stop demo app')) {
        Stop-Process -Id $app.Id -Force -ErrorAction SilentlyContinue
        Write-Host "  stopped $description"
    }
}

if ($demoApps.Count -gt 0 -and -not $WhatIfPreference) {
    Start-Sleep -Milliseconds 500
}

$pings = @(Get-Process -Name ping -ErrorAction SilentlyContinue | Where-Object { $_.CommandLine -match '127\.0\.0\.1' })
foreach ($ping in $pings) {
    $description = "$($ping.ProcessName) (PID $($ping.Id)): $($ping.CommandLine)"
    if ($PSCmdlet.ShouldProcess($description, 'Stop demo ping')) {
        Stop-Process -Id $ping.Id -Force -ErrorAction SilentlyContinue
        Write-Host "  stopped $description"
    }
}

$mcpServers = @(Get-Process -Name dotnet -ErrorAction SilentlyContinue | Where-Object { $_.CommandLine -match 'middleearth\.palantir\.mcp' })
foreach ($server in $mcpServers) {
    $description = "MCP server (PID $($server.Id))"
    if ($PSCmdlet.ShouldProcess($description, 'Stop demo MCP server')) {
        Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue
        Write-Host "  stopped $description"
    }
}

if ($demoApps.Count + $pings.Count + $mcpServers.Count -eq 0) {
    Write-Host '  nothing running'
}

if (-not $WhatIfPreference -and (Get-Command Get-NetTCPConnection -ErrorAction SilentlyContinue)) {
    $listener = Get-NetTCPConnection -LocalPort $demoPort -State Listen -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($listener) {
        $owner = Get-Process -Id $listener.OwningProcess -ErrorAction SilentlyContinue
        Write-Warning "Port $demoPort (used by the web demo in folder 04) is still in use by $($owner.ProcessName) (PID $($listener.OwningProcess))."
    }
}

Write-Host 'Restoring demo files...' -ForegroundColor Cyan
$changed = @()
if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    Write-Warning 'git was not found, so the demo files were not restored.'
}
elseif (-not (git -C $demoRoot ls-files -- .)) {
    Write-Warning 'The demo files are not committed yet, so there is no committed state to restore. Commit them first.'
}
else {
    $changed = @(git -C $demoRoot -c core.safecrlf=false diff HEAD --name-only --relative -- .)
    if ($changed.Count -eq 0) {
        Write-Host '  nothing to restore'
    }
    elseif ($PSCmdlet.ShouldProcess(($changed -join ', '), 'Restore (changes are saved with git stash)')) {
        $message = "demo-reset $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')"
        git -C $demoRoot -c core.safecrlf=false stash push --quiet --message $message -- . | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw 'git stash failed, nothing was restored.'
        }

        foreach ($file in $changed) {
            Write-Host "  restored $file"
        }

        Write-Host "  your changes are saved in git stash '$message'. Bring them back with: git stash pop" -ForegroundColor Yellow
    }

    foreach ($file in @(git -C $demoRoot ls-files --others --exclude-standard -- .)) {
        Write-Host "  left alone (not committed): $file" -ForegroundColor Yellow
    }
}

Write-Host 'Removing generated files...' -ForegroundColor Cyan
$generated = @(
    foreach ($folder in $demoFolders) {
        Get-ChildItem -LiteralPath $folder.FullName -Filter *.log -File
        Get-ChildItem -LiteralPath $folder.FullName -Filter artifacts -Directory
    }
)

foreach ($item in $generated) {
    $relativePath = [System.IO.Path]::GetRelativePath($demoRoot, $item.FullName)
    if ($PSCmdlet.ShouldProcess($relativePath, 'Remove')) {
        Remove-Item -LiteralPath $item.FullName -Recurse -Force
        Write-Host "  removed $relativePath"
    }
}

if ($generated.Count -eq 0) {
    Write-Host '  nothing to remove'
}

Write-Host 'Removing the dnx demo tools from the NuGet cache...' -ForegroundColor Cyan
$globalPackages = "$(dotnet nuget locals global-packages --list 2>$null)" -replace '^global-packages:\s*', ''
if (-not $globalPackages -or -not (Test-Path -LiteralPath $globalPackages)) {
    $globalPackages = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path $HOME '.nuget' 'packages' }
}

$cachedTools = @(foreach ($id in $dnxPackageIds) { Get-Item -LiteralPath (Join-Path $globalPackages $id) -ErrorAction SilentlyContinue })
foreach ($tool in $cachedTools) {
    if ($PSCmdlet.ShouldProcess($tool.FullName, 'Remove from the NuGet cache')) {
        Remove-Item -LiteralPath $tool.FullName -Recurse -Force
        Write-Host "  removed $($tool.Name), so the next dnx downloads it again"
    }
}

if ($cachedTools.Count -eq 0) {
    Write-Host '  nothing cached'
}

Write-Host 'Rebuilding...' -ForegroundColor Cyan
$palantirDll = Join-Path $includeFolder 'libs' 'Palantir.dll'
$buildPalantir = (-not (Test-Path -LiteralPath $palantirDll)) -or ($changed -contains $palantirSource)
$stepsToBuild = @($changed | Where-Object { $_ -match '^[^/]+/[^/]+\.cs$' -and $_ -notmatch ' - error\.cs$' })

if ($buildPalantir -and $PSCmdlet.ShouldProcess('02 - File-based Apps - Include/libs/Palantir.dll', 'Build from lib/Palantir.cs')) {
    dotnet build (Join-Path $includeFolder 'lib' 'Palantir.cs') --output (Join-Path $includeFolder 'libs') | Out-Null
    if ($LASTEXITCODE -eq 0) {
        Write-Host '  built 02 - File-based Apps - Include/libs/Palantir.dll'
    }
    else {
        Write-Warning 'Failed to build lib/Palantir.cs into libs/.'
    }
}

foreach ($file in $stepsToBuild) {
    $folderName, $stepName = $file -split '/', 2
    $stepFolder = Join-Path $demoRoot $folderName
    if ($PSCmdlet.ShouldProcess($file, 'Build')) {
        Push-Location -LiteralPath $stepFolder
        try {
            dotnet build $stepName | Out-Null
            if ($LASTEXITCODE -eq 0) {
                Write-Host "  built $file"
            }
            else {
                Write-Warning "Failed to build $file."
            }
        }
        finally {
            Pop-Location
        }
    }
}

$packages = @(
    @{ Source = '00 - Tool - 00 - palantir.cs'; Package = 'MiddleEarth.Palantir.1.0.0.nupkg'; Changed = $changed -contains "$toolsFolderName/00 - Tool - 00 - palantir.cs" },
    @{ Source = 'Palantir.Mcp'; Package = 'MiddleEarth.Palantir.Mcp.1.0.0.nupkg'; Changed = @($changed | Where-Object { $_.StartsWith("$toolsFolderName/Palantir.Mcp/") }).Count -gt 0 }
)
$packagesToPack = @($packages | Where-Object { $_.Changed -or -not (Test-Path -LiteralPath (Join-Path $toolsFolder 'nupkg' $_.Package)) })
foreach ($package in $packagesToPack) {
    if ($PSCmdlet.ShouldProcess("$toolsFolderName/nupkg/$($package.Package)", "Pack from $($package.Source)")) {
        Push-Location -LiteralPath $toolsFolder
        try {
            dotnet pack $package.Source --output nupkg | Out-Null
            if ($LASTEXITCODE -eq 0) {
                Write-Host "  packed $toolsFolderName/nupkg/$($package.Package)"
            }
            else {
                Write-Warning "Failed to pack $($package.Source)."
            }
        }
        finally {
            Pop-Location
        }
    }
}

if (-not $buildPalantir -and $stepsToBuild.Count -eq 0 -and $packagesToPack.Count -eq 0) {
    Write-Host '  nothing to rebuild'
}

Write-Host 'Clearing demo environment variables...' -ForegroundColor Cyan
$setVariables = @($demoVariables | ForEach-Object { Get-Item -LiteralPath "Env:$_" -ErrorAction SilentlyContinue })
foreach ($variable in $setVariables) {
    if ($PSCmdlet.ShouldProcess("`$env:$($variable.Name) = '$($variable.Value)'", 'Remove environment variable')) {
        Remove-Item -LiteralPath "Env:$($variable.Name)"
        Write-Host "  cleared `$env:$($variable.Name) (was '$($variable.Value)')"
    }
}

if ($setVariables.Count -eq 0) {
    Write-Host '  nothing to clear'
}

Write-Host 'Checking the console encoding...' -ForegroundColor Cyan
$codePage = [Console]::OutputEncoding.CodePage
if ($codePage -eq 65001) {
    Write-Host '  already UTF-8'
}
elseif ($PSCmdlet.ShouldProcess("console output code page $codePage", 'Switch to UTF-8 (65001)')) {
    try {
        [Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
        Write-Host "  switched from code page $codePage to UTF-8, so Dumpify draws the same tables on every run"
    }
    catch {
        Write-Warning "Couldn't switch the console to UTF-8: $($_.Exception.Message)"
    }
}

if ($Prewarm -and $PSCmdlet.ShouldProcess('every demo step', 'Run prewarm.ps1')) {
    & (Join-Path $demoRoot 'prewarm.ps1')
    exit $LASTEXITCODE
}

if (-not $WhatIfPreference) {
    Write-Host ''
    Write-Host 'Demos are reset and ready.' -ForegroundColor Green
}

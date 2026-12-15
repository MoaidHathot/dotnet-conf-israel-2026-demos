#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Builds every demo step once, so nothing compiles (or restores packages) on stage,
    and verifies that every step still behaves the way the README says it does.

.DESCRIPTION
    Every top-level *.cs file inside a demo folder is a runnable step (a file-based app).
    Files in sub-folders (Models/, Helpers/, lib/, Men/, ...) are pulled in by the steps
    through #:include, #:ref or #:project, and are never built on their own.

    For folder 16 (dnx), it also packs the demo tool and the MCP server into the local feed
    (16 - dnx and .NET Tools/nupkg/), and checks the machine: the SDKs that Bree/ and Moria/
    pin, and that 'dotnet new mcpserver' isn't ambiguous. Problems there are reported as stage
    warnings. It never runs dnx, so the tools stay out of the NuGet cache (folder 16, step 01).

    Naming convention that this script verifies:
      "... - error.cs"    must FAIL to compile (the error is the point of the step)
      "... - warning.cs"  must compile AND report at least one warning
      anything else       must compile without warnings (dotnet run prints warnings on stage)

.PARAMETER Filter
    Only process demo folders that match this wildcard, for example '0[0-5]*' for the core demos.

.EXAMPLE
    ./prewarm.ps1

.EXAMPLE
    ./prewarm.ps1 -Filter '02*'
#>
param(
    [string]$Filter = '*'
)

$ErrorActionPreference = 'Stop'
$demoRoot = $PSScriptRoot

$includeFolder = Join-Path $demoRoot '02 - File-based Apps - Include'
Write-Host 'Building lib/Palantir.cs into libs/ (used by "#:include libs/Palantir.dll")...'
dotnet build (Join-Path $includeFolder 'lib/Palantir.cs') --output (Join-Path $includeFolder 'libs') | Out-Null
if ($LASTEXITCODE -ne 0) {
    throw 'Failed to build lib/Palantir.cs'
}

$stageWarnings = [System.Collections.Generic.List[string]]::new()
$toolsFolderName = '16 - dnx and .NET Tools'
if ($toolsFolderName -like $Filter) {
    $toolsFolder = Join-Path $demoRoot $toolsFolderName
    Write-Host "Packing the dnx demo packages into $toolsFolderName/nupkg/..."
    Push-Location -LiteralPath $toolsFolder
    try {
        dotnet pack '00 - Tool - 00 - palantir.cs' --output nupkg | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw 'Failed to pack 00 - Tool - 00 - palantir.cs'
        }

        dotnet pack Palantir.Mcp --output nupkg | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw 'Failed to pack Palantir.Mcp'
        }

        $pins = @(
            @{ Place = 'Bree'; Band = '10.0.1'; Sdk = '.NET SDK 10.0.1xx'; Impact = "step 01 can't show the old approval prompt" },
            @{ Place = 'Moria'; Band = '8.0.'; Sdk = '.NET SDK 8.0.x'; Impact = "step 02 shows 'A compatible .NET SDK was not found' instead of the SDK 8 error" }
        )
        foreach ($pin in $pins) {
            Push-Location -LiteralPath $pin.Place
            try {
                $version = dotnet --version 2>$null
                if ($LASTEXITCODE -ne 0 -or -not "$version".StartsWith($pin.Band)) {
                    $stageWarnings.Add("$toolsFolderName/$($pin.Place) pins $($pin.Sdk), which isn't installed: $($pin.Impact).")
                }
            }
            finally {
                Pop-Location
            }
        }

        $templates = dotnet new mcpserver --dry-run --name Rivendell.Mcp --output ([System.IO.Path]::GetTempPath()) 2>&1 | Out-String
        if ($LASTEXITCODE -ne 0) {
            $conflicts = ($templates -split "`r?`n" | Where-Object { $_ -match '\bmcpserver\b' } | ForEach-Object { '    ' + $_.Trim() }) -join "`n"
            $stageWarnings.Add("'dotnet new mcpserver' fails (step 04). An older template package also defines 'mcpserver'. Update it (Microsoft.Extensions.AI.Templates 11.x no longer contains it) or uninstall it with 'dotnet new uninstall <package>':`n$conflicts")
        }
    }
    finally {
        Pop-Location
    }
}

$results = foreach ($folder in Get-ChildItem -LiteralPath $demoRoot -Directory -Filter $Filter | Sort-Object Name) {
    Write-Host $folder.Name -ForegroundColor Cyan

    foreach ($step in Get-ChildItem -LiteralPath $folder.FullName -Filter *.cs -File | Sort-Object Name) {
        $expected = switch -Wildcard ($step.BaseName) {
            '* - error' { 'error' }
            '* - warning' { 'warning' }
            default { 'build' }
        }

        Push-Location -LiteralPath $folder.FullName
        try {
            $output = dotnet build --no-incremental $step.Name 2>&1 | Out-String
            $built = $LASTEXITCODE -eq 0
        }
        finally {
            Pop-Location
        }

        $actual = if (-not $built) { 'error' } elseif ($output -match '\bwarning [A-Z]+\d+') { 'warning' } else { 'build' }
        $ok = $actual -eq $expected

        if ($ok) {
            Write-Host "  ok    $($step.Name)  ($actual)" -ForegroundColor Green
        }
        else {
            Write-Host "  FAIL  $($step.Name)  (expected $expected, got $actual)" -ForegroundColor Red
        }

        [pscustomobject]@{
            Folder   = $folder.Name
            Step     = $step.Name
            Expected = $expected
            Actual   = $actual
            Ok       = $ok
        }
    }
}

$unexpected = @($results | Where-Object { -not $_.Ok })

if ($stageWarnings.Count -gt 0) {
    Write-Host ''
    Write-Host 'Stage warnings (the steps build, but the machine needs attention):' -ForegroundColor Yellow
    foreach ($warning in $stageWarnings) {
        Write-Host "  $warning" -ForegroundColor Yellow
    }
}

if ($unexpected.Count -gt 0) {
    Write-Host ''
    Write-Host "$($unexpected.Count) of $($results.Count) steps did not behave as expected:" -ForegroundColor Red
    foreach ($result in $unexpected) {
        Write-Host "  [$($result.Folder)] $($result.Step): expected $($result.Expected), got $($result.Actual)" -ForegroundColor Red
    }

    exit 1
}

Write-Host ''
Write-Host "All $($results.Count) steps behave as expected and are pre-built." -ForegroundColor Green
exit 0

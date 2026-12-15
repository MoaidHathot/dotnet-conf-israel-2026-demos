#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Builds every demo step once, so nothing compiles (or restores packages) on stage,
    and verifies that every step still behaves the way the README says it does.

.DESCRIPTION
    Every top-level *.cs file inside a demo folder is a runnable step (a file-based app).
    Files in sub-folders (Models/, Helpers/, lib/, Men/, ...) are pulled in by the steps
    through #:include, #:ref or #:project, and are never built on their own.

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

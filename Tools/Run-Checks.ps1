[CmdletBinding()]
param(
	[switch]$Unity,
	[switch]$SkipPlayMode,
	[int]$PlayModeTimeoutSeconds = 1800
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$results = New-Object System.Collections.Generic.List[object]

function Add-CheckResult([string]$name, [bool]$passed, [string]$detail)
{
	$results.Add([pscustomobject]@{ Check = $name; Passed = $passed; Detail = $detail })
	$state = if ($passed) { 'PASS' } else { 'FAIL' }
	Write-Host ("[{0}] {1} {2}" -f $state, $name, $detail)
}

function Invoke-ExternalCheck([string]$name, [string]$file, [string[]]$arguments)
{
	$ErrorActionPreference = 'Continue'
	$output = & $file @arguments 2>&1
	$code = $LASTEXITCODE
	if ($code -ne 0)
	{
		$output | Select-Object -Last 20 | ForEach-Object { Write-Host "    $_" }
	}
	Add-CheckResult $name ($code -eq 0) ("exit $code")
}

function Get-UnityEditorRunning
{
	$ErrorActionPreference = 'Continue'
	$status = & unity status --project-path $root --format json 2>$null | Out-String
	if ([string]::IsNullOrWhiteSpace($status))
	{
		return $false
	}

	return $status -match '"state":\s*"ready"'
}

function Invoke-UnityEditorTests([string]$mode)
{
	$ErrorActionPreference = 'Continue'
	if ($mode -eq 'editor')
	{
		$lines = & unity command test run --mode editor --timeout 900 --project-path $root --format json 2>&1
		$passed = @($lines | Where-Object { $_ -match '"status":"Passed"' }).Count
		$failed = @($lines | Where-Object { $_ -match '"status":"(Failed|Inconclusive)"' }).Count
		Add-CheckResult 'Unity EditMode (open Editor)' (($LASTEXITCODE -eq 0) -and ($failed -eq 0) -and ($passed -gt 0)) ("$passed passed, $failed failed")
		return
	}

	$start = & unity command test run --mode playmode --async-tests true --timeout $PlayModeTimeoutSeconds --project-path $root 2>&1 | Out-String
	$match = [regex]::Match($start, '"id":"([0-9a-f]+)"')
	if (-not $match.Success)
	{
		Add-CheckResult 'Unity PlayMode (open Editor)' $false 'the run did not start'
		return
	}

	$deadline = (Get-Date).AddSeconds($PlayModeTimeoutSeconds)
	do
	{
		Start-Sleep -Seconds 10
		$status = & unity command test status --id $match.Groups[1].Value --project-path $root 2>&1 | Out-String
	}
	while (($status -match '(?m)^status: running') -and ((Get-Date) -lt $deadline))

	$summary = [regex]::Match($status, '(?m)^summary: (.*)$')
	if (-not $summary.Success)
	{
		Add-CheckResult 'Unity PlayMode (open Editor)' $false 'no summary was reported'
		return
	}

	$counts = $summary.Groups[1].Value | ConvertFrom-Json
	Add-CheckResult 'Unity PlayMode (open Editor)' (($counts.failed -eq 0) -and ($counts.passed -gt 0)) ("$($counts.passed) passed, $($counts.failed) failed")
}

function Invoke-UnityBatchTests([string]$mode)
{
	$ErrorActionPreference = 'Continue'
	$output = Join-Path $root ("TestResults/run-checks-{0}.xml" -f $mode.ToLowerInvariant())
	& unity test $root --mode $mode --output $output 2>&1 | Select-Object -Last 5 | ForEach-Object { Write-Host "    $_" }
	Add-CheckResult "Unity $mode (batch)" ($LASTEXITCODE -eq 0) $output
}

Push-Location $root
try
{
	Invoke-ExternalCheck 'Python syntax' 'python' @('-m', 'compileall', '-q', 'Tools')
	Invoke-ExternalCheck 'Curriculum matches Content sources' 'python' @('Tools/Build-Content.py', '--check')
	Invoke-ExternalCheck 'Content validation' 'python' @('Tools/Validate-Content.py')
	Invoke-ExternalCheck 'Content validator tests' 'python' @('Tools/Test-ContentValidator.py')
	Invoke-ExternalCheck 'Locale transfer tests' 'python' @('Tools/Test-LocaleTransfer.py')
	Invoke-ExternalCheck 'Pilot gate audit tests' 'python' @('Tools/Test-PilotGateAudit.py')
	Invoke-ExternalCheck 'Course audit' 'python' @('Tools/Audit-Course.py')
	Invoke-ExternalCheck 'Pilot gate audit' 'python' @('Tools/Audit-PilotGate.py')
	if ([string]::IsNullOrWhiteSpace($env:GITHUB_BASE_REF))
	{
		Invoke-ExternalCheck 'Whitespace check' 'git' @('diff', '--check')
	}
	else
	{
		$baseBranch = "origin/$($env:GITHUB_BASE_REF)"
		$mergeBase = & git merge-base HEAD $baseBranch
		if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($mergeBase))
		{
			Add-CheckResult 'Whitespace check' $false ("could not resolve merge base with {0}" -f $baseBranch)
		}
		else
		{
			Invoke-ExternalCheck 'Whitespace check' 'git' @('diff', '--check', $mergeBase, 'HEAD')
		}
	}

	if ($Unity)
	{
		if (Get-UnityEditorRunning)
		{
			Invoke-UnityEditorTests 'editor'
			if (-not $SkipPlayMode)
			{
				Invoke-UnityEditorTests 'playmode'
			}
		}
		else
		{
			Invoke-UnityBatchTests 'EditMode'
			if (-not $SkipPlayMode)
			{
				Invoke-UnityBatchTests 'PlayMode'
			}
		}
	}
}
finally
{
	Pop-Location
}

$failures = @($results | Where-Object { -not $_.Passed })
Write-Host ("{0} checks, {1} failed" -f $results.Count, $failures.Count)
if ($failures.Count -gt 0)
{
	exit 1
}

param([Parameter(Mandatory)][string]$Results)
$ErrorActionPreference = 'Stop'

$executed = 0
foreach ($file in Get-ChildItem -LiteralPath $Results -Filter '*.trx' -File) {
    [xml]$trx = Get-Content -LiteralPath $file.FullName -Raw
    $executed += [int]$trx.TestRun.ResultSummary.Counters.executed
}
if ($executed -lt 1) { throw 'No tests executed.' }

# Coverlet writes one report per run. Ignore the nested copies in VSTest's In folder.
$reports = @(Get-ChildItem -LiteralPath $Results -Filter 'coverage.cobertura.xml' -File -Depth 1)
if ($reports.Count -ne 1) { throw "Expected one coverage report, found $($reports.Count)." }
[xml]$xml = Get-Content -LiteralPath $reports[0].FullName -Raw
$coverage = $xml.coverage
if ([int]$coverage.'lines-covered' -lt 1) { throw 'No lines covered.' }

$summary = @("Executed **$executed** tests.", '', '| Coverage | Covered | Total | Rate |', '| --- | ---: | ---: | ---: |')
foreach ($metric in 'lines', 'branches') {
    $hits = [int]$coverage."$metric-covered"
    $total = [int]$coverage."$metric-valid"
    $rate = if ($total) { '{0:0.##}%' -f (100 * $hits / $total) } else { 'N/A' }
    $summary += "| $metric | $hits | $total | $rate |"
}
$summary
if ($env:GITHUB_STEP_SUMMARY) { $summary | Add-Content -LiteralPath $env:GITHUB_STEP_SUMMARY }

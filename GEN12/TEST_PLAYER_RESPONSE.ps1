param([Parameter(Mandatory=$true)][string]$SptRoot,
      [string]$SessionId = '',
      [int]$Port = 6969)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$report = Join-Path $SptRoot 'SPT_Runtime/user/mods/SocomMSGAGen12/reports/Gen12_Player_Compatibility_RevisionD1.json'
$tmp = Join-Path ([System.IO.Path]::GetTempPath()) ('Gen12Response_' + [guid]::NewGuid().ToString('N') + '.json')
try {
    # Only contact the local SPT instance. Ignore its self-signed TLS certificate on loopback.
    $curlArgs = @('--insecure','--silent','--show-error','--fail','--compressed','--max-time','120','--output',$tmp)
    if ($SessionId) { $curlArgs += @('--cookie',"PHPSESSID=$SessionId") }
    $curlArgs += "https://127.0.0.1:$Port/client/items"
    & curl.exe @curlArgs
    if ($LASTEXITCODE -ne 0) { throw 'Local request failed. Check server startup, port and normal session authentication.' }
    if (!(Test-Path -LiteralPath $report)) { throw 'No successful Revision D1 server report. Check the startup and response logs.' }
    & dotnet run --project (Join-Path $root 'tests/PlayerResponseTests/PlayerResponseTests.csproj') -c Release -- --verify-live $tmp $report
    if ($LASTEXITCODE -ne 0) { throw 'Live endpoint verification failed. Keep Revision C as rollback.' }
    Write-Host "Audit report: $report"
} finally {
    if (Test-Path -LiteralPath $tmp) { Remove-Item -LiteralPath $tmp -Force }
}

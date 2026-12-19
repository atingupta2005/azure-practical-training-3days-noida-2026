[CmdletBinding()]
param([Parameter(Mandatory)][ValidatePattern('^https://[^/]+$')][string]$AppUrl,
      [Parameter(Mandatory)][ValidateSet('v1','v2')][string]$ExpectedRelease,
      [ValidateRange(1,24)][int]$Attempts=16)
$ErrorActionPreference = 'Stop'
$uri=[uri]$AppUrl
if(!$uri.IsAbsoluteUri -or $uri.Scheme -ne 'https' -or $uri.UserInfo -or $uri.Query -or $uri.Fragment -or $uri.AbsolutePath -ne '/' -or !$uri.IsDefaultPort){throw 'Expected assigned HTTPS origin only'}

$expected = @{101='Ready';102='Pending'}
$last = 'Not attempted'
for ($i=1; $i -le $Attempts; $i++) {
    try {
        $health = Invoke-RestMethod "$AppUrl/health" -TimeoutSec 8 -MaximumRedirection 0
        if ($health.status -ne 'ok' -or $health.release -ne $ExpectedRelease) { throw 'Health or release mismatch' }
        $orders = Invoke-RestMethod "$AppUrl/api/orders" -TimeoutSec 8 -MaximumRedirection 0
        if (@($orders).Count -ne 2 -or (@($orders.id | Sort-Object) -join ',') -ne '101,102') { throw 'Unexpected order IDs' }
        foreach ($order in $orders) { if ($order.status -ne $expected[[int]$order.id]) { throw 'Unexpected order status' } }
        [pscustomobject]@{Release=$health.release;Health=$health.status;OrderIds=($orders.id -join ',');Attempt=$i;Result='PASS'}
        return
    } catch {
        # Do not dump HTTP response bodies or credentials into classroom logs.
        $last = $_.Exception.GetType().Name
        Write-Host "Readiness attempt $i/$Attempts not passed ($last)"
        if ($i -lt $Attempts) { Start-Sleep -Seconds 5 }
    }
}
throw "HOLD: release $ExpectedRelease did not pass bounded health and order validation ($last). Consult trainer."

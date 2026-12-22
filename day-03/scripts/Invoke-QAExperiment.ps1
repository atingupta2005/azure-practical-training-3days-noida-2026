[CmdletBinding()]
param([Parameter(Mandatory)][ValidateSet('Error','Delay','Dependency')][string]$Scenario)
$ErrorActionPreference='Stop'
$repoRoot=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
. "$repoRoot/shared/env/learner-day01.ps1"
. "$repoRoot/shared/env/learner-days-2-and-3.ps1"
& "$repoRoot/shared/env/Test-QATarget.ps1"
function SetLab([string]$key,[string]$value){
    & "$repoRoot/shared/env/Test-QATarget.ps1"
    & az webapp config appsettings set -g $QaRG -n $QaApp --settings "$key=$value" -o none
    if($LASTEXITCODE -ne 0){throw "Setting update failed: $key"}
}

function WaitFault([string]$path){
    for($i=0;$i -lt 24;$i++){
        try {
            $r=Invoke-WebRequest "$QaUrl$path" -TimeoutSec 8 -MaximumRedirection 0 -SkipHttpErrorCheck
            if($r.StatusCode -eq 503){
                $h=Invoke-WebRequest "$QaUrl/health" -TimeoutSec 8 -MaximumRedirection 0 -SkipHttpErrorCheck
                if($h.StatusCode -eq 200){
                    $body=$h.Content | ConvertFrom-Json -ErrorAction Stop
                    if($body.status -eq 'ok' -and $body.release -eq 'v3'){return $true}
                }
            }
        } catch { }
        Start-Sleep -Seconds 5
    }
    return $false
}
$py = if (Get-Command python3 -ErrorAction SilentlyContinue) { 'python3' } else { 'python' }
# Smoke writes output separately; exit status is authoritative.
& $py "$repoRoot/shared/testing/smoke.py" $QaUrl
if($LASTEXITCODE -ne 0){throw 'Baseline failed; no changes made'}
$key='LAB_DEFECT';$good='false';$bad='true';$path='/api/orders'
if($Scenario -eq 'Delay'){$key='LAB_DELAY'}
if($Scenario -eq 'Dependency'){$key='BLOB_URL';$good="https://$Storage.blob.core.windows.net/$Container/proof.txt";$bad="https://$Storage.blob.core.windows.net/$Container/missing-training-file.txt";$path='/api/document'}
# Read only the selected non-secret value. Do not print it.
$actual=& az webapp config appsettings list -g $QaRG -n $QaApp --query "[?name=='$key'].value | [0]" -o tsv
if($LASTEXITCODE -ne 0 -or $actual -ne $good){throw "Expected baseline setting '$key=$good' not present. For LAB_DEFECT/LAB_DELAY run: az webapp config appsettings set -g $QaRG -n $QaApp --settings LAB_DEFECT=false LAB_DELAY=false"}
foreach($flag in @('LAB_DEFECT','LAB_DELAY')){
    $flagValue=& az webapp config appsettings list -g $QaRG -n $QaApp --query "[?name=='$flag'].value | [0]" -o tsv
    if($LASTEXITCODE -ne 0 -or $flagValue -ne 'false'){throw "Baseline flag '$flag' must be 'false'. Run: az webapp config appsettings set -g $QaRG -n $QaApp --settings LAB_DEFECT=false LAB_DELAY=false"}
}
$baselineMs=0
if($Scenario -eq 'Delay'){
    $samples=@(1..3|ForEach-Object { $sw=[Diagnostics.Stopwatch]::StartNew();$r=Invoke-WebRequest "$QaUrl/api/orders" -TimeoutSec 8 -MaximumRedirection 0;$sw.Stop();$sw.ElapsedMilliseconds })
    $baselineMs=($samples|Sort-Object)[1]
    Write-Host "Baseline median (3 requests): $baselineMs ms"
}
Write-Host "Experiment $Scenario started $([DateTime]::UtcNow.ToString('o'))"
try {
    SetLab $key $bad
    if($Scenario -eq 'Delay'){
        $observed=$false
        for($i=0;$i -lt 24;$i++){
            try { $sw=[Diagnostics.Stopwatch]::StartNew();$r=Invoke-WebRequest "$QaUrl/api/orders" -TimeoutSec 8 -MaximumRedirection 0 -SkipHttpErrorCheck;$sw.Stop();if($r.StatusCode -eq 200 -and $sw.ElapsedMilliseconds -ge ($baselineMs + 800)){$observed=$true;break} } catch {}
            Start-Sleep 5
        }
        if(!$observed){throw 'Delay not observed within window'}
        & $py "$repoRoot/shared/testing/load.py" $QaUrl
        if($LASTEXITCODE -ne 0){throw 'Delay test had errors'}
    } else {
        if(!(WaitFault $path)){throw 'Expected dependency failure with healthy V3 not observed'}
        Write-Host 'Observed expected 503 and process health 200'
    }
} finally {
    SetLab $key $good
    $confirmed = & az webapp config appsettings list -g $QaRG -n $QaApp --query "[?name=='$key'].value | [0]" -o tsv
    if($LASTEXITCODE -ne 0 -or $confirmed -ne $good){throw 'HOLD: restored setting not confirmed'}
    $restored=$false
    for($i=0;$i -lt 12;$i++){
        & $py "$repoRoot/shared/testing/smoke.py" $QaUrl
        if($LASTEXITCODE -eq 0){$restored=$true;break}
        Start-Sleep 5
    }
    if(!$restored){throw 'HOLD: restoration not verified; trainer intervention required'}
    Write-Host "Restored and smoke passed at $([DateTime]::UtcNow.ToString('o'))"
}

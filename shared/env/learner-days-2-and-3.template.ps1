# Fill from trainer worksheet, no secrets
$Storage='REPLACE'
$Container='REPLACE'
$SqlServer='REPLACE'
$Db='REPLACE'
$Vault='REPLACE'
$QaRG='REPLACE'
$QaApp='REPLACE'
$QaUrl='PENDING_AFTER_M07' # Replace only with actual approved QA hostname after verified apply, or fill the exact known value

# Record actual Application Insights resource ID and last successful Jenkins build in the handoff worksheet.
# QaUrl must be the exact HTTPS default hostname without trailing slash.

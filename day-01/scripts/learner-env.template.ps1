# Trainer fills in approved values before distribution. No secrets.
$Subscription = 'REPLACE'
$Tenant = 'REPLACE'
$RG = 'REPLACE'
$ScratchRG = 'REPLACE'
$Region = 'REPLACE'
$VNet = 'REPLACE'
$TargetSubnet = 'REPLACE'
$ProbeCIDR = 'REPLACE'
$TargetIP = 'REPLACE'
$DnsZone = 'REPLACE' # dedicated linked private DNS zone
$TargetDNS = 'REPLACE' # orderdesk.<DnsZone>
$TargetVM = 'REPLACE'
$Nsg = 'REPLACE'
$DeniedRG = 'REPLACE'
$IdentityStorage = 'REPLACE'
$App = 'REPLACE'
$NewSubnetCIDR = 'REPLACE'
$AppUrl = 'REPLACE' # actual https:// hostname, no trailing slash

$PracticeVNet = 'REPLACE' # unused learner-owned VNet
$PracticeCIDR = 'REPLACE' # trainer-approved address range
$PracticeSubnetCIDR = 'REPLACE' # contained in PracticeCIDR

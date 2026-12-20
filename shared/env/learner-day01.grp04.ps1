# Group 4 (grp04) - Day 1 Environment (non-secret values)
# Log in first with `az login --use-device-code` (or open Azure Cloud Shell already signed in)
$Subscription = (az account show --query id -o tsv)
$Tenant = (az account show --query tenantId -o tsv)
$RG = 'grp04-rg'
$ScratchRG = 'grp04-rg'
$Region = 'centralindia'
$VNet = 'shared-vnet'
$TargetSubnet = 'grp04-subnet'
$ProbeCIDR = '10.40.2.0/24'
$TargetIP = '10.40.14.4'
$DnsZone = 'training.internal'
$TargetDNS = 'grp04-iis.training.internal'
$TargetVM = 'grp04-iis'
$Nsg = 'grp04-nsg'
$DeniedRG = 'grp01-rg'
$IdentityStorage = 'grp04nd26st'
$App = 'grp04-nd26-app'
$NewSubnetCIDR = '10.50.2.0/24'
$AppUrl = 'https://grp04-nd26-app.azurewebsites.net'
$PracticeVNet = 'grp04-practice-vnet'
$PracticeCIDR = '10.50.0.0/16'
$PracticeSubnetCIDR = '10.50.1.0/24'

# Group 3 (grp03) - Day 1 Environment (non-secret values)
# Log in first with `az login --use-device-code` (or open Azure Cloud Shell already signed in)
$Subscription = (az account show --query id -o tsv)
$Tenant = (az account show --query tenantId -o tsv)
$RG = 'grp03-rg'
$ScratchRG = 'grp03-rg'
$Region = 'centralindia'
$VNet = 'shared-vnet'
$TargetSubnet = 'grp03-subnet'
$ProbeCIDR = '10.40.2.0/24'
$TargetIP = '10.40.13.4'
$DnsZone = 'training.internal'
$TargetDNS = 'grp03-iis.training.internal'
$TargetVM = 'grp03-iis'
$Nsg = 'grp03-nsg'
$DeniedRG = 'grp04-rg'
$IdentityStorage = 'grp03nd26st'
$App = 'grp03-nd26-app'
$NewSubnetCIDR = '10.50.2.0/24'
$AppUrl = 'https://grp03-nd26-app.azurewebsites.net'
$PracticeVNet = 'grp03-practice-vnet'
$PracticeCIDR = '10.50.0.0/16'
$PracticeSubnetCIDR = '10.50.1.0/24'

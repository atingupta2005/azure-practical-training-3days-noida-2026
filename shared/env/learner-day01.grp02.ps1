# Group 2 (grp02) - Day 1 Environment (non-secret values)
# Log in first with `az login --use-device-code` (or open Azure Cloud Shell already signed in)
$Subscription = (az account show --query id -o tsv)
$Tenant = (az account show --query tenantId -o tsv)
$RG = 'grp02-rg'
$ScratchRG = 'grp02-rg'
$Region = 'centralindia'
$VNet = 'shared-vnet'
$TargetSubnet = 'grp02-subnet'
$ProbeCIDR = '10.40.2.0/24'
$TargetIP = '10.40.12.4'
$DnsZone = 'training.internal'
$TargetDNS = 'grp02-iis.training.internal'
$TargetVM = 'grp02-iis'
$Nsg = 'grp02-nsg'
$DeniedRG = 'grp03-rg'
$IdentityStorage = 'grp02nd26st'
$App = 'grp02-nd26-app'
$NewSubnetCIDR = '10.50.2.0/24'
$AppUrl = 'https://grp02-nd26-app.azurewebsites.net'
$PracticeVNet = 'grp02-practice-vnet'
$PracticeCIDR = '10.50.0.0/16'
$PracticeSubnetCIDR = '10.50.1.0/24'

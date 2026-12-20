# Group 1 (grp01) - Day 1 Environment (non-secret values)
# Log in first with `az login --use-device-code` (or open Azure Cloud Shell already signed in)
$Subscription = (az account show --query id -o tsv)
$Tenant = (az account show --query tenantId -o tsv)
$RG = 'grp01-rg'
$ScratchRG = 'grp01-rg'
$Region = 'centralindia'
$VNet = 'shared-vnet'
$TargetSubnet = 'grp01-subnet'
$ProbeCIDR = '10.40.2.0/24'
$TargetIP = '10.40.11.4'
$DnsZone = 'training.internal'
$TargetDNS = 'grp01-iis.training.internal'
$TargetVM = 'grp01-iis'
$Nsg = 'grp01-nsg'
$DeniedRG = 'grp02-rg'
$IdentityStorage = 'grp01nd26st'
$App = 'grp01-nd26-app'
$NewSubnetCIDR = '10.50.2.0/24'
$AppUrl = 'https://grp01-nd26-app.azurewebsites.net'
$PracticeVNet = 'grp01-practice-vnet'
$PracticeCIDR = '10.50.0.0/16'
$PracticeSubnetCIDR = '10.50.1.0/24'

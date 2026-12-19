variable "resource_group" { type = string }
variable "region" { type = string }
variable "name" { type = string }
resource "azurerm_service_plan" "qa" {
 name = "${var.name}-plan"
 resource_group_name = var.resource_group
 location = var.region
 os_type = "Linux"
 sku_name = "B1"
 tags = { environment = "training-qa" }
}
resource "azurerm_linux_web_app" "qa" {
 name = var.name
 resource_group_name = var.resource_group
 location = var.region
 service_plan_id = azurerm_service_plan.qa.id
 https_only = true
 identity { type = "SystemAssigned" }
 site_config {
  application_stack { dotnet_version = "10.0" }
 }
 lifecycle { ignore_changes = [app_settings] }
 tags = { environment = "training-qa" }
}
output "url" { value = "https://${azurerm_linux_web_app.qa.default_hostname}" }

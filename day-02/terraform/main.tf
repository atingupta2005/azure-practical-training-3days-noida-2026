terraform {
 required_version = ">= 1.6"
 required_providers {
  azurerm = {
   source = "hashicorp/azurerm"
   version = "~> 4.68.0"
  }
 }
}
provider "azurerm" {
 features {}
 resource_provider_registrations = "none"
 subscription_id = var.subscription_id
}
variable "subscription_id" { type = string }
variable "resource_group" { type = string }
variable "region" { type = string }
variable "qa_name" { type = string }
module "qa" {
 source = "./modules/qa"
 resource_group = var.resource_group
 region = var.region
 name = var.qa_name
}
output "qa_url" { value = module.qa.url }

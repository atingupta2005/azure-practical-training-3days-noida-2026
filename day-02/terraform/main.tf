# -----------------------------------------------------------------------------
# Root Terraform configuration for OrderDesk QA Environment (Module 07)
# Purpose: Calls the reusable ./modules/qa module to provision an isolated
#          Linux App Service Plan + .NET 10 Web App for your group's QA testing.
# -----------------------------------------------------------------------------

terraform {
  # Require Terraform 1.6+ and pin the AzureRM provider to 4.68.x for repeatable builds.
  required_version = ">= 1.6"
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.68.0"
    }
  }
}

provider "azurerm" {
  features {}
  # Students have Contributor on their group RG (not subscription-level provider registration),
  # so we skip automatic resource provider registration during plan/apply.
  resource_provider_registrations = "none"
  subscription_id                 = var.subscription_id
}

# Input variables supplied from learner.auto.tfvars (never committed to Git).
variable "subscription_id" {
  type        = string
  description = "Assigned Azure subscription ID (MSDN)"
}
variable "resource_group" {
  type        = string
  description = "Your group's assigned resource group (e.g., grp01-rg)"
}
variable "region" {
  type        = string
  description = "Azure region for your group's QA App Service (e.g., centralindia)"
}
variable "qa_name" {
  type        = string
  description = "Globally unique QA Web App name (e.g., grp01-nd26-qa)"
}

# Invoke the reusable QA module so every group provisions an identical, tagged QA target.
module "qa" {
  source         = "./modules/qa"
  resource_group = var.resource_group
  region         = var.region
  name           = var.qa_name
}

# Print the HTTPS URL of the newly created QA Web App after terraform apply completes.
output "qa_url" {
  value       = module.qa.url
  description = "Live HTTPS URL for Day 3 QA testing (save into QaUrl)"
}

# -----------------------------------------------------------------------------
# Reusable QA Module (./modules/qa)
# Creates:
#   1. An isolated Linux App Service Plan (<qa_name>-plan, Basic B1)
#   2. A .NET 10 Linux Web App (<qa_name>) with HTTPS-only & Managed Identity
# -----------------------------------------------------------------------------

variable "resource_group" {
  type        = string
  description = "Target resource group name"
}
variable "region" {
  type        = string
  description = "Azure region (e.g., centralindia)"
}
variable "name" {
  type        = string
  description = "QA Web App name (also used as prefix for the Service Plan)"
}

# 1. Compute host for the QA Web App (isolated from Day 1's App Service Plan)
resource "azurerm_service_plan" "qa" {
  name                = "${var.name}-plan"
  resource_group_name = var.resource_group
  location            = var.region
  os_type             = "Linux"
  sku_name            = "B1"
  tags                = { environment = "training-qa" }
}

# 2. QA Web App running .NET 10 with System-Assigned Managed Identity enabled
resource "azurerm_linux_web_app" "qa" {
  name                = var.name
  resource_group_name = var.resource_group
  location            = var.region
  service_plan_id     = azurerm_service_plan.qa.id
  https_only          = true # Enforce HTTPS redirects (verified in M11 security audit)

  # Enable passwordless Managed Identity for Key Vault, SQL, and Blob Storage
  identity {
    type = "SystemAssigned"
  }

  site_config {
    application_stack {
      dotnet_version = "10.0"
    }
  }

  # Allow App Settings (SQL_CONNECTION, BLOB_URL, TRAINING_MARKER) to be managed
  # outside Terraform without Terraform wiping them on future applies.
  lifecycle {
    ignore_changes = [app_settings]
  }

  # Tag used by Jenkins Deploy QA stage as a safety guard against deploying to Day 1
  tags = { environment = "training-qa" }
}

output "url" {
  value       = "https://${azurerm_linux_web_app.qa.default_hostname}"
  description = "HTTPS endpoint of the provisioned QA Web App"
}

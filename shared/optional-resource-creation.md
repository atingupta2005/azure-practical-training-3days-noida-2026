# Optional Lab: Creating Foundation Resources Manually

The core foundation resources (`App Service`, `IIS VM`, `Storage`, `Azure SQL`, `Key Vault`, `Private DNS`, and `Application Insights`) are pre-created before class so you can focus on deployments, security, automation, and QA.

If you would like to practice creating any of these resources yourself inside your group's Resource Group (`grp0X-rg`), follow the Azure Portal steps below (always include your group and username in the resource name, e.g., `grp01-user03-...`).

---

## 1. Azure App Service (.NET 10 Linux)
1. In Azure Portal, search **App Services** → **+ Create** → **Web App**.
2. Choose your **Resource Group** (`grp0X-rg`), globally unique **Name** (e.g. `grp01-user03-app`), **Publish = Code**, **Runtime stack = .NET 10 (LTS)**, **OS = Linux**, and **Pricing plan = Basic B1**.
3. Click **Review + create** → **Create**.
4. After creation, go to **Settings → Identity** → turn **System assigned** **On**, and under **Settings → Configuration** enable **HTTPS Only = On**.

## 2. Windows IIS Virtual Machine (.NET Framework 4.8)
1. Search **Virtual machines** → **+ Create** → **Azure virtual machine**.
2. Choose **Resource Group** (`grp0X-rg`), **VM name** (max 15 chars, e.g. `grp01-u03-iis`), **Image = Windows Server 2022 Datacenter**, **Size = Standard_B2s**.
3. Under **Networking**, select `shared-vnet` and your group subnet (`grp0X-subnet`), set **Public IP = None**, and **NIC network security group = None**.
4. Connect via **Azure Bastion**, open elevated PowerShell, and install IIS:
   ```powershell
   Install-WindowsFeature Web-Server, Web-Asp-Net45 -IncludeManagementTools
   ```

## 3. Azure Storage Account
1. Search **Storage accounts** → **+ Create**.
2. Choose **Resource Group** (`grp0X-rg`), **Name** (3–24 lowercase letters/numbers only, no hyphens, e.g. `grp01u03st`), **Redundancy = Standard_LRS**.
3. Under **Advanced**, disable **Allow enabling anonymous access on individual containers**, then click **Review + create** → **Create**.
4. Open **Data storage → Containers** → **+ Container** (e.g. `orders-docs`, **Private** access).

## 4. Azure SQL Server & Database
1. Search **Azure SQL** → **+ Create** → **SQL databases → Create**.
2. Choose **Resource Group** (`grp0X-rg`), **Database name** (`orderdeskdb`), and click **Create new** server (globally unique name, e.g. `grp01-user03-sql`).
3. Set **Compute + storage** to **Basic** (`5 DTU`, `2 GB`).
4. Under **Networking**, set **Allow Azure services and resources to access this server = Yes**, then click **Review + create** → **Create**.

## 5. Azure Key Vault
1. Search **Key vaults** → **+ Create**.
2. Choose **Resource Group** (`grp0X-rg`), globally unique **Name** (e.g. `grp01-u03-kv`), and under **Access configuration** choose **Azure role-based access control (RBAC)**.
3. Click **Review + create** → **Create**.

## 6. Azure Private DNS Zone
1. Search **Private DNS zones** → **+ Create**.
2. Choose **Resource Group** (`grp0X-rg`) and **Name** (e.g. `user03.training.internal`).
3. After creation, open **Virtual network links** → **+ Add** and link it to `shared-vnet`.

## 7. Log Analytics Workspace & Application Insights
1. Search **Application Insights** → **+ Create**.
2. Choose **Resource Group** (`grp0X-rg`), **Name** (e.g. `grp01-u03-ai`), **Resource Mode = Workspace-based**, and select or create a Log Analytics workspace.
3. Click **Review + create** → **Create**.

---

## 8. Shared Virtual Network & Subnets (`shared-vnet` Reference)
1. Search **Virtual networks** → **+ Create**.
2. Name = `shared-vnet`, Address space = `10.40.0.0/16`.
3. Under **Subnets**, create:
   - `AzureBastionSubnet` (`10.40.250.0/26` — required exact name for Azure Bastion)
   - `probe` (`10.40.2.0/24` — for `shared-probe`)
   - `grp01-subnet`..`grp04-subnet` (`10.40.11.0/24`..`10.40.14.0/24` — for `grp01-iis`..`grp04-iis`)

## 9. Azure Bastion (`shared-bastion` Reference)
1. Search **Bastions** → **+ Create**.
2. Choose `shared-net-rg`, **Name = `shared-bastion`**, **Tier = Basic**, **Virtual network = `shared-vnet`** (auto-selects `AzureBastionSubnet`), and create a new Standard Public IP (`shared-bastion-pip`).
3. Once deployed, any VM inside `shared-vnet` can be opened in the browser via **VM → Connect → Bastion** without a public IP on the VM.

## 10. Managed Identity RBAC Wiring (Reference)
How the trainer connected `grp0X-iis` and `grp0X-nd26-app` to Storage and Key Vault with zero passwords:
1. Enable **System-Assigned Managed Identity** on the VM or App Service (**Identity → System assigned → On → Save**).
2. On the **Storage Account** (`grp0Xnd26st`) → **Access control (IAM)** → **+ Add role assignment**:
   - Role: **Storage Blob Data Reader**
   - Assign to: **Managed identity** → select `grp0X-iis` and `grp0X-nd26-app`.
3. On the **Key Vault** (`grp0X-nd26-kv`) → **Access control (IAM)** → **+ Add role assignment**:
   - Role: **Key Vault Secrets User**
   - Assign to: **Managed identity** → select `grp0X-nd26-app`.
4. To allow students (`user01`–`user20`) to create and view secrets in **M06**, assign **Key Vault Secrets Officer** to each group's 5 student accounts on their group's `grp0X-nd26-kv`.

## 11. Azure SQL Managed Identity Access (Reference)
How the trainer granted `grp0X-nd26-app` passwordless read/write access to `orderdeskdb` (`M05`):
1. In **Azure SQL Server (`grp0X-nd26-sql`) → Microsoft Entra ID**, set an Entra ID admin.
2. Open **`orderdeskdb` → Query editor**, sign in with Entra ID, and run:
   ```sql
   CREATE USER [grp01-nd26-app] FROM EXTERNAL PROVIDER;
   ALTER ROLE db_datareader ADD MEMBER [grp01-nd26-app];
   ALTER ROLE db_datawriter ADD MEMBER [grp01-nd26-app];
   ```
   *(Repeat with `grp02-nd26-app`..`grp04-nd26-app` for Groups 2–4, and again for `grp0X-nd26-qa` after `M07` Terraform apply.)*

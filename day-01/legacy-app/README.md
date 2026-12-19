# Legacy OrderDesk App (Day 1)

ASP.NET Framework 4.8 Web Forms folders (`v1` and `v2`) used in Module 4 (`M04`) for Windows IIS deployment and rollback.

| Folder | Purpose |
|---|---|
| [v1/](v1/) | Release `v1` (`Default.aspx` + `Web.config`) |
| [v2/](v2/) | Release `v2` (`Default.aspx` + `Web.config`) |

IIS compiles `.aspx` pages automatically on the first HTTP request. In `M04`, you connect to your group's **IIS Web Server VM (`grp0X-iis`)** via **Azure Bastion** in the Azure Portal and switch the `OrderDeskLab` site's physical path between `C:\OrderDeskLab\v1` and `C:\OrderDeskLab\v2`.

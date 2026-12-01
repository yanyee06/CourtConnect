# Windows 数据库设置（v1.1）

预览不需要数据库。真实预约需要 Windows、SQL Server Express LocalDB 与 Visual Studio ASP.NET workload。

1. 打开 solution，在 Tools → NuGet Package Manager → Package Manager Console，Default project 选 CourtConnect.Web。
2. 执行 `Update-Database`。包内已经有两次 migration，**不要再 Add-Migration Initial**。
3. 在项目根目录的终端执行：

```powershell
dotnet run --project src/CourtConnect.Web -- --seed-development
```

默认 launch profile 设置 Development。此命令仅补入缺失的三个运动、四个场地及未来 14 天时段，不建立任何账号，不删除旧数据；之后可再运行补充滚动日期。

4. 将 `src/CourtConnect.Web/appsettings.Development.json` 中 `Preview:UseSampleCatalogue` 改为 `false`，重新运行。
5. A 接入注册、邮箱验证与 cookie 登录后，使用真实已验证 Member 账号预约；Admin 查询同样要求真实账号。

数据库路径是 `src/CourtConnect.Web/App_Data/CourtConnect.mdf`。
若你的电脑已将 CourtConnect 数据库附加到旧文件夹，请不要删除它。新副本可通过项目 User Secrets 设置独立连接，例如：

```json
{"ConnectionStrings":{"CourtConnect":"Server=(LocalDB)\\MSSQLLocalDB;Database=CourtConnectPartC;AttachDbFilename=C:\\Projects\\CourtConnect\\src\\CourtConnect.Web\\App_Data\\CourtConnect.mdf;Integrated Security=true;TrustServerCertificate=true"}}
```

替换为自己新解压的绝对路径。每人使用自己的本地数据库，不共享运行中的 MDF。
队友同步 migration 后执行 Update-Database。不要混用 EnsureCreated，不要修改已应用 migration。
正式提交时再按老师要求准备最终 MDF 与测试数据；本 ZIP 不含个人数据库。

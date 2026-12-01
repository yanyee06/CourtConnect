# 验证记录 — v0.1

- .NET SDK 10.0.403；目标 net10.0；教师依赖版本 10.0.14。
- dotnet build：成功，0 warnings / 0 errors（包含 Razor 编译）。
- EF Core 初始 migration：生成成功；修正过 SlotAllocation 外键推断，最终无 shadow foreign key 警告。
- SQL Server DDL：生成成功，检查关键唯一索引、SlotAllocation 主键和 NoAction 关系。
- 本机实际启动 ASP.NET Core，并通过 HTTP 请求验证 10 个公开/开发页面。
- 通过：场地文字搜索、运动类型筛选、无结果提示、缺失 ID 返回 404。
- 通过：Bookings / Payments / Profile / Admin 匿名访问转到登录。
- 通过：Production 下开发工作区返回 404，首页不显示开发提示。

## 尚未验证

- Windows LocalDB migration 的实际执行、MDF 连接与数据库读写：当前是 Linux。
- 登录角色、所有权、业务并发、支付、退款、邮件：模块尚未实现。
- 浏览器视觉与移动端实际渲染：当前浏览器启动受环境限制；CSS 已含响应式规则，但不能声称视觉验收完成。

docs/InitialFoundation.sql 是 migration 生成的参考 DDL；通常运行 Update-Database 即可，不要在同一数据库重复手动执行。

## 本地再检查

F5 打开首页、场地列表、筛选、详情和 Team workspace。检查 390px 手机宽度与桌面布局。确认四个模块入口信息正确。然后运行 Update-Database，关闭示例模式并加入实际数据，逐步验收各模块。

可复现基础 HTTP 检查：先 dotnet build，再 python scripts/smoke_http.py（需 Python 3，测试端口 5149）。

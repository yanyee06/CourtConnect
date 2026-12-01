# v1.1 验证记录 — 2026-11-12

已实际执行（Linux，.NET SDK 10.0.403）：
- Web 项目 dotnet build：成功，0 warnings / 0 errors；包含 Razor 编译。
- PartCChecks：13 项业务规则检查全部通过。覆盖提前1小时边界、14天窗口、非整点/非1小时、维护/停用、闭馆、取消24小时边界、过期hold及马来西亚日期换算。
- SchemaCheck：15 项通过。13实体、无shadow列、NoAction外键、占位唯一键、去重索引、金额类型、migration snapshot一致、无意外FK。
- HTTP smoke：Development 公共页面与日历200；日历返回14个不可预约的预览时段；非法日期400/不存在场地404；预约/管理员等受保护路由要求登录；Production 隐藏workspace与预览横幅。
- 两个新增 JavaScript 文件 node --check 通过。

没有在此环境执行：
- Windows SQL Server LocalDB migrations 的实际执行和服务集成测试。包内 tests/PartCChecks -- --sql 已编译，可在 Windows 执行，但不能将“提供测试”当作“通过测试”。
- 两用户同时抢位、维护/预约冲突、付款/取消并发的真实 SQL 集成验证。
- A cookie 登录后的整个网页流程与跨账号/角色端到端验证。
- Stripe 真实测试环境回调与退款、真实 SMTP 邮件寄送。
- 浏览器交互/手机视觉验证。本次 HTTP 检查不等于浏览器视觉测试。

不使用 SQLite/InMemory 代替老师要求的 SQL Server 验证，不包含虚假登录或假付款成功入口。
原基础版的 VERIFICATION_DATABASE_V1.md / 04_VERIFICATION.md 是旧阶段记录，以本文件描述本版已执行范围。

# 数据库 v1.0 验证边界

已执行：.NET 10 构建；EF Core 生成升级 migration；数据库 model 元数据检查（13 entities、无 shadow 字段、关键唯一索引、外键 NoAction、金额精度、migration snapshot 与 model 一致）；SQL Server DDL 生成。

`tests/SchemaCheck` 是独立检查工具，运行 `dotnet run --project tests/SchemaCheck`。它不连接数据库，不能代替实际 SQL Server 集成测试。

本环境是 Linux，未执行 Windows LocalDB 的 Update-Database 或示例种子命令。必须在 Windows 验证创建 MDF、迁移和种子数据。没有交付已填充的 MDF，也没有声称并发预约/支付/登录等业务已经通过测试。

升级 migration 为旧 Payment/Refund 回填不同 RequestKey 后才建立唯一索引；发现既有重复数据时停止，不删除记录。数据库更新和文件补丁是不同步骤：应用文件后仍需要 Update-Database。

基本网页继续使用原来的开发示例模式，除非手动关闭。v1 不改变首页设计。此次没有重新做视觉验收。

# 从这里开始：数据库 v1.0

此文及 docs/DATABASE_V1.md 取代原 v0.1 文档中“数据库尚未定案”的内容。

1. 看 docs/DATA_DICTIONARY.html：浏览器直接打开，按负责人分表查看全部字段。
2. 看 docs/DATABASE_V1.md：已定规则、状态、跨模块约定。
3. 看 docs/START_CODING.md：每个人的开工清单。
4. Visual Studio Package Manager Console 中 Default project 选 CourtConnect.Web，运行 `Update-Database`。不要再次 Add-Migration，也不要删原 InitialFoundation。
5. 若需要示例场地/时段，在包含 CourtConnect.slnx 的目录运行：

```powershell
dotnet run --project src/CourtConnect.Web --launch-profile CourtConnect -- --seed-development
```

运行成功后退出，不启动网页。它新增缺少的三个运动类型、四个示例场地和未来时段，不创建任何账号，不删除/重置已有数据。请只由一个进程执行种子命令。以后日期过期可以再次运行。

6. 数据库已创建且有种子数据后，在 appsettings.Development.json 将 Preview:UseSampleCatalogue 设为 false，场地列表才改读真实 SQL Server 数据。
7. A 完成注册/登录后生成 Member/Admin 测试账号；其余成员接各自模块。数据结构就绪不代表业务已实现。

新数据库会按顺序应用 InitialFoundation 和 FinalizeDatabaseV1；已有初始数据库只应用升级部分。升级新增了表和字段，保留原始记录。若遇重复场地名/类型名、同一付款已有多笔退款等冲突，迁移会报错，请检查数据，不要直接删除数据库。

升级前存在的 Payment 标为 Legacy 以免误当 StripeTest；旧退款没有 CompletedAtUtc 时需核实真实时间再补充，不能凭空推测。请勿随意回退 migration；回退会删除 v1 新表/字段及其数据。

测试环境不是最终提交：老师要求最终 project/database/report/demo，你们还需完成业务、测试数据与报告。不要把本说明直接当作最终报告。

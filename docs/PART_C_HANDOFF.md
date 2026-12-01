# Part C 接入说明 — v1.1

## 实现范围
C 的 MVC 页面、服务、日历、通知队列与后台处理已加入。A/B/D 原模块边界保留，未代替他们完成作业。只使用现有 .NET 10 MVC / EF Core SQL Server、Data Annotations、原生 JavaScript/CSS 与 .NET 邮件/后台服务，没有添加完整 Identity、前端框架或外部日历库。
额外功能是否计分仍由老师 rubric 与实际演示决定，不能保证最高分。课程原文及数据库约定见已有 handoff/database 文档。

## A — Swee Jia
手动 cookie 登录必须发出三个 claim：
- ClaimTypes.NameIdentifier：User.Id 的字符串。
- ClaimTypes.Role：精确 Member 或 Admin。
- "SecurityVersion"：数据库 User.SecurityVersion 的字符串。

C 的 BookingAccessFilter 每次检查账号存在、IsActive、EmailVerified、角色与 SecurityVersion。不要删除 Authorize 来演示。密码重设/停用后递增 SecurityVersion；A 在自己的模块也验证 cookie 状态。账号演示需要 A 提供实际验证过的 Member 与 Admin。使用 HTTPS，因为认证 cookie 为 SecureAlways。

## B — Wei Ming
FacilitySlot 每格 1 小时，马来西亚 08:00–22:00，存 UTC；14 天含今天，最少提前 1 小时。现有 DevelopmentData 是可重复运行的场地/时段种子，不是管理界面。
C 从 FacilitySlot 与 SlotAllocation 读可用性，不增加 IsBooked。
阻止/停用场地时必须在同一事务中重新检查 active allocations；有预约时拒绝该变更或交由团队另订明确流程。不要删除有历史引用的场地/时段。
C 使用 SERIALIZABLE + 主键/唯一索引；B 的修改也必须遵守事务纪律。需要在 SQL Server 测试双方同时操作。

## D — Yan Yee
1. 从服务器读取 Booking.UserId、Status、TotalAmount、HoldExpiresAtUtc；检查当前用户拥有预约、仍 PendingPayment 且未过期。
2. 建立 Payment pending，金额取数据库，保存唯一 ProviderReference 和 RequestKey。只用测试环境。
3. 验证 provider webhook 签名、成功事件类型、reference、金额与币种后，调用注入的 IPaymentConfirmationService：

```csharp
await confirmation.ConfirmVerifiedPaymentAsync(eventId, providerReference, amountInRinggit, "MYR", ct);
```

该服务负责 Payment、PaymentEvent、Booking、SlotAllocation、邮件/退款队列的原子更新。不要先在外层另开事务，也不要先把 Payment 标为 Succeeded。它内部有冲突重试；provider 外部调用不可放进这个重试事务。付款返回页不能确认预约。
Webhook 如需忽略 antiforgery，仅对已验证 provider 签名的特定 action 设置；普通表单继续保留 antiforgery。
4. 过期后的成功付款不恢复预约，产生 Pending Refund。取消已付款预约也只排入全额退款请求。D 真正调用退款 provider，使用 Refund.RequestKey 幂等，更新 Refund/Payment 结果；失败保留原因并可安全重试。
5. Checkout action 合并并测试后，才把 `Integration:PaymentModuleReady` 设 true。C 链接 `/Payments/Checkout?bookingId=...`。
6. CheckIn 写入后，C 在 session 结束时标 Completed；没有 CheckIn 则 NoShow。D 必须检查预约已确认、所属时段、签到窗口与唯一 BookingId，不要让已结束预约补签到。报表、PDF、QR 仍属 D。

## 邮件与排程
BookingWorker 每 30 秒处理过期、结束、通知；只有真实数据模式运行。网站进程必须持续运行，关掉 Visual Studio 后不会继续排程。
- 默认 Development `BookingEmail:Mode=Pickup`：写到 App_Data/mail/*.eml，Sent 只代表已写本地文件。
- 真正邮件：Mode=Smtp，设置 From、Host、Port（默认587）、User、Password。密码放 Visual Studio Manage User Secrets，不放代码或 ZIP。TLS 始终开启。需要自己的可用 SMTP 服务及端到端寄信测试。
- Disabled：不发送；队列仍保留。
- 确认时若距离开场超过24小时才排入提醒；过期的提醒/已取消预约通知按规则跳过。
- 失败最多5次，递增等待；数据库5分钟 lease 防止通常情况下重复认领。SMTP 无法保证跨进程崩溃时 exactly-once，极端情况下可能重复邮件。
- NotificationStatus 新增 Skipped=3，原数据库 int 字段无须新 migration。

## C 的业务限制
固定一小时、一预约一场地；不改期。未付款可在 hold 到期前取消；已付款距开场至少24小时可取消并请求全额退款。金额从服务器计算，前端倒计时仅提示，服务器时间最终决定。
SlotAllocation 保留 pending/confirmed 占位；取消、过期、结束时释放。历史 Booking 不删除。

## 测试
从 solution 根目录运行：
```powershell
dotnet build
dotnet run --project tests/PartCChecks
dotnet run --project tests/SchemaCheck
dotnet run --project tests/PartCChecks -- --sql
```
最后一条仅 Windows LocalDB：在临时文件夹建立独立随机命名测试数据库，不改你的 CourtConnect 数据库，不发送真实邮件；测试后保留供检查。不要将测试账号加入产品登录。实际执行状态见 VERIFICATION_PART_C.md。
正式联调还需两个浏览器同时抢一个时段、付款/取消同时发生、B 封场与预约同时发生、权限隔离、手机布局及 SMTP/Stripe 测试环境验证。

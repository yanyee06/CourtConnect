# CourtConnect 数据库基准 v1.0

决定日期：2026-11-12。Leader：Ong Ning。
依据：用户授权按初版确定设计。此文取代 v0.1 的“待讨论数据库”说明；技术准备完成后，各成员按此接口开工。不是老师已批准数据库的声明。

## 已定业务规则

| 项目 | v1.0 决定 |
|---|---|
| 范围 | 一家运动中心，羽球／篮球／网球，多片实际场地 |
| 角色 | Member、Admin；游客可浏览；预约需有效且已验证邮箱的会员 |
| 注册 | Name、Email、Password；头像可选；公开注册固定 Member |
| 登录 | Email + Password；Email 去首尾空格并统一小写后存储；Email 注册后不开放修改 |
| 安全 | 手动 cookie；3 次失败锁定 15 分钟；密码 8–100 字符；服务端验证；不存明文密码 |
| 账号 token | 邮箱验证 24 小时有效；密码重置 30 分钟；单次使用；重发时撤销同用途旧 token |
| 营业 | 每天马来西亚时间 08:00–22:00；v1 固定，无分店、无特别假日时间表 |
| 时段 | 整点开始、60 分钟；一次一个场地一个时段，用户可另建预约 |
| 日期 | 今天及之后 13 个本地日期，共 14 个日历日；至少提前 60 分钟下单 |
| 金额 | 每个场地固定每小时 RM 价格；不加税、不做优惠／押金；Booking 保存下单金额 |
| 测试价格 | 羽球 RM25、篮球 RM60、网球 RM40；管理员可改未来新单价格 |
| 待付款 | 从建立预约起保留 10 分钟；失败可在期限内重试，不延长时间 |
| 支付 | Stripe 测试环境，MYR；禁止真实收款；支付接入由 D 完成 |
| 取消 | 未付款可随时取消；已付款且距开始 >=24 小时可取消；其余不接受会员取消 |
| 退款 | 已付款且符合规则：全额退款；无部分退款；失败重试同一 Refund / RequestKey |
| 改期 | 无直接改期；按取消规则取消再预订 |
| 关闭场地 | B 必须拒绝影响已有有效占用的停用／维护；有历史只能停用不能删除 |
| 签到 | Admin 手动或 QR；Confirmed、已付款、未签到；开始前15分钟 <= 当前时间 < 结束时间 |
| 完成 | 时段结束：已签到 → Completed；未签到 → NoShow；NoShow 不自动退款 |
| 提醒 | 开始前24小时；若在提醒点之后才确认，仅发确认邮件，不补发提醒 |
| 时间存储 | 所有 *Utc 字段存 UTC DateTimeOffset，前台转马来西亚 UTC+8 |
| 语言与 UI | 英文 UI，沿用当前绿色风格 |

提醒：老师没有指定上述业务数字。它们是 leader 现在采用的项目规则。若支付平台账户配置受阻，D 在开工第一天反馈，不能未经协调改成假付款成功。

## 表与负责人

实际 SQL 表名沿用 v0.1 DbSet 名称（例如 BookingRecords），避免为了改名破坏已有数据库。

| 实体 / SQL 表 | 用途 | Owner |
|---|---|---|
| User / UserRecords | 身份、头像、角色、锁定、安全版本 | A Swee Jia |
| AccountToken / AccountTokenRecords | 邮箱验证／密码重置 token 的哈希与使用期限 | A |
| SportType / SportTypeRecords | 运动类型 | B Wei Ming |
| Facility / FacilityRecords | 实际场地、价格、启停 | B |
| FacilityPhoto / FacilityPhotoRecords | 场地多图 | B |
| FacilitySlot / FacilitySlotRecords | 每个场地的一小时格子和维护标记 | B |
| Booking / BookingRecords | 用户预约与历史、下单金额、QR token 哈希 | C Ong Ning |
| SlotAllocation / SlotAllocationRecords | 当前占用，与历史预约分开 | C |
| BookingNotification / BookingNotificationRecords | 确认／取消／提醒发送任务和记录 | C |
| Payment / PaymentRecords | 每次付款尝试；同一预约可有多次尝试 | D Yan Yee |
| PaymentEvent / PaymentEventRecords | 已验证支付回调事件，防重复处理 | D |
| Refund / RefundRecords | 全额退款及重试记录；每次付款最多一条 | D |
| CheckIn / CheckInRecords | 实际签到时间和操作管理员；每笔预约最多一次 | D |

完整每个字段的 SQL 类型、是否可空、PK/FK、唯一索引请打开 DATA_DICTIONARY.html（由实际 EF model 导出，不手工猜类型）。13 张表属于完整设计；大家第一阶段只需实现自己核心功能涉及的部分。

没有单独 Receipt 表：收据根据成功 Payment + Booking 生成；收据号为 PAY-加 Payment.Id。没有 Report 表：图表从交易和预约汇总。Booking 显示编号为 CC-加 Booking.Id，不额外存重复编号。

## 关系与写入约束

- User 1:N Booking、AccountToken；SportType 1:N Facility；Facility 1:N FacilityPhoto、FacilitySlot。
- FacilitySlot 1:N Booking（历史允许重复）；FacilitySlot 最多一条 SlotAllocation（当前占用）。
- Booking 1:N Payment、BookingNotification；Booking 最多一个 CheckIn 和一个 SlotAllocation。
- Payment 1:N PaymentEvent、最多一个 Refund。
- CheckIn.CheckedInByUserId 指向 User，但业务服务必须验证该用户是 Admin。
- SlotAllocation.BookingId 指向的 Booking.FacilitySlotId 必须等于它自己的 FacilitySlotId：由 C 在统一事务内验证，两个外键不会自动保证这一跨记录规则。

SlotAllocation 的作用：取消后可以重新预约，但旧预约要保留。所以不能把 Booking.FacilitySlotId 永久设成唯一。取消/过期时删除 allocation，历史 Booking 保留。取消后不要删除 Payment/Refund。

## 状态定义（不要重排数字）

Booking：0 PendingPayment、1 Confirmed、2 Cancelled、3 Expired、4 Completed、5 NoShow。
Payment：0 Pending、1 Succeeded、2 Failed、4 Refunded；3 PartiallyRefunded 是 v0.1 预留值，v1 不使用。
Refund：0 Pending、1 Succeeded、2 Failed。
AccountTokenPurpose：0 VerifyEmail、1 ResetPassword。
NotificationKind：0 Confirmation、1 Cancellation、2 Reminder。
NotificationStatus：0 Pending、1 Sent、2 Failed。

Booking 允许：PendingPayment → Confirmed / Cancelled / Expired；Confirmed → Cancelled / Completed / NoShow。终态不反向变回 Confirmed。CheckIn 是独立记录，不额外增加 Booking.CheckedIn 状态。

## 四个人必须遵守的接口

**A → 全员**：cookie 的 ClaimTypes.NameIdentifier 是 User.Id 字符串，ClaimTypes.Name 是 Email，ClaimTypes.Role 是 Admin/Member；额外带 SecurityVersion。停用账号／改密码时递增数据库版本；每次验证 cookie 比较版本和 IsActive。修改自己的资料时 ID 从登录信息取，不从表单信任。

**B → C**：传 FacilitySlot.Id。C 查询 FacilitySlot + Facility + SportType；不得接受浏览器传来的价格、UserId 或状态。B 创建时段要按 08–22 的固定整点网格，保证 EndUtc=StartUtc+60分钟。唯一开始时间索引不能阻止所有任意区间重叠，所以固定网格校验必须实现。

**C → D**：只给 Booking.Id。D 从数据库读 TotalAmount、所属用户和 HoldExpiresAtUtc，先保存 Pending Payment 与 RequestKey，再以相同 RequestKey 向平台创建支付，回来更新 ProviderReference。浏览器 success 页面不算付款成功。重复点付款按钮应重用有效 checkout，避免平行付款。

**D → C**：回调先验证 provider 签名、引用、金额、MYR 和真实成功状态。先根据 ProviderReference 找到 Payment；在同一事务内写唯一 PaymentEvent、更新 Payment、更新有效 Booking。重复事件已处理则直接成功应答，不重复发通知。

**C 的建立预约事务**：锁定/检查时段、场地启用、维护、时间、会员资格；创建 Booking 和 SlotAllocation 一起提交。唯一键冲突返回“时段刚被预订”。B 的维护操作必须使用同一时段锁定约定，避免预约与维护竞争。建议用 SQL Server Serializable 事务并按固定顺序访问 Facility→FacilitySlot→Booking→Payment；处理死锁/并发失败后重新读取状态并提示重试。普通 AnyAsync 检查不足以防并发。

**付款与过期竞争**：C 超时任务与 D 回调必须事务内重新读取同一 Booking 状态。支付确认时 now >= HoldExpiresAtUtc 视为迟到成功，记录真实收款并创建退款请求，不恢复占用。如果同一预约产生第二次真实成功付款，第二笔需要全额退款；保留原成功预约。不要因为订单不需要付款就忽略真实到账事件。

**C 的取消与 D 退款**：事务内变 Cancelled、释放 allocation、建立 Pending Refund（若已收款）；外部退款由 D 执行。Payment 保持 Succeeded 直到退款成功再变 Refunded；退款失败更新同一行后重试。退款不阻塞场地释放，也不伪报成功。

**C 的邮件任务**：Confirmation 在有效付款确认后加入；Cancellation 在取消后加入；Reminder 在确认时按开始前24小时安排，太晚则不建任务。发送前检查状态仍适用，取消后跳过提醒。唯一 BookingId+Kind 与 RowVersion/LeaseUntilUtc 用于防重试竞争。SMTP 无法保证崩溃重试时绝对只发一次，需如实理解限制；不要把数据库唯一行等同于邮件绝不重复。

**D 签到**：QR 包含 Booking.Id 与不可预测的随机 token；只存 token 的 SHA-256 哈希，扫码仍要求 Admin 登录和时间/付款/状态检查。手动签到也必须应用同样规则；唯一 BookingId 防重复。

## 报表定义

收款报表按 Payment.PaidAtUtc 汇总曾经成功的 Succeeded / Refunded 金额；退款按 Refund.CompletedAtUtc 汇总 Succeeded。区间净收款=该区间收款-该区间退款。单笔已退款付款仍须计入当时的总收款，否则会重复扣退款。

场地使用率：在选定的已结束时段中，有实际 CheckIn 的时段数 ÷ 非维护开放时段数；分母0显示0/无数据。预约率是另一个指标：Confirmed/Completed/NoShow 的预约时段数 ÷ 对应开放时段数。所有日期筛选先由本地日期换成 UTC 边界。

## 课程依据及扩展说明

- Practical 01/04/05：EF Core、CRUD、实体关系；Practical 10：Room/Type/Reservation 的关联与预约思路。
- Practical 07/10 Helper：手动 Claims/Cookie。老师 Practical 10 使用独立 PasswordHasher 工具；它不等于启用完整 Identity Framework。禁止 AddIdentity、IdentityDbContext、UserManager 等替代课程登录架构。
- Practical 06/08：图片、邮件、日期；Assignment 3.5 列出邮箱验证、密码重置、锁定、PDF、QR、付款 API、AJAX 和图表等附加方向。
- 本项目自研扩展：固定时段占用表、RowVersion、索引、防回调重复、随机 token 与退款幂等。它们不是“老师 Demo 原样代码”；用于正确实现业务，须自己理解并能解释。
- 表结构使用 Data Annotations，不手写 OnModelCreating/Fluent API。EF 自动生成的 migration snapshot 含 modelBuilder 是工具输出，不是手工违反此约束。

这个版本只冻结数据结构与规则，没有实现全部业务功能。EF 不自动运行 MVC 的所有 validation；每个人仍须用 ViewModel、前后端验证和服务端业务检查。

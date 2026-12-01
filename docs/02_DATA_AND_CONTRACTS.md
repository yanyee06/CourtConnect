# 数据草案与模块接口 v0.1

## 待团队确认的默认规则

一家中心、多个场地；固定 60 分钟；一次预约一个时段；提前 14 天；待付款保留 10 分钟；至少提前 24 小时可取消；符合规则的已付款取消全额退款。配置已集中在 appsettings.json，但目前没有业务服务执行这些规则，不能当作已实现。

## 数据关系

| 实体 | 关键关系 / 约束 | Owner |
|---|---|---|
| User | Email 唯一；Admin/Member | A |
| SportType | 一个类型多个场地 | B |
| Facility | SportTypeId；停用而不是删除有历史的场地 | B |
| FacilityPhoto | FacilityId，多图 | B |
| FacilitySlot | FacilityId + StartUtc 唯一 | B |
| Booking | UserId + FacilitySlotId；保存下单价格与历史状态 | C |
| SlotAllocation | FacilitySlotId 主键；BookingId 唯一 | C |
| Payment | BookingId；ProviderReference 唯一；可有多个支付尝试 | D |
| Refund | PaymentId；退款过程独立于取消状态 | D |
| CheckIn | BookingId 唯一；CheckedInByUserId | D |

导航统一 NoAction，避免 SQL Server 多级级联删除路径。用停用/状态更新保留历史。关键可变实体有 RowVersion；更新时仍须捕捉并发异常。

SlotAllocation 表只存当前保留/已确认的占用。取消/过期时在事务内删除对应占用，但保留 Booking。SlotAllocation 指向的 Booking 必须属于同一个 FacilitySlotId：当前实体无法单靠两个外键约束这一跨记录规则，必须在唯一的预约服务中强制验证。

FacilitySlot 唯一开始时间不等于防任意区间重叠；B 必须验证固定网格、结束=开始+60分钟、不重叠、不越过营业时间、不能修改已有预约时段。价格和有效场地的校验都由服务器执行；EF 不自动替你执行全部 MVC DataAnnotations 业务验证。

## 跨模块合同（设计约定，非已实现 API）

- A → 全员：cookie 的 NameIdentifier 存 User.Id，Role 使用 Roles.Admin/Member；账号停用校验由 A 提供。
- B → C：用 FacilitySlot.Id 标识可预约时段。展示数据需要场地名、运动类型、StartUtc、EndUtc、HourlyRate、IsBlocked。前端显示可用不代表提交时仍可用。
- C → D：仅传 Booking.Id，D 重新按当前用户读取有效待付款预约及保存的金额，不接收浏览器金额。写 Payment 前获得 provider 唯一引用。
- D → C：服务端校验 provider 签名、金额、币种、Booking ID 后，在统一事务中更新 Payment 与 Booking。已过期/取消的预约收到迟到付款时不得重新占用，应记录并按商定规则发起退款或人工处理。
- C → D 取消：先验证所有权和时间。在数据库事务里完成取消/释放并建立退款待处理记录；外部退款调用失败可重试，不能谎报退款成功。后续可添加 outbox/idempotency key。

## 状态

Booking：PendingPayment → Confirmed / Expired / Cancelled；Confirmed → Cancelled / Completed。实际到场使用 CheckIn 记录，Completed 由确认后的业务规则触发，不靠付款页面随意修改。
Payment：Pending → Succeeded / Failed；Succeeded → Refunded（预留 PartiallyRefunded）。
Refund：Pending → Succeeded / Failed，失败重试必须使用幂等键。

## 时间、并发与失败情形

数据库使用 UTC DateTimeOffset，页面转换 Asia/Kuala_Lumpur。日期边界要按马来西亚本地日期定义，不要直接拿 UTC 日期比较。
提交预约、维护关闭、取消和超时释放都必须通过服务层事务协调。SlotAllocation 唯一主键可阻止两笔活跃占用，但还需在事务内检查场地/时段有效、锁定或使用合适隔离级别防止维护关闭与预约竞争。数据库唯一键冲突转成友好提示。
超时清理需要定时任务；付款回调和清理争用时必须依赖同一个受保护状态转换，不能各自覆盖。暂时未实现。

## 建议后续扩展

账号 token、营业时间规则、邮件发送记录、provider webhook 去重记录、退款幂等键、审计日志均尚未纳入基础实体；开始相应功能前共同确认。不要把此草案当作最终报告的 entity diagram。

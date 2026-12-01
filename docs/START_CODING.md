> v1.1 更新：C 已加入代码；实际接入请先读 PART_C_HANDOFF.md。以下保留团队原始工作范围。

# 接手顺序与验收

数据库 v1.0 由 leader 定案。字段、状态、跨模块约定看 DATABASE_V1.md；有新需求先说明理由，不要各自改同一个字段的含义。

## A — Swee Jia

第一批：注册、手动 cookie 登录/登出、自己的 profile、Admin 账号管理。User.Id 为公共用户标识；Email 归一化；Role 不接受注册输入。
随后：AccountToken 的邮箱验证/密码恢复、锁定、头像裁剪。对独立 PasswordHasher 的使用参照 Practical 10 Helper，不能启用完整 Identity Framework。
交给全员：真实 Member/Admin 账号、NameIdentifier/Role/SecurityVersion claim 规范。账号停用需让旧 cookie 失效。

## B — Wei Ming

第一批：SportType、Facility CRUD；场地列表切换真实数据库；按规则生成与显示 FacilitySlot；维护关闭。保留 Facility.Id/FacilitySlot.Id，不硬编码种子编号。
随后：FacilityPhoto 多图、拖放、AJAX。
交给 C：可查的实际场地和时段数据。B 不直接创建/取消 Booking，不自行增加 "IsBooked" 字段；是否占用通过 SlotAllocation 判断。

## C — Ong Ning

第一批：按已登录用户与 FacilitySlotId 建立 Booking + SlotAllocation；处理唯一键失败；自己的记录与取消；Admin 预约查询。
随后：日历、通知、提醒、超时释放。所有涉及付款确认/取消/占位的状态转换与 D 共用事务约定。
交给 D：Booking.Id、金额和过期时间，不传浏览器报价。

## D — Yan Yee

第一批：先确认能使用 Stripe 测试环境；Payment pending/成功/失败、签名验证与 PaymentEvent 去重；Refund 全额重试；Admin 手动签到；简单统计。
随后：PDF、QR 扫码、图表。以 Payment.PaidAtUtc / Refund.CompletedAtUtc 为交易报表日期，避免重复扣退款。
交给 C：有效付款确认和退款结果；重复/迟到回调测试结果。

## 共同完成定义

1. 不只展示正常流程，还要演示必填/非法输入、未登录、权限不足、访问别人的记录。
2. 同一时段两个账号同时提交，最多一个占用成功；预约与维护同时提交不会出现关闭场地却确认新预约。
3. Payment 回调重复、迟到、金额错误、取消时付款到达、退款失败有明确处理。
4. 数据库结构已有唯一索引不代表这些业务功能已经实现；对应负责人必须完成事务和状态校验。
5. Models/Program.cs/ApplicationDbContext/Migrations 修改前协调。各自 feature 分支，构建通过后提出合并。

## 收到包后的第一天

Leader：在自己的 Git feature/database-v1 分支应用更新、Update-Database、验证后合入 master。
组员：pull 最新 master、Update-Database，再建/更新自己的 feature 分支。不要各自 Add-Migration Initial 或复制别人的 MDF。
尚未完成登录时，可以开发自己的服务与页面，但不移除正式页面的 Authorize，也不向最终项目加入假管理员登录。

种子数据只有场地和时段，没有用户密码。A 完成账号后再生成测试账号，随后 C/D 接入实际业务数据。

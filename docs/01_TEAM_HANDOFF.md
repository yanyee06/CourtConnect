# 分工与交接

## A — Swee Jia
控制器：AccountController、ProfileController。实体：User。页面：Views/Account、将来的 Views/Profile。
核心：Security；Account Management。
附加：邮箱验证、token 密码重置、失败锁定、头像裁剪。
第一步：实现注册/登录/登出；用用户 ID 作为 ClaimTypes.NameIdentifier，用 Roles 常量发放角色 claim。公开注册只能创建 Member，不能接受表单传来的角色。User.Email 统一规范化并防重复；密码使用带随机 salt 的可靠密码派生算法，不能明文或简单 SHA 存储。停用账号后应使旧 cookie 失效（实现 cookie ValidatePrincipal 或安全版本检查）。
邮件 token 实体未加入草案，实施时先与团队确认一次性使用、过期、哈希存储的设计。登录表单要使用专用 ViewModel 和前后端验证；目前没有登录提交接口。

## B — Wei Ming
控制器：FacilitiesController；新增 AdminFacilitiesController、AvailabilityController。
实体：SportType、Facility、FacilityPhoto、FacilitySlot。
核心：Facility Management；Catalogue；Availability。
附加：多图上传、拖放预览、AJAX 搜索/筛选/排序/分页。现有普通 GET 搜索不是 AJAX 附加功能完成品。
第一步：先实现管理员场地 CRUD，再接数据库列表；最后建立固定时段与维护关闭。Controller 要加 Admin 权限。上传检查类型/大小、生成安全文件名，不信任客户端文件路径。先不建独立营业时间实体，确认营业时间模型后扩展。

## C — Ong Ning
控制器：BookingsController；新增 AdminBookingsController。
实体：Booking、SlotAllocation。输入模型：CreateBookingViewModel。
核心：Booking；History & Cancellation；Admin Booking Management。
附加：互动日历、确认/取消邮件、定时提醒。
第一步：与 B 确定 FacilitySlot 接口，再写可用时段与建立预约。用户 ID、价格、状态必须由服务器决定。
预约成功必须在一个事务内写 Booking 和 SlotAllocation。不能只做 AnyAsync 检查就认为并发安全。所有 Member 查询按当前用户 ID 限制；其他用户的记录返回 404/403。提醒需后台调度与防重复发送记录，待新增设计。

## D — Yan Yee
控制器：PaymentsController；新增 CheckInController、ReportsController。
实体：Payment、Refund、CheckIn。
核心：Payment & Transactions；Check-in；Reporting。
附加：第三方测试支付、PDF 收据、QR 扫码、互动图表。
第一步：与 C 固定 Booking ID / 金额 / 状态约定，再设计测试支付。付款成功只能由验证签名的服务端 provider 回调确认，不能信任浏览器 success URL。重复回调不得重复确认/退款。不要保存卡号/CVV。
CheckIn 和 Reports 的管理员入口必须保护；二维码不是权限，扫码仍需登录、检查状态与重复签到。

## 共用文件协调

Program.cs、Models、ApplicationDbContext、Views/Shared、site.css、Migrations：改前先说明目的，避免多人冲突。建议数据库 migration 由 Ong Ning 统一生成/合并；各成员仍自行完成实体需求及代码。

建议分支：feature/a-accounts、feature/b-facilities、feature/c-bookings、feature/d-payments。先创建一个初始提交再让大家 clone。同一功能用小提交；合并前 build 并展示正常与失败流程。不需要提交 bin/obj/.vs/.mdf/.ldf。

每人交付：代码、正常与错误路径测试结果、截图、模块说明、自己功能的 demo。Leader 协调，不代替其他成员实现模块。

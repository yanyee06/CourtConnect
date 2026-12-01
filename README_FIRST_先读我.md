# CourtConnect v1.1 — 完整源码 + Ong Ning Part C

这是可以独立解压的完整项目，不是补丁。包含数据库 v1 和 Part C 实现。
**A 登录、B 场地管理、D 付款/签到仍由对应组员完成；不是最终可提交成品。**

## 先打开看看（不需要先做数据库）
1. 解压到一个新文件夹，保留旧项目。不要直接覆盖组员的新代码。
2. 用 Visual Studio 2026 打开 `CourtConnect.slnx`，等待 NuGet restore。
3. 运行 CourtConnect；浏览器打开 `https://localhost:7143`。
4. 点 **Book a session** 看日历。默认预览时段不能预约，这是刻意保留的提示。

## 你的 Part C 已加入
- 预约日历、选时段、建立 10 分钟付款占位，服务器计算价格。
- 我的预约、状态/日期筛选、分页、详情、取消与全额退款请求。
- 管理员预约查询、筛选、详情、通知状态。
- 付款确认接口、重复回调检查、迟到付款退款请求。
- 自动释放过期占位、到场/未到场结束处理。
- 确认/取消邮件与提前 24 小时提醒；默认仅生成本地 .eml，不会真的寄信。

## 接上真实数据库
看 `docs/03_DATABASE_SETUP.md`，只需使用现有 migration，不要重建 Initial。
A 完成登录后才能使用受保护的预约页；D 完成付款后才能走完整付费流程。
各组员接入方式在 `docs/PART_C_HANDOFF.md`。测试结果与限制在 `docs/VERIFICATION_PART_C.md`。

## 更新已有 GitHub 项目
这个包没有读取 GitHub 最新提交，不包含组员在远端新写的代码。
先用新文件夹验证；随后在原仓库新建分支，对照复制变更，保留原 `.git`。
组员已经写过的文件必须合并，不能整包覆盖。不要把 MDF、密码、邮件或 bin/obj 上传。
数据库 v1 的字段说明见 `docs/DATABASE_V1.md` 和 `docs/DATA_DICTIONARY.html`。
此前文档属于基础版规划；本文件及 Part C handoff 描述本版实际进度。

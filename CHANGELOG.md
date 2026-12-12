# CHANGELOG

## 1.4.4 (2026-12-12)

### 中文

- 修复腌鱼籽误用其他商品历史价格的问题。不同鱼种的腌鱼籽各自记录行情，虾虎鱼腌鱼籽也能正确识别。商店和出货箱按同一标准价计算，品质加成只算一次。
- 生鱼籽和无法识别原料的加工品按游戏售价出售，不再通过销售记录进入市场或交易所。鱼子酱仍单独定价。
- 更新后首次读档会重建腌鱼籽行情。有效持仓会同步调整结算基准，这次修正不计入盈亏。失效合约按最后结算价自动平仓并释放剩余保证金。已存入交割货物的待交割空单继续按原流程处理。

旧存档可以继续使用。建议更新前备份，读档后正常保存一次即可。部分腌鱼籽需重新积累两天有效报价才能新开仓。已完成的交易不追溯补偿。

本版通过自动化测试，尚未在游戏内实测。如遇异常，请提供鱼种、品质、利润率、出售渠道、显示单价、数量和实际到账金额。

### English

- Fixed an issue where Aged Roe could use another product's price history. Aged Roe now tracks prices separately for each fish species, including Goby. Shops and the shipping bin use the same standard price and apply quality once.
- Unprocessed Roe and artisan goods with an unidentified ingredient sell at the game's price. Selling them no longer adds them to the market or the Exchange. Caviar keeps its own price.
- The first load after updating rebuilds Aged Roe prices. Open positions that remain eligible get a new settlement reference, so the correction itself creates no profit or loss. Ineligible contracts close at their last settlement price and release remaining margin. Pending short deliveries with goods already deposited keep their existing delivery terms.

You can keep your save. Back it up before updating, then load and save normally. Some Aged Roe contracts need two days of valid quotes before you can open new positions. Past sales are not reimbursed.

This build passed automated checks. In-game testing is still pending. If you spot a price mismatch, please include the fish species, quality, profit margin, sale channel, displayed unit price, quantity and amount received.

## 1.4.3

- Financial Manual 新增按住鼠标左键或触摸后上下拖动正文滚动，并保留原有鼠标滚轮操作。
- Exchange 创建页外层、商品列表和持仓列表新增按住鼠标左键或触摸拖动滚动；鼠标滚轮、原有边界和轻点选择继续保留，拖动后不会误选商品或持仓。
- Market Price 搜索改用原版 `TextBox` 输入链路；PC 键盘输入继续保留，Android 点击时进入原版文字输入菜单，系统键盘效果仍需玩家实机验证。
- 交易所账户页保留原有自定义金额输入，并新增 `+100`、`+1K`、`+10K`、`+100K`、`清零` 快捷金额按钮；所有按钮与原输入框共用同一金额。
- 快捷金额按钮用于 Android 系统键盘未弹出时的基础输入补充，不会直接执行转账，也不属于完整 Android 适配；Android 实机效果仍需玩家验证。
- 本次仅为基础触屏滚动适配，不属于完整 Android UI 重构；Android 实机效果仍需玩家验证。
- 将 Mod 版本更新为 `1.4.3`。

## 1.4.2

- 修复带品质物品的商店售价、出货箱结算和 Tooltip，使其在普通品质标准 Market Price 上只应用一次品质系数。
- 修复 Exchange 多头实物交割超过单堆上限时的物品丢失；交割现在会按实际堆叠上限拆分并在背包容量不足时完整失败。
- Restored 7-day contract eligibility for fast-growing crops and fruit-tree produce.
- 将 Mod 版本更新为 `1.4.2`。

## 文档整理

- 删除复杂的分散工作流文档，改为一个中文优先的 `PROJECT_DOCUMENTATION.md` 项目总文档。
- 简化 `README.md`，让它只作为项目入口和阅读指引。
- 简化 `.gitignore`，保留当前项目需要的基础忽略规则。
- 保留 `CHANGELOG.md` 作为轻量变更记录。
- 本次没有修改业务代码。

## Historical Notes

- [F] Git history contains tags `v1.2.2` and `v1.2.3`.
- [F] Git history records `1.3.0`, `1.3.1`, `1.3.3`, `1.3.4`, `1.4.0`, and `1.4.1` commits.
- [P] Gmail recovery contains older project-total documents for 1.0-1.3.4, tax details, market pricing, and Exchange planning. See `PROJECT_DOCUMENTATION.md`.

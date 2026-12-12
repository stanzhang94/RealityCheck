# Reality Check 项目总文档

本文档是 Reality Check 的唯一项目总文档，给 Stan、Codex 和以后接手项目的 AI 使用。

标注规则：

- `[F]`：当前源码、manifest、git 历史或本地文件可以直接支持。
- `[P]`：根据旧邮件、旧文档或代码结构推断，尚未完全等同于当前事实。
- `[U]`：当前无法确认。

旧邮件和 Nexus 资料只作为历史资料。当前事实以本地源码、`manifest.json`、git 历史和实际运行结果为准。

## 1. 项目一句话说明

Reality Check 是 Stan 的 Stardew Valley 本地 SMAPI Mod，用财务报表、税务、市场价格和 Exchange 系统，让农场经营更接近有财务压力、有市场波动、有账本反馈的状态。[F]

## 2. 当前版本与运行环境

| 项目 | 当前状态 | 来源 |
| --- | --- | --- |
| Mod 名称 | Reality Check | `manifest.json` [F] |
| 作者 | Stan | `manifest.json` [F] |
| 当前版本 | `1.4.4` | `manifest.json` [F] |
| UniqueID | `Stan.RealityCheck` | `manifest.json` [F] |
| Entry DLL | `RealityCheck.dll` | `manifest.json` [F] |
| 最低 SMAPI API | `4.0.0` | `manifest.json` [F] |
| .NET TargetFramework | `net6.0` | `RealityCheck.csproj` [F] |
| 主要依赖 | `Pathoschild.Stardew.ModBuildConfig` `4.3.0`，`Lib.Harmony` `2.3.3` | `RealityCheck.csproj` [F] |
| 默认 Financial Manual 热键 | `O` | `Data/ModConfig.cs` [F] |
| 本地构建环境 | Stardew Valley 1.6.15、SMAPI 4.5.2、.NET SDK 8.0.428 | Windows 构建与程序集核对 [F] |
| Windows 源码目录 | `D:\RealityCheck` | 本地开发环境，其他电脑按实际路径配置 [F] |
| 当前工作流 | `main` 单线开发，当前任务不创建 PR | 本次任务要求和当前 git 状态 [F] |
| 最近一次 `dotnet build` | `1.4.4` Release 构建，0 警告、0 错误 | 本地构建结果 [F] |
| Nexus 安装包 | `RealityCheck-1.4.4.zip`，顶层目录为 `RealityCheck/`，只包含 DLL、manifest 和 5 个翻译文件 | 本次打包清单 [F] |
| 当前验证 | `1.4.4` 自动化验证通过，真实存档与游戏内验证待反馈 | 见 13.2 [F][U] |
| 游戏内 UI 验证 | `1.4.2` 三项修复已完成人工测试；`1.4.3` 拖动滚动尚需玩家实机验证 | Stan 人工验收与当前任务范围 [F][U] |

`1.4.3` 为 Financial Manual 增加按住鼠标左键或触摸后上下拖动正文滚动，并为 Exchange 转账金额增加触屏快捷按钮；这不是完整 Android UI 适配，不改变财务、税务、市场价格、Exchange 资金口径或存档逻辑。[F]

## 3. 当前项目包含的主要功能

| 功能 | 当前状态 | 主要源码位置 |
| --- | --- | --- |
| 财务账本 | 记录收入、支出、税款、医保、Exchange 转账和未分类收入。 | `Services/LedgerService.cs`、`Models/LedgerEntry.cs` [F] |
| Financial Manual | 游戏内财务手册，包含日报、季度报、年报、税务和 Market Price 页面；支持鼠标滚轮及正文拖动滚动。 | `UI/FinanceMenu.cs` [F] |
| 所得税 | 每周结算，对 Shipping Bin 收入按整档税率征税。 | `Services/TaxService.cs`、`Data/ModConfig.cs` [F] |
| 房产税 | 每日评估建筑、温室、房屋升级和农业扣除，每周汇总结算。 | `Services/TaxService.cs` [F] |
| 经营资产税 | 每日扫描机器数量，超过阈值后按机器类型和规模倍率征税。 | `Services/TaxService.cs`、`Data/ModConfig.cs` [F] |
| 税单 UI | 每周税单邮件和自定义税单界面。 | `Services/TaxNoticeService.cs`、`Services/TaxNoticeMailRouter.cs`、`UI/TaxNoticeMenu.cs` [F] |
| 医保系统 | 记录每日医保保费、医疗支出和医保报销。 | `Events/ExpenseEvents.cs`、`Models/HealthInsuranceClaim.cs` [F] |
| 市场价格系统 | 根据趋势、天气、节日、淡季、品类和历史价格生成 Market Price。 | `Services/MarketPriceService.cs`、`Services/MarketTrendService.cs` [F] |
| Market Price UI | Financial Manual 内的市场价格表，支持搜索、排序、收藏和历史图表。 | `UI/FinanceMenu.cs` [F] |
| Shipping Bin 市场结算 | 出货箱收入可以按 Market Price 结算。 | `Events/IncomeEvents.cs`、`Services/MarketPriceService.cs` [F] |
| 商店出售市场价格 | 商店售卖通过 Harmony patch 接入市场价格与账本。 | `Patches/ShopSalePatch.cs`、`Patches/ShopSaleMarketPricePatch.cs` [F] |
| Tooltip 市场价格 | 物品 tooltip 中显示市场价格信息。 | `Patches/TooltipMarketPricePatch.cs` [F] |
| Exchange | Pelican Town Commodity Exchange，含账户、保证金、持仓、平仓、交割、违约和债务。 | `Services/ExchangeService.cs`、`UI/ExchangeMenu.cs`、`Data/ExchangeSaveData.cs` [F] |
| 多语言 | 默认、中文、日文、德文、法文文本文件。 | `i18n/` [F] |

## 4. 项目目录和代码结构

| 路径 | 作用 |
| --- | --- |
| `ModEntry.cs` | Mod 入口。初始化配置、账本、税务、市场、Exchange、Harmony patch、事件和热键。 [F] |
| `RealityCheck.csproj` | .NET 6 项目文件和 SMAPI 构建依赖。 [F] |
| `manifest.json` | SMAPI manifest，记录名称、版本、入口 DLL、最低 API。 [F] |
| `Data/` | 配置和存档数据模型，例如 `ModConfig`、`SaveData`、`MarketTrendSaveData`、`ExchangeSaveData`。 [F] |
| `Models/` | 账本、税务、市场价格、Exchange 和报表使用的数据结构。 [F] |
| `Services/` | 核心逻辑层：账本、税务、市场价格、市场趋势、Exchange、统计分析、配置、邮件和本地化。 [F] |
| `Events/` | SMAPI 事件接入：收入、支出、税务每日检查。 [F] |
| `Patches/` | Harmony patch：商店出售、tooltip、shipping trace 等。 [F] |
| `UI/` | 游戏内菜单：Financial Manual、Exchange、Tax Notice。 [F] |
| `i18n/` | 本地化文本。 [F] |

`1.4.2` 至 `1.4.3` 相关源码与关键方法：[F]

| 文件 | 关键方法 | 当前职责 |
| --- | --- | --- |
| `Services/MarketPriceService.cs` | `GetShippingBinMarketSellPrice`、`GetShopSaleMarketUnitPrice` | 取得普通品质标准 Market Price，并为玩家持有的具体物品生成最终品质售价。 |
| `Services/MarketPriceService.cs` | `GetNormalQualityVanillaUnitPrice`、`ApplyItemQualityToStandardMarketPrice`、`GetQualityPriceNumerator` | 探测普通品质 fallback，集中应用一次品质倍率，并按正整数价格截断小数。 |
| `Patches/ShopSaleMarketPricePatch.cs` | `ObjectSellToStorePricePostfix` | 将商店出售接入最终 Market Price，同时跳过内部普通品质探测，防止递归。 |
| `Patches/TooltipMarketPricePatch.cs` | `ObjectSellToStorePricePostfix`、`GetMarketUnitPriceSafely` | 将背包和箱子 Tooltip 接入与实际出售一致的最终品质售价。 |
| `Events/IncomeEvents.cs` | `OnDayEnding` | 按最终品质市场价汇总 Shipping Bin，供实际结算、账本和税务使用。 |
| `Services/ExchangeService.cs` | `ExecuteLongDelivery`、`CreateDeliveryItemStacks` | 计算完整多头交割数量，并按物品实际最大堆叠量创建合法 Stack。 |
| `Services/ExchangeService.cs` | `CanInventoryAcceptAllItems`、`TryAddItemsToInventoryAtomically`、`RestoreInventorySnapshot` | 预演背包容量，执行一次性交割，并在意外失败时恢复交割前背包状态。 |
| `Services/ExchangeContractCatalogService.cs` | `SupportsSevenDayRawCrop`、`IsFruitTreeProduct`、`TryGetCropGrowthDaysForHarvestItem` | 从 Stardew Valley 1.6 数据判断地面作物和果树产物的 7 日合约资格。 |
| `UI/FinanceMenu.cs` | `receiveScrollWheelAction`、`leftClickHeld`、`releaseLeftClick`、`ChangeScrollOffset` | 让滚轮和按住拖动共用现有 `scrollOffset`、内容高度与上下边界，并在拖动后阻止 Market Price 行误触。 |
| `UI/ExchangeMenu.cs` | `TryHandleTransferQuickAmountClick`、`AddTransferQuickAmount`、`GetTransferQuickAmountButtonBounds` | 让五个触屏快捷按钮安全修改原有转账金额，并让绘制与点击共用同一组布局矩形。 |

## 5. 税务系统总说明

税务系统分为三类税：所得税、房产税、经营资产税。[F]

税务节奏：

- 每天开始时，`TaxEvents.OnDayStarted` 会尝试结算上一税周，并生成当天房产税和经营资产税评估。[F]
- 结算日是每月 1、8、15、22 日。[F]
- 8 日结算本季 1-7 日，15 日结算 8-14 日，22 日结算 15-21 日，1 日结算上季 22-28 日。[F]
- 如果某个税周已经有记录，源码会跳过重复结算。[F]
- 税款会通过 `LedgerService.ChargeObligation` 进入账本义务，不只是 UI 展示。[F]
- 如果启用税单邮件，结算后会发送 Tax Notice。[F]

税务系统的核心原则来自旧资料：所得税看申报的出货箱收入，房产税看固定资产和潜在收益，经营资产税看生产能力和规模，而不是逐台机器当天是否实际开工。[P]

## 6. 所得税公式

当前源码使用“整档税率”，不是边际税率。[F]

公式：

```text
周应税出货箱收入 = 本税周内 Type == "Income" 且来源为 Shipping Bin 的账本收入合计
适用税率 = 最后一个 MinimumTaxableIncome <= 周应税出货箱收入 的税档 Rate
所得税 = floor(周应税出货箱收入 * 适用税率)
```

税档：

| 周应税出货箱收入 | 税率 | 来源 |
| --- | ---: | --- |
| `0g+` | `0%` | `Data/ModConfig.cs` [F] |
| `5001g+` | `5%` | `Data/ModConfig.cs` [F] |
| `20001g+` | `8%` | `Data/ModConfig.cs` [F] |
| `50001g+` | `12%` | `Data/ModConfig.cs` [F] |
| `100001g+` | `15%` | `Data/ModConfig.cs` [F] |

旧税务资料说明：商店出售更像现金交易，不进入所得税口径；出货箱收入是申报收入，所以进入所得税。[P] 当前源码中所得税只取 Shipping Bin 收入。[F]

## 7. 房产税公式

房产税每天评估一次，每周结算时把本税周的每日评估相加并四舍五入到整数。[F]

当前公式：

```text
RC = Replacement Cost Amount
IPV = Income Potential Value Amount
UP = Utility Premium Amount
RSP = Risk Shield Premium Amount
DF = Depreciation Factor
AD = Agricultural Deduction
AF = Administrative Fee
DFee = Documentation Fee

每日评估资产价值 = (RC + IPV + UP + RSP) * DF
每日应税房产额 = max(0, 每日评估资产价值 - AD)
每日房产税 = 每日应税房产额 + AF + DFee
周房产税 = round(本税周每日房产税合计, AwayFromZero)
```

房产税关键表：

| 项目 | 当前源码值 | 当前公式用途 | 设计来源 | 源码位置 | 确认状态 |
| --- | --- | --- | --- | --- | --- |
| 房产税结算口径 | 每日评估，周结算求和 | 得到周房产税 | 旧税务资料说明房产税看固定资产和潜在收益 | `TaxService.GetPropertyTaxAmountForPeriod` | [F] |
| 折旧系数 | 第 1 年 `1.00`，第 2 年 `0.95`，第 3 年 `0.90`，第 4 年 `0.85`，第 5 年起 `0.80` | 乘到资产评估值 | 旧税务资料提到随年份折旧 | `TaxService.GetDepreciationFactor` | [F] |
| 农业扣除 | 每周最高 `1000g`，每日最高 `1000 / 7` | 从评估资产价值中扣除 | 旧税务资料提到鼓励户外种植 | `ModConfig.PropertyTax`、`TaxService.GetTodayAgriculturalDeduction` | [F] |
| 农业扣除比例 | 户外已种作物格数 / `3427`，限制在 0-1 | 决定当天农业扣除 | 源码当前实现；旧资料中曾讨论季末锁定等方案，以源码为准 | `TaxService.CountOutdoorPlantedTiles` | [F] |
| 行政费 | 每周 `50g`，每日 `50 / 7` | 直接加到每日房产税 | 源码配置 | `ModConfig.PropertyTax`、`TaxService.GetDailyAdministrativeFee` | [F] |
| 文件费 | 每周 `10g`，每日 `10 / 7` | 直接加到每日房产税 | 源码配置 | `ModConfig.PropertyTax`、`TaxService.GetDailyDocumentationFee` | [F] |
| 房屋升级 1 | `10000 / 80 / 7` | 加入 RC | 源码当前值 | `TaxService.AddFarmhouseAssessment` | [F] |
| 房屋升级 2 | `75000 / 80 / 7` | 加入 RC | 源码当前值 | `TaxService.AddFarmhouseAssessment` | [F] |
| 房屋升级 3+ | `175000 / 80 / 7` | 加入 RC | 源码当前值 | `TaxService.AddFarmhouseAssessment` | [F] |
| Coop | RC `4000 / 80 / 7`，IPV `4 * 175 / 7` | 加入建筑评估 | 源码当前值；旧资料说明 IPV 是潜在收益而非实际收益 | `TaxService.GetBuildingPropertyTaxConfig` | [F] |
| Big Coop | RC `14000 / 80 / 7`，IPV `8 * 175 / 7` | 加入建筑评估 | 同上 | `TaxService.GetBuildingPropertyTaxConfig` | [F] |
| Deluxe Coop | RC `34000 / 80 / 7`，IPV `12 * 175 / 7` | 加入建筑评估 | 同上 | `TaxService.GetBuildingPropertyTaxConfig` | [F] |
| Barn | RC `6000 / 80 / 7`，IPV `4 * 175 / 7` | 加入建筑评估 | 同上 | `TaxService.GetBuildingPropertyTaxConfig` | [F] |
| Big Barn | RC `18000 / 80 / 7`，IPV `8 * 175 / 7` | 加入建筑评估 | 同上 | `TaxService.GetBuildingPropertyTaxConfig` | [F] |
| Deluxe Barn | RC `43000 / 80 / 7`，IPV `12 * 175 / 7` | 加入建筑评估 | 同上 | `TaxService.GetBuildingPropertyTaxConfig` | [F] |
| Utility 建筑 | RC `constructionCost / 80 / 7`，UP `RC * 0.2` | 加入建筑评估 | 旧税务资料说明 Utility Premium 是便利性溢价 | `TaxService.CreateUtilityConfig` | [F] |
| Utility 建筑成本 | Fish Pond `5000`，Mill `2500`，Shed `15000`，Big Shed `35000`，Silo `100`，Slime Hutch `10000`，Stable `10000`，Well `1000`，Shipping Bin `250`，Pet Bowl `5000`，Earth/Water Obelisk `500000`，Desert/Island Obelisk `1000000`，Junimo Hut `20000`，Gold Clock `10000000` | 计算 Utility RC 和 UP | 源码当前值 | `TaxService.GetBuildingPropertyTaxConfig` | [F] |
| Cabin | RC `100 / 80 / 7` | 加入建筑评估 | 源码当前值 | `TaxService.GetBuildingPropertyTaxConfig` | [F] |
| Greenhouse | RC `35000 / 80 / 7`，IPV `120 * 13.125 / 7`，RSP `IPV * 2` | 温室解锁后加入评估 | 旧资料说明 RSP 是稳定、跨季节、免风险生产能力 | `TaxService.GetGreenhousePropertyTaxConfig` | [F] |
| 80 周摊销 | `80 = 5 年 * 16 周` | 建筑 RC 的摊销周期 | 旧税务资料说明 | 多处 RC 公式 | [P] |

当前没有在本次任务中进游戏重新验证房产税 UI 和实际结算金额。[U]

## 8. 经营资产税公式

经营资产税每天扫描机器数量，每周结算时把本税周每日评估直接相加。[F]

扫描范围：

- `Game1.locations` 中的地点。[F]
- 农场建筑室内空间。[F]
- Cellar 只在主玩家房屋升级到 3 级后纳入；非主 cellar 会排除。[F]

纳税对象：

- Keg
- Preserves Jar
- Cask
- Bee House
- Mayonnaise Machine
- Cheese Press
- Loom
- Oil Maker
- Dehydrator
- Fish Smoker

当前公式：

```text
threshold = 20

如果 count <= threshold:
    taxableCount = 0
否则:
    taxableCount = count

scaleMultiplier:
    count >= 100 => 2.0
    count >= 50  => 1.5
    其他        => 1.0

单类机器每日经营资产税 =
    round(taxableCount * dailyTaxRate * scaleMultiplier, AwayFromZero)

当日经营资产税 =
    所有机器类型每日经营资产税之和

周经营资产税 =
    本税周每日经营资产税之和
```

注意：当前源码在超过 20 台后，对该类机器的全部数量征税，不是只对超过 20 台的部分征税。[F]

经营资产税税率和历史设计来源：

| 机器 | 当前每日税率 | 历史代表物品/逻辑摘要 | 当前公式用途 | 来源 |
| --- | ---: | --- | --- | --- |
| Keg | `48` | Starfruit Wine，旧资料按高价值单轮利润、处理天数和 20% 税率推导 | `count * 48 * scaleMultiplier` | `Data/ModConfig.cs` [F]，Gmail 税务总详情 [P] |
| Preserves Jar | `64` | Starfruit Jelly | `count * 64 * scaleMultiplier` | 同上 |
| Cask | `8` | Starfruit Wine 升铱星，长周期摊销 | `count * 8 * scaleMultiplier` | 同上 |
| Bee House | `34` | Fairy Rose Honey | `count * 34 * scaleMultiplier` | 同上 |
| Mayonnaise Machine | `260` | Ostrich Egg 到 10x Mayonnaise | `count * 260 * scaleMultiplier` | 同上 |
| Cheese Press | `51` | Large Goat Milk 到 Gold Goat Cheese | `count * 51 * scaleMultiplier` | 同上 |
| Loom | `26` | Wool 到 Cloth | `count * 26 * scaleMultiplier` | 同上 |
| Oil Maker | `88` | Truffle 到 Truffle Oil | `count * 88 * scaleMultiplier` | 同上 |
| Dehydrator | `380` | 5x Starfruit 到 Dried Starfruit | `count * 380 * scaleMultiplier` | 同上 |
| Fish Smoker | `137` | Lava Eel + Coal 到 Smoked Lava Eel | `count * 137 * scaleMultiplier` | 同上 |

旧税务资料说明：经营资产税评估的是“生产能力”，不是机器当天实际使用情况；税率来自高价值代表用法，低价值或空闲状态不会降低评估。[P]

## 9. 市场价格系统

市场价格系统由 `MarketPriceService` 和 `MarketTrendService` 主导。[F]

当前源码事实：

- 市场趋势存档 key 是 `market-trend-state`。[F]
- 当前定价模型版本是 `16.9-market-balance-v1`。[F]
- 市场价格历史最多保留 28 天。[F]
- 单日物品基础随机因子范围是 `0.95` 到 `1.05`。[F]
- Soft 区间是 `0.75` 到 `1.35`，Hard 区间是 `0.55` 到 `1.60`。[F]
- StrongUp 和 StrongDown 的每日变化幅度为 5%-9%。[F]
- 市场价格表会记录历史价格，用于 UI 历史图表。[F]
- Shipping Bin 可以启用市场价结算，默认启用。[F]
- Shop Sale 和 Tooltip 通过 Harmony patch 接入市场价格。[F]
- `1.4.2` 继续只维护普通品质的标准 Market Price；品质不进入 market key、市场历史、走势图或 Exchange 标准合约报价。[F]
- 玩家查看或出售具体物品时，银星、金星、铱星只在最终售价层应用一次原版品质倍率；普通品质标准价保持不变。[F]
- Tooltip、商店出售、Shipping Bin 实际结算、财务账本和税务收入使用一致的最终品质售价。[F]

### 9.1 1.4.2 品质售价修复

`1.4.1` 的问题是：当同一商品已经存在上一日市场历史时，递归市场价格会按统一的 `marketCommodityKey` 返回标准 Market Price。商店、Shipping Bin 和 Tooltip 随后直接使用这个价格，导致普通、银星、金星、铱星具体物品表现为相同售价。[F]

`1.4.2` 将“标准商品市场价格”和“玩家具体物品最终售价”明确分层：[F]

```text
具体物品
→ 创建同一物品的普通品质副本（Quality = 0）
→ 取得普通品质原版 sellToStorePrice fallback
→ 读取或计算普通品质标准 Market Price
→ 只在最终具体物品售价层应用一次当前物品自身的 Quality
```

最终正价格使用整数除法截断小数，不四舍五入：[F]

| Quality | 品质 | 最终售价 |
| ---: | --- | --- |
| `0` | 普通 | `标准 Market Price × 4 / 4`，即标准价不变 |
| `1` | 银星 | `floor(标准 Market Price × 5 / 4)` |
| `2` | 金星 | `floor(标准 Market Price × 6 / 4)` |
| `4` | 铱星 | `floor(标准 Market Price × 8 / 4)` |

无上一日市场历史或商品首次出现时，`GetNormalQualityVanillaUnitPrice` 会先用 `Quality = 0` 的副本取得普通品质 fallback，再计算标准 Market Price，最后才应用当前成品品质。因此不会把已经含品质的 `vanillaUnitPrice` 再乘一次品质倍率。[F]

普通品质标准价格仍是市场历史、Market Price 表、走势图和 Exchange 合约目录的唯一价格。品质不会创建独立 market key，不会写入独立历史，也不会根据玩家背包物品品质改变交易所报价。[F]

品质只读取当前出售或显示成品自身的 `Quality`，不会追溯原材料品质。Fence、Tackle 和不受市场系统管理的特殊物品继续走原版特殊价格路径，不无条件套用品质公式。[F]

旧市场资料说明：1.3.x 的重点是让价格波动有惯性、有上下限、不会长期单向漂移，同时保留玩家能观察到的 Market Price 反馈。[P]

### 9.2 腌鱼籽和原料识别（1.4.4）

- 生鱼籽 `(O)812` 的分类为 -23，不参与物价波动。鱼子酱 `(O)445` 维持独立报价。原版腌鱼籽 `(O)447` 按鱼种生成 `Artisan:AgedRoe:(O)<鱼种ID>`，包括原版虾虎鱼 `Goby`。鲟鱼籽加工为鱼子酱。[F]
- 腌鱼籽使用游戏根据原料鱼生成的普通品质成品作为起点。后续按各自的历史价格递推。原料传导取对应鱼类当日综合变化的 50%，另计成品自身的趋势与日波动。商店和出货箱只在最终价格上计算一次品质。[F]
- 商品分类和普通品质售价至少 10g 的门槛保持不变。卖出记录不能绕过分类和原料校验。无来源的通用模板或无法确认来源的加工品使用游戏自身售价，正常记账，不生成独立行情或新合约。固定商品如野蜂蜜保留原有规则。[F]
- 交易所另行校验商品身份、价格历史和合约资格。重新建立行情后，符合条件的商品至少需要两个日期的有效价格记录才能开新仓。有仓位但缺少销售记录时仅维护持仓结算报价。[F]
- 这次只修复原版腌鱼籽，未增加第三方 Mod 兼容。胡萝卜、西蓝花、金皮西葫芦和霜瓜的原料按既有规则波动。它们的腌菜、汁、果酱、酒或果干仍按游戏售价出售，本版保留此行为。[F]

相关代码见 `ArtisanIdentityService`、`MarketCategoryResolver`、`MarketPriceService`、`ExchangeContractCatalogService` 和 `ExchangeService`。[F]

## 10. 财务报表系统

财务报表由账本和统计服务支持，主要在 Financial Manual 中展示。[F]

当前 UI 页面：

- Daily：当天收入、支出和净额。[F]
- Seasonal：本季累计和每日趋势。[F]
- Annual：全年累计和趋势。[F]
- Tax：当前税务估算、历史税单摘要。[F]
- Market：Market Price 表格、搜索、排序、收藏和价格历史图表。[F]

收入来源包括 Shipping Bin、Shop Sale、Exchange Transfer 和未分类收入等，具体取决于事件和 patch 是否能识别来源。[F] 全局未分类收入 fallback 会把未被专门识别的增收记为 `RC.UnclassifiedIncome`。[F]

## 11. Financial Manual / UI 说明

打开方式：

1. 启动 SMAPI。
2. 进入存档。
3. 默认按 `O` 打开 Financial Manual。[F]
4. 如果已经生成 `config.json`，热键由 `OpenReportKey` 控制。[F]

Financial Manual 里需要重点检查：

- Daily/Seasonal/Annual 页面是否显示收入、支出、净额和明细。
- Tax 页面是否显示所得税、房产税、经营资产税和历史税单。
- Market 页面是否能搜索、排序、收藏，并打开某个商品的历史价格图。
- Exchange 按钮是否能打开 Exchange UI。

`1.4.3` 的正文滚动规则：[F]

- 在可滚动正文区域按住鼠标左键或触摸并上下拖动；向上拖查看下方内容，向下拖返回上方内容。
- 拖动与鼠标滚轮共用现有 `scrollOffset`、`GetMaxScrollOffset()` 和绘制偏移，不存在独立 Android 滚动状态。
- 约 8 像素的纵向阈值用于区分点击与拖动；超过阈值后，松手不会触发 Market Price 商品行。
- 关闭按钮、顶部标签、搜索框、排序栏、收藏按钮、Market Price 返回按钮和 Exchange 入口不启动正文拖动。
- 此功能覆盖当前由 Financial Manual 统一滚动偏移控制的 Daily、Seasonal、Annual、Tax、Market Price 列表和商品历史详情。
- 这是基础触屏操作补充，不包含菜单尺寸调整、惯性、回弹、Android 平台判断或完整 Android UI 重构。

`1.4.3` 后续手机端交互补充：[F]

- Exchange 创建页外层继续使用 `createPageScrollOffset` 像素滚动，商品列表和持仓列表继续分别使用 `commodityListScrollIndex`、`positionsListScrollIndex` 行索引滚动；三个区域均支持鼠标滚轮与按住鼠标左键或触摸拖动。
- Exchange 拖动沿用约 8 像素阈值。商品行和持仓行的轻点选择延迟到松手处理；一旦达到拖动阈值，该次松手不会执行行操作。顶部标签、筛选、方向、期限、手数、创建、转账、补仓、平仓、交割和确认弹窗不启动拖动。
- Market Price 搜索不再让 `FinanceMenu` 自身直接充当 `IKeyboardSubscriber`，而是由原版 `TextBox` 独占键盘订阅；搜索位置、尺寸、字符串和现有筛选逻辑保持不变。
- PC 继续在原搜索框内使用实体键盘。Android 点击搜索框时进入原版 `TitleTextInputMenu`，完成或取消后返回同一个 Financial Manual 实例，因此当前标签、排序、收藏和滚动状态不会重建。
- 本次仍不是完整 Android 适配；Android 系统键盘是否弹出、中文输入法、返回键和触摸手感必须由玩家实机验证。[U]

Exchange UI 当前包含账户、创建合约、持仓等页面，并支持 Long/Short、保证金、平仓、交割和违约相关操作。[F]

`1.4.2` Exchange 修复规则：[F]

- 大额多头实物交割按物品实际 `maximumStackSize()` 拆分为合法 Stack。
- 交割保持原子性：只有全部物品都能放进背包才成功；空间不足时不发放任何物品、不扣款、不记录成功，合约保持 `PendingDelivery`。
- 多头交割不使用 `DeliveryStorage`，不支持分批领取。
- 原始地面作物的 7 日合约资格按 `Data/Crops` 的首次成熟周期判断；`DaysInPhase` 总和不超过 7 天才支持。
- 资格判断不计算生长激素、农业学家或特殊灌溉加速；可重复收获作物仍只看首次成熟周期，不看再生间隔。
- `Data/FruitTrees` 中成熟果树的水果允许 7 日合约，因为交易的是成熟果树的日常果实产出；14 日和 28 日资格不变。

上述 `1.4.2` 三项修复已完成针对性游戏内人工验证。[F]

### 11.1 1.4.2 大额多头实物交割

多头到期后仍使用一次性交割设计，不新增待领取仓库。`CreateDeliveryItemStacks` 先根据合约 `TotalQuantity` 创建交割物品模板，读取该物品实际 `maximumStackSize()`，再把完整数量拆成多个合法 Stack；源码不再假设所有物品都固定为 999，也不再把完整数量写入一个超限 Stack。[F]

正式发货前，`CanInventoryAcceptAllItems` 会在背包副本上模拟：[F]

- 与已有同类物品堆合并后的剩余容量；
- 每个空槽可容纳的合法 Stack；
- 全部交割物品是否能一次性进入背包。

预检查失败时，合约不发生任何财务或物品变化：不发物品、不扣 Exchange 交割款、不写 Long Delivery 成功历史，状态保持 `PendingDelivery`，玩家可以整理背包后再次执行。[F]

预检查通过后，`TryAddItemsToInventoryAtomically` 会保存背包原物品引用和原 Stack，再逐堆加入。如果正式加入期间仍发生异常或返回失败，`RestoreInventorySnapshot` 会恢复交割前背包状态；只有全部物品加入成功后才扣完整交割款、记录完整数量与金额，并最后把合约标记为 `Delivered`。[F]

当前明确不采用的方案：[F]

- 不把多头应收物品写入 `DeliveryStorage`；
- 不支持分批领取；
- 不掉落到地面；
- 不通过邮件补发。

以最大堆叠量 999 的标准商品为例，200 手等于 20,000 件，会拆成 20 堆 999 加 1 堆 20，共 21 堆。999 手等于 99,900 件，需要 100 个完整 Stack，超过原版背包容量时会在预检查阶段完整失败。[F]

### 11.2 1.4.2 的 7 日合约资格

非原始 Fruit/Vegetable 商品继续支持 7 日合约。原始地面作物通过 `Game1.cropData` / `Data/Crops` 匹配 `HarvestItemId`，把各生长阶段 `DaysInPhase` 相加，得到基础首次成熟周期：[F]

```text
首次成熟天数 = sum(DaysInPhase)
首次成熟天数 <= 7 → 支持 7 日合约
首次成熟天数 > 7  → 不支持 7 日合约
```

该判断不计算生长激素、农业学家职业或特殊灌溉缩短时间。可重复收获作物只看第一次成熟周期，不使用 `RegrowDays`。因此未碾米按普通 8 天判断，芋头按普通 10 天判断；芋头仍受现有商品排除表控制，不因此重新进入交易商品池。[F]

果树产物通过 `Game1.fruitTreeData` / `Data/FruitTrees` 的 `FruitTreeData.Fruit` 数据识别，匹配 `ItemId` 和 `RandomItemId`，不使用中文名、英文名或本地化显示名称，也不维护手写水果名单。成熟果树水果全部支持 7 日合约，因为合约对应成熟果树的日常产出，而不是树苗的 28 天成熟期。[F]

代表性资格结果：[F]

| 商品 | 基础生产依据 | 7 日合约 |
| --- | --- | --- |
| Parsnip | 地面作物，首次成熟 4 天 | 支持 |
| Hot Pepper | 地面作物，首次成熟 5 天 | 支持 |
| Cranberries | 地面作物，首次成熟 7 天 | 支持 |
| Apple | 成熟果树产物 | 支持 |
| Strawberry | 地面作物，首次成熟 8 天 | 不支持 |
| Unmilled Rice | 普通地面周期 8 天 | 不支持 |
| Blueberry | 地面作物，首次成熟 13 天 | 不支持 |
| Pumpkin | 地面作物，首次成熟 13 天 | 不支持 |

如果找不到对应 Crop 或 FruitTree 数据，或数据读取发生异常，目录服务会写 Trace 日志并对原始 Fruit/Vegetable 保守返回 `false`，不会让 Exchange UI 崩溃。现有 `ExcludedRawCommodityItemIds`、14 日合约和 28 日合约规则完全不变。[F]

## 12. 数据与存档

Reality Check 会写入 SMAPI save data。不要随便改这些结构。[F]

| Save key | 数据模型 | 内容 |
| --- | --- | --- |
| `save-data` | `SaveData` | 账本、税务记录、每日房产税评估、每日经营资产税评估、已签税单、医保记录、未清余额、Market Price 收藏。 [F] |
| `market-trend-state` | `MarketTrendSaveData` | 当前市场定价模型版本、趋势状态、价格历史。 [F] |
| `exchange-data` | `ExchangeSaveData` | Exchange 账户、合约序号、每日结算日期。 [F] |

任何字段删除、改名、类型变化，都可能影响旧存档读取。必须先设计迁移方案并得到 Stan 明确确认。[F]

### 12.1 旧存档升级到 1.4.4

1. 建议先备份整个存档。替换 Mod 文件并保留个人 `config.json`，正常读档即可。无需控制台指令或新开农场。[F]
2. `ModEntry.OnSaveLoaded` 读取账本、交易所和市场数据后，在刷新当日行情和交易所日结前执行 `MarketTrendService.MigrateArtisanPrices`。每个存档单独记录 `AgedRoePriceMigrationVersion = 1`。完成游戏保存后保留标记，未保存退出则下次从上次存档重新处理。[F]
3. 重建各鱼种腌鱼籽的标准价和趋势，包括原先正常的该类行情。清除失效模板、生鱼籽及无法识别来源的加工品行情。已入库的待交割空单保留对应交割记录。其他正常商品不重置。若无法取得有效鱼种的基价，日志会提示延期并在后续读档重试。[F]
4. 有效持仓保留开仓价和原保证金。重设当前价与上次结算价，通过 `ExchangePosition.PriceRebaseOffset` 扣除本次修正对浮盈亏和图表参考线的影响。下一次真实涨跌按原规则结算，原保证金仍有触发追加或强平的风险。[F]
5. 失效合约按最后结算价平仓，释放剩余保证金，不额外增减账户现金。已经有交割库存的待交割空单继续原流程，未足额交货仍适用原违约规则。钱包、已完成交易和历史税单不追溯调整。[F]

## 13. 构建、安装、测试

构建：

```bash
dotnet build
```

项目使用 `Pathoschild.Stardew.ModBuildConfig`。正常构建会尝试把 Mod 部署到本机 Stardew Valley `Mods` 目录，并生成 release zip。[F]

测试原则：

- `dotnet build` 通过，只说明 C# 编译和构建流程通过。
- UI、税单、市场价格、Exchange、日报/季报/年报必须进游戏确认。
- 修改税务、市场价格、账本、Exchange 或存档结构时，不能只看终端。

游戏内测试清单：

1. 启动 SMAPI。
2. 进入一个测试存档。
3. 按 `O` 打开 Financial Manual。
4. 查看 Daily、Seasonal、Annual 页面。
5. 查看 Tax 页面，确认所得税、房产税、经营资产税显示。
6. 查看 Market 页面，测试搜索、排序、收藏和历史图。
7. 在各个可滚动页面分别测试鼠标滚轮与按住拖动，确认顶部/底部边界正常；拖动 Market Price 列表后松手不应打开商品。
8. 打开 Exchange UI，检查账户、创建合约和持仓页面。
9. 过夜，查看 SMAPI 日志、账本变化、税务每日评估和市场价格更新。
10. 在税务结算日检查 Tax Notice 和实际扣款/债务。

`1.4.2` 品质售价、大额多头交割和 7 日合约资格已完成针对性游戏内验证；其他完整回归仍按上述清单执行。[F]

### 13.1 1.4.2 已完成的人工测试

品质售价测试已覆盖：[F]

- 同一种商品的普通、银星、金星、铱星价格差异；
- 已有上一日市场历史，以及无历史/首次出现时不会重复乘品质；
- 背包和箱子 Tooltip、商店出售、Shipping Bin 结算；
- 实际到账、财务账本与税务金额一致；
- 普通品质标准 Market Price 不变，Exchange 标准报价不随品质变化。

大额多头交割测试已覆盖：[F]

- 9 手、10 手、11 手和 200 手的跨 Stack 交割；
- 空背包、容量刚好足够、少一个必要空槽和明显容量不足；
- 失败时没有部分物品、没有扣款、合约保持 `PendingDelivery`；
- 整理背包后可再次交割并取得完整数量；
- 保存退出并读档后，失败的 `PendingDelivery` 合约仍存在。

7 日合约资格测试已覆盖快速成熟地面作物、超过 7 天的地面作物，以及 Apple 等成熟果树产物；结果符合 `Data/Crops` 和 `Data/FruitTrees` 规则，14 日与 28 日资格未发生变化。[F]

上述三组 `1.4.2` 游戏内人工测试均已通过。[F]

### 13.2 1.4.4 验证范围

在 Windows、Stardew Valley 1.6.15 和 SMAPI 4.5.2 程序集环境下，以内存数据模拟读档、日结、保存和再次读档。489 项断言通过，覆盖 70 种原版腌鱼籽、品质和利润率、商店与出货箱计价、历史隔离、存量持仓、失效合约和交割库存。测试没有读写玩家存档。[F]

游戏内验收待玩家反馈。核对不同鱼种的悬停价、单件和整组实际到账，以及首次升级、过夜、再读档后的合约和保证金。反馈应包含游戏与 SMAPI 版本、鱼种、品质、利润率、出售渠道、显示单价、数量和到账金额。[U]

## 14. 版本历史 / Change Log

| 版本/节点 | 内容摘要 | 来源 |
| --- | --- | --- |
| `1.0.0` | 旧资料描述为税务、医保和财务报表基础版本。 | Gmail 旧项目总文档 [P] |
| `1.1.0` | 旧资料描述为中文本地化和通知/报表文本打磨。 | Gmail 旧项目总文档 [P] |
| `1.2.0` | 旧资料描述为扩展税务、医保、自定义税单、税务历史和 Financial Manual。 | Gmail 旧资料 [P] |
| `1.2.1` | 旧资料重点描述经营资产税倍率修正、税务总详情。 | Gmail `Reality Check 1.2.1 税务总详情` [P] |
| `1.2.2` | 可配置 Financial Manual 热键。 | git tag `v1.2.2` [F] |
| `1.2.3` | 全局收入 fallback / 未分类收入。 | git tag `v1.2.3` [F] |
| `1.3.0` | 市场价格系统发布。 | git commit `ce35d2f` [F] |
| `1.3.1` | Market Price 搜索和收藏改进。 | git commit `8259cde` [F] |
| `1.3.3` | 市场价格平衡调整。 | git commit `6c9449b` [F] |
| `1.3.4` | Tooltip 显示市场价格。 | git commit `6b87237` [F] |
| `1.4.0` | Exchange 系统发布，包含账户、合约创建、保证金和基础交易流程。 | git commits `1c82533`、`6be3264`、`f52ab47`、`bbfbe58` [F] |
| `1.4.1` | UI layout update。 | git commit `88dac9c` [F] |
| `1.4.2` | 修复品质售价、大额多头原子交割，以及快速生长作物和果树产物的 7 日合约资格。 | `manifest.json`、git commits `90e6e61`、`bc8cf2d`、当前源码与人工验收 [F] |
| `1.4.3` | Financial Manual 增加按住鼠标左键或触摸上下拖动正文滚动；Exchange 账户页增加共用原输入金额的快捷按钮。 | `manifest.json`、`UI/FinanceMenu.cs`、`UI/ExchangeMenu.cs` [F] |
| `1.4.4` | 修复腌鱼籽计价与历史，校验交易资格，旧存档自动迁移。 | `CHANGELOG.md`、第 9.2、12.1、13.2 节 [F] |

### 14.1 Reality Check 1.4.2 正式记录

`1.4.2` 没有增加新的 Exchange 大功能，也没有改变存档数据结构。版本集中处理三个已经确认并完成人工验收的问题：[F]

1. 品质售价：修复商品已有市场历史后不同品质售价相同的问题。普通品质标准 Market Price 保持不变，银星、金星、铱星只在具体物品最终售价层应用一次品质倍率；品质不进入市场历史、走势图和 Exchange 标准报价。Tooltip、商店、Shipping Bin、实际到账、财务账本与税务金额保持一致。
2. 大额多头交割：修复交割数量超过单堆上限时只收到一堆、其余数量丢失的问题。交割按实际 `maximumStackSize()` 拆分并保持一次性原子操作；背包不能完整容纳时不发物品、不扣款、不记录成功，合约保持 `PendingDelivery`。不使用 `DeliveryStorage`，不支持分批领取。
3. 7 日合约资格：恢复快速成熟地面作物和成熟果树产物的 7 日合约。地面作物按首次成熟周期判断，基础周期不超过 7 天才支持；果树水果允许 7 日合约；14 日和 28 日规则不变。

三个修复均已完成游戏内人工测试并通过。对应提交为 `90e6e61 fix: preserve quality prices and prevent bulk delivery loss` 与 `bc8cf2d fix: restore seven-day contract eligibility`。[F]

### 14.2 Reality Check 1.4.3 正式记录

`1.4.3` 是一次范围受限的 Financial Manual 基础触屏适配：[F]

1. Daily、Seasonal、Annual、Tax、Market Price 列表和商品历史详情继续使用原有统一滚动偏移，并新增按住鼠标左键或触摸后上下拖动。
2. 鼠标滚轮行为保留，滚轮与拖动共用同一边界计算；向上拖增加滚动偏移，向下拖减少滚动偏移。
3. 纵向移动达到约 8 像素后才视为拖动。Market Price 商品行点击在未拖动时于松手处理；发生拖动后会吞掉该次松手，避免误选商品。
4. 关闭、标签、搜索、排序、收藏、返回和 Exchange 等固定操作继续走原有点击路径，不启动正文拖动。
5. 本次不调整 UI 布局，不增加惯性、回弹、平台判断或配置项，也不修改财务、税务、市场价格、Exchange、Harmony patch 和存档逻辑。
6. Exchange 账户页继续保留原有自定义金额输入与 PC 实体键盘操作，并在同一个金额输入值上增加 `+100`、`+1K`、`+10K`、`+100K`、`清零` 五个快捷按钮，为 Android 系统键盘未弹出时提供基础金额输入方式。
7. 快捷按钮只修改原有 `transferAmountText`：空值按 0 累加，连续点击可重复累加，清零恢复为空；累加使用 `int` 金额范围并防止溢出，非法文本仍显示原有无效金额提示。
8. 五个快捷按钮使用两行紧凑布局，放在原存入和取出按钮右侧的既有空白中：第一行 3 个、第二行 2 个；绘制与点击共用同一组矩形，原输入框、存入、取出和状态提示位置均不变。
9. 快捷按钮不会直接执行存入或取出。最终转账仍由 `RunTransferFromInput` 调用 `ExchangeService.TryDeposit` 或 `TryWithdraw`，继续分别校验玩家钱包余额和交易所可用现金。
10. Exchange 创建页外层、商品列表和持仓列表接入与 Financial Manual 一致的按住拖动生命周期。外层按像素滚动，两个列表按现有行高换算行索引；滚轮与拖动共用原变量和 Clamp 边界。
11. 商品行和持仓行改为轻点松手后选择；达到 8 像素拖动阈值后吞掉该次行点击。快速拖动在松手时还会用起点和终点距离复核，固定按钮和确认弹窗不进入拖动候选。
12. Market Price 搜索使用原版 `TextBox` 作为唯一键盘订阅者，保留 PC 中英文键盘输入、退格、清空和失焦。Android 使用 SMAPI 的 `Constants.TargetPlatform` 进入原版 `TitleTextInputMenu`，提交或取消后返回原来的 Financial Manual。

Android 端的触摸事件映射、拖动手感、快捷金额按钮点击和不同设备布局无法仅靠桌面构建确认，仍需玩家在 Android 实机中验证。[U]

本次后续补充的 Exchange 拖动防误触、Market Price 系统键盘与中文输入法也无法仅靠桌面构建确认，仍需玩家在 Android 实机中验证。[U]

### 14.3 Reality Check 1.4.4 正式记录

2026-12-12。已完成腌鱼籽独立定价、旧档行情重建和失效合约处理。玩家可见的中文及英文说明见 `CHANGELOG.md`。首次更新建议备份存档，发布包不带个人配置。未执行 Nexus 发布或实机验收。[F]

## 15. 旧资料来源索引

| 来源 | 摘要 | 状态 |
| --- | --- | --- |
| 本地源码 | `manifest.json`、`.csproj`、`ModEntry.cs`、`Data/`、`Services/`、`UI/`、`Events/`、`Patches/`。 | [F] |
| 本地 git | tags `v1.2.2`、`v1.2.3`，以及 1.3.x、1.4.x 相关 commit。 | [F] |
| Gmail：`Reality Check 1.2.1 税务总详情`，2026-06-24 | 所得税、房产税、经营资产税原则和经营资产税代表物品推导。 | [P] |
| Gmail：`Reality Check 1.0-1.3.0 整体总文档`，2026-06-29 | 1.0 到 1.3.0 的历史项目总览。 | [P] |
| Gmail：`Reality Check 1.3.4版本项目总文档`，2026-06-30 | 1.3.4 tooltip 市场价格显示和项目总览。 | [P] |
| Gmail：`RealityCheck 市场趋势规则 6月29号22点37分`，2026-06-29 | 市场价格趋势和平衡规则。 | [P] |
| Gmail：`Reality Check交易所规划V1`，2026-06-29 | Exchange 账户、合约、保证金、交割和违约设计。 | [P] |
| Gmail：`Reality Check交易所清算原则`，2026-06-28 | Exchange 清算、强平、交割和债务原则。 | [P] |
| Nexus | 当前环境没有确认到可用公开页面、文件、posts、bugs 或版本历史。 | [U] |

不要把私人邮件全文复制进仓库。只能记录项目事实、日期、标题和摘要。

## 16. 当前未确认事项

- 1.4.4 的 Nexus 发布与真实存档验证尚待确认。2026-12-10 的玩家反馈报告记录的是更新前的情况。[U]
- `1.4.2` 三项修复已完成人工验收，但完整 UI 全量回归仍需在后续发布检查中持续执行。[U]
- `1.4.3` Financial Manual 拖动滚动尚未完成 Android 玩家实机验证；需要确认触摸拖动、边界和松手防误触在实际设备上的表现。[U]
- `1.4.3` Exchange 快捷金额按钮尚未完成 Android 玩家实机验证；需要确认五个按钮的触摸命中、连续累加、清零、布局和原金额输入共存表现。[U]
- `1.4.3` Exchange 创建页外层、商品列表和持仓列表拖动尚未完成 Android 玩家实机验证；需要确认滚动方向、边界、行距换算和松手防误触。[U]
- `1.4.3` Market Price 原版文字输入流程尚未完成 Android 玩家实机验证；需要确认系统键盘、中文输入法、完成、取消、返回键和 Subscriber 清理。[U]
- 房产税、经营资产税、所得税公式已经从源码确认，但没有在本次任务中用实际存档跨周结算重新验算。[U]
- Exchange 完整交易生命周期在本次任务中未进游戏验证。[U]
- 旧资料里的部分 1.0、1.1、1.2.0、1.2.1 叙述来自邮件摘要，不等同于当前源码事实。[P]

## 17. 以后给 Codex/AI 的最简规则

1. 先读 `PROJECT_DOCUMENTATION.md`，再读源码。
2. 默认在 `main` 单线工作；不要擅自创建分支、PR 或 release。
3. 可以 commit 到 `main`，但不要 push；Stan 手动执行 `git push`。
4. 不要新增文档文件。优先更新 `PROJECT_DOCUMENTATION.md`、`README.md` 和 `CHANGELOG.md`。
5. 如果认为必须新增文档，先说明原因，等 Stan 确认。
6. 不要修改业务代码，除非任务明确要求。
7. 不要凭旧邮件、旧文档或记忆改源码。旧资料只能作为线索。
8. 不要擅自改税务、市场价格、账本、Exchange 或存档结构。
9. 存档数据结构变化必须先征求 Stan 明确确认，并写迁移方案。
10. UI 功能不能只用 `dotnet build` 验收，必须说明游戏内验证步骤。
11. 每次修改后更新 `CHANGELOG.md`。
12. 不要发布 Nexus，不要创建 GitHub release。

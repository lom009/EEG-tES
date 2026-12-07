# 设计一致性排查 · B 组 · 运行与测试页面

排查日期 2026-12-03。以[设计一致性排查基准清单](设计一致性排查-基准清单.md)为规格依据，重点对照 §1、§2.1、§2.5、§3，按实际主题和状态选择器核实输入及历史控件。行号对应本次工作区。相同修改点在多处出现时合为一条。严重程度按视觉影响判定，高为关键状态给出相反提示，中为可见的同级样式或状态语义差异，低为资源和样式复用、轻微几何偏差或备用分支。

## 摘要

共 **34 条**。运行页 10 条、耐受度测试页 7 条、耐受度历史页 1 条、设备连接页 6 条、设备连接弹窗 5 条、运行页专用控件与主题 5 条。按严重程度分布为 **高 1 条、中 14 条、低 19 条**。

优先处理 **B-D04**。设备卡片的「未连接」徽标仍使用成功绿。Headless 抽查在设备状态为 `Disconnected` 时读到标签「未连接」、底 `#E7F7EF`、边 `#C7ECD9`、圆点 `#2EAD70`、字 `#258A5B`。

四个页面及所核对的专属 AXAML 中，`FontSize` 数字字面量为 **0**。运行结果详情的刺激配置用了 `FontSize11`，同级的实验概览和采集配置用了 `FontSize11_5`，属于令牌档位不一致。运行监控标题 18 SemiBold、结果区标题 13 Medium 均符合基准 §3 对各自层级的记录。

核对范围包含下列页面及各自 `.axaml.cs`，设备连接页直接打开的[设备连接弹窗](../EGGtCSPlatform/Views/DeviceConnectionDialogView.axaml)，以及运行页专用的 [EegWaveformChannel](../EGGtCSPlatform/Controls/EegWaveformChannel.axaml)、[WaveformAmplitudeAxis](../EGGtCSPlatform/Controls/WaveformAmplitudeAxis.cs)、[WaveformHoverScope](../EGGtCSPlatform/Controls/WaveformHoverScope.axaml)、[ExperimentPhaseTimeline](../EGGtCSPlatform/Controls/ExperimentPhaseTimeline.cs)、[TimelineRangeNavigator](../EGGtCSPlatform/Controls/TimelineRangeNavigator.axaml)、[StimulationPeriodOverlay](../EGGtCSPlatform/Controls/StimulationPeriodOverlay.cs)、[RunStatusIndicator](../EGGtCSPlatform/Controls/RunStatusIndicator.axaml)、[RunStatusRingSurface](../EGGtCSPlatform/Controls/RunStatusRingSurface.cs)、[ExperimentStageControl](../EGGtCSPlatform/Controls/ExperimentStageControl.axaml)、[RunLoadingSpinner](../EGGtCSPlatform/Controls/RunLoadingSpinner.cs)和 `ExperimentRunWaveformComboBoxTheme`。相关 C# 实现、共享主题和绑定源用于追溯实际效果。首页入口的被试信息弹窗由 `ToleranceEntryService` 在测试页导航前打开。

## ExperimentRunPageView.axaml

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-R01 | [ExperimentRunPageView.axaml 356、756](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L356) | 左右主卡片的白底和阴影已共用主题资源，圆角仍各写 `8`。 | §1 `CornerMd`＝8。两个完整卡面可直接引用同一个圆角资源。 | 低 |
| B-R02 | [ExperimentRunPageView.axaml 366–370、396–400、425–429、445–449、464–468](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L366) | 波形工具栏的五个同级筛选标签分别声明垂直居中、字号和前景。下拉框已统一应用波形专用主题，标签缺少对应的页内样式。 | §1 `FontSize14`＝14、`ProductTextMuted`＝`#6B7D99`。将三项公共属性收进工具栏作用域的标签样式。 | 低 |
| B-R03 | [ExperimentRunPageView.axaml 539](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L539) | 单列波形实例显式写 `Height="96"`，与控件主题默认值重复。 | §2.5 `EegWaveformChannel` 默认高 96，可直接继承。双列、四列和全部导联另有相应布局高度。 | 低 |
| B-R04 | [ExperimentRunPageView.axaml 672–707](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L672) | 历史波形加载和失败提示分别手写同一套容器样式，正文也同用次要字色。失败分支实际显示「原始数据文件不存在」或「历史波形加载失败」，字色和加载提示相同。 | §1 `ProductRunInfoSurface`＝`#F2FFFFFF`、`ProductRunInfoBorder`＝`#D8E5F5`、`CornerMd`＝8、`FontSize12`＝12 可纳入同一页内样式。加载用 `ProductTextSecondary` `#64748B`，错误提示可用 `ProductFeedbackErrorText` `#B72B33`。 | 中 |
| B-R05 | [ExperimentRunPageView.axaml 1002–1005](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L1002) | 「循环次数」已用 `StimulusNumericInput`，实例设置高 32、圆角 5。外框通过控件模板绑定调用方几何，旁边同属时序参数的时长和单位字段已显式用圆角 6。 | §1 `ProductStimulusNumericHeight`＝32、`ProductControlRadius`＝6。§2.4 允许调用方设置数字框外框，§2.5 阶段单位采用圆角 6。[时长与单位主题](../EGGtCSPlatform/Controls/ExperimentStageControl.axaml#L58) | 中 |
| B-R06 | [ExperimentRunPageView.axaml 1071–1085、1268–1274](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L1071) | 完成态和结果态各自将「再次运行」次按钮覆写为高 32、内层文字 12。规格一致，覆写分散在两个实例。 | §3.2 `RunPageSecondaryButtonTheme` 默认 44 高，记录了两处 32 高、12 号字的变体。两处可共用同一紧凑派生主题或局部样式，用 §1 `ProductRoleButtonHeight`＝32、`FontSize12`＝12。 | 低 |
| B-R07 | [ExperimentRunPageView.axaml 1096–1102、1131–1137、1172–1178](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L1096) | 实验概览、采集配置和刺激配置的标题分别声明字体、字号、字重、前景，三个标题规格相同。 | §3 开头记录结果区标题为 13 Medium、`ProductTextSectionHeading`，§1 对应 `AlibabaPuHuiTi`、`FontSize13`＝13、`ProductTextSectionHeading`＝`#27364D`。在结果区内共用一条标题样式。 | 低 |
| B-R08 | [ExperimentRunPageView.axaml 1105–1122、1140–1158、1181–1199](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L1105) | 三套 `ExperimentResultDetailItem` 行模板复制标签和值的字色及排版，刺激配置的标签和值使用 11，其余两组都是 11.5。 | §1 `FontSize11_5`＝11.5、`FontSize11`＝11、`ProductTextHint`＝`#7889A1`、`ProductRunDetailText`＝`#2F3B4E`。以两组现行的 `FontSize11_5` 作为统一候选，共用标签和值的样式，按内容保留各行截断、换行和列宽。基准未指定结果行的唯一字号。 | 中 |
| B-R09 | [ExperimentRunPageView.axaml 1094、1129、1165–1169](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L1094) | 三张结果明细卡分别声明同一底色和 `CornerRadius="4"`。实验概览纵向内边距为 10，另外两张为 9。 | §1 `ProductStimulusTile`＝`#FAFBFC`、`CornerSm`＝4。共同卡面属性适合抽成结果区样式。基准没有明细卡内边距令牌，内边距差异只记录现状。 | 低 |
| B-R10 | [ExperimentRunPageView.axaml 544、586、628、1323](../EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml#L544) | 四个波形视图的 `ChannelBackground` 都绑定到同一组交替底色，绑定源把白底和浅灰底存为十六进制字符串。 | §1 `ProductSurface`＝`#FFFFFF`、`ProductTrainingChip`＝`#F5F7FA` 与现行色值一致。交替背景可使用主题画刷。[绑定源](../EGGtCSPlatform/ViewModels/Pages/ExperimentRunPageViewModel.cs#L28) | 低 |

## ToleranceTestPageView.axaml

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-T01 | [ToleranceTestPageView.axaml 3–7、17、23、29、35、51](../EGGtCSPlatform/Views/Pages/ToleranceTestPageView.axaml#L3) | 三个区块已共享 `Border.card`，规则仍写死描边 `#E1EAF8`、圆角 6、内边距 16。外层白卡和调整面板也写死与现有令牌相同的几何，三个信息块重复圆角 4。 | §1 区块浅描边可采用 `ProductStimulusBorder` `#ECF2F8`，`ProductControlRadius`＝6、`SpacingMd`＝16。外卡底色用 `ProductSurface` `#FFFFFF`，匹配的内边距和圆角分别引用 `ProductPanelPadding`＝`16,20`、`CornerMd`＝8，信息块用 `CornerSm`＝4。 | 低 |
| B-T02 | [ToleranceTestPageView.axaml 13–15](../EGGtCSPlatform/Views/Pages/ToleranceTestPageView.axaml#L13) | `TextBlock.muted` 写死 `#7B8EAB`，同时给字段标签、单位和说明使用。 | §1 `ProductTextMuted`＝`#6B7D99`，用于同类次要文字。 | 中 |
| B-T03 | [ToleranceTestPageView.axaml 49、59、64](../EGGtCSPlatform/Views/Pages/ToleranceTestPageView.axaml#L49) | 重置、减电流和加电流三个普通操作按钮分别写圆角 6；重置高度 32 也直接写在实例上。 | §1 `ProductControlRadius`＝6、`ProductRoleButtonHeight`＝32。复用现有尺寸资源并共享加减键外观，维持加减键的大点击区。§2.1 普通按钮默认圆角 4。 | 低 |
| B-T04 | [ToleranceTestPageView.axaml 55–56](../EGGtCSPlatform/Views/Pages/ToleranceTestPageView.axaml#L55) | 递增电流提示胶囊使用硬编码底色 `#FFF0EB`，同一提示的图标和文字已引用主题警示色。 | §1 `ProductToleranceWarning`＝`#FF6949` 是此提示现有的语义令牌。基准未列耐受警示浅底规格，浅底可由该语义色派生或补用途明确的资源，具体浅底色需要设计确认。 | 中 |
| B-T05 | [ToleranceTestPageView.axaml 67](../EGGtCSPlatform/Views/Pages/ToleranceTestPageView.axaml#L67) | 保存结果按钮用固定 `#36A16D` 和 `White`，并手写高 32、圆角 6。实例颜色绕过按钮主题中的状态配色。 | §2.1 通用成功操作可用 `Button.success`，用 `ProductControlSuccess` `#67C23A`、`ProductControlSuccessHover` `#85CE61` 和 `ProductSurface` `#FFFFFF`。若采用运行域的深绿主操作规格，§2.5 已有 `ProductExcellent` `#38A169` 及相关状态。紧凑几何可引用 §1 的 `ProductRoleButtonHeight`＝32 和 `ProductControlRadius`＝6。 | 中 |
| B-T06 | [ToleranceTestPageView.axaml 70–71](../EGGtCSPlatform/Views/Pages/ToleranceTestPageView.axaml#L70) | 测试、停止或保存的失败消息和保存成功消息共用一个默认文字呈现，未按结果区分前景。 | §1 正常说明可用 `ProductText` `#232B38`，错误和成功分别使用 `ProductFeedbackErrorText` `#B72B33`、`ProductFeedbackSuccessText` `#237246`。可依据已有结果状态设样式。[消息来源](../EGGtCSPlatform/ViewModels/Pages/ToleranceTestPageViewModel.cs#L120) | 中 |
| B-T07 | [ToleranceTestPageView.axaml 99](../EGGtCSPlatform/Views/Pages/ToleranceTestPageView.axaml#L99) | 本轮测试记录的表格行分隔线硬编码 `#E5EDF8`。 | §1 `ProductResultTableDivider`＝`#E8EDF5` 为同类结果表分隔色。 | 低 |

## ToleranceHistoryView.axaml

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-H01 | [ToleranceHistoryView.axaml 35](../EGGtCSPlatform/Views/Pages/ToleranceHistoryView.axaml#L35) | 日期范围的组合外框将圆角 4 写成字面量。搜索框和类型下拉由历史专用样式得到圆角 6，日期框与其下的两个日期控件都是圆角 4。 | §1 `CornerSm`＝4，§2.3 `HistoryDatePickerTheme` 圆角 4。外框引用 `CornerSm` 即可与内层专用控件规格一致。 | 低 |

本页已合并 `HistoryControlThemes.axaml` 并引入 `HistoryStyles.axaml`。搜索框、类型下拉、日期选择、查询及重置、历史分组和分页都命中对应共享主题或样式。Headless 抽查读到搜索框、类型下拉圆角均为 6，日期选择圆角为 4，来自历史专用样式及主题。

## DeviceConnectionPageView.axaml

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-D01 | [DeviceConnectionPageView.axaml 22–24](../EGGtCSPlatform/Views/Pages/DeviceConnectionPageView.axaml#L22) | 设置主卡写死白底、12 圆角和带十六进制色的专用阴影。 | §1 `ProductSurface`＝`#FFFFFF`、`ProductCardRadius`＝12、`ProductCardShadow`＝`0 4 12 0 #336885B3`。复用白色主卡的对应资源。 | 低 |
| B-D02 | [DeviceConnectionPageView.axaml 42–51、256–265](../EGGtCSPlatform/Views/Pages/DeviceConnectionPageView.axaml#L42) | 两处「进入配置」重复用实例属性设置品牌底、白字和圆角，实例颜色会压过默认 `Button` 主题在控件上设置的悬停和按下底色。 | §2.1 `Button.active` 提供 `ProductPrimary` `#3941B6`、`ProductPrimaryHover` `#4C54C7`、`ProductPrimaryPressed` `#3037A5`、`ProductDisabled` `#AEB9CC` 和 `ProductSurface` `#FFFFFF`。专用 R6 几何可引用 §1 `ProductControlRadius`。 | 中 |
| B-D03 | [DeviceConnectionPageView.axaml 66–79](../EGGtCSPlatform/Views/Pages/DeviceConnectionPageView.axaml#L66) | 设备项卡片的底 `#F8F7FF`、边 `#DDD9FA`、左侧强调条 `#5A4BD8`、名称 `#2B3150` 和阴影 `#14283B18` 均写死。 | §1 的品牌浅底、浅描边、强调色和正文资源分别是 `ProductPrimarySurface` `#EEF0FF`、`ProductPrimaryBorderSubtle` `#C9CDF2`、`ProductPrimary` `#3941B6`、`ProductText` `#232B38`。普通卡片阴影候选为 `ProductCardShadow`，基准无设备项专用阴影值。 | 中 |
| B-D04 | [DeviceConnectionPageView.axaml 132–151](../EGGtCSPlatform/Views/Pages/DeviceConnectionPageView.axaml#L132) | 连接状态只有文案按状态变化。底、边、圆点和字一律用固定的成功绿，导致「未连接」仍显示成功徽标，和专用弹窗对断连的红色表达冲突。 | §1 已连接用 `ProductFeedbackSuccessBadgeSurface` `#1A38A169` 和 `ProductExcellent` `#38A169`，与连接弹窗一致。未连接用 `ProductFeedbackErrorSurface` `#FDE8E8` 和 `ProductFeedbackError` `#E91919` 表达错误状态。基准无连接徽标专用描边资源。[状态来源](../EGGtCSPlatform/ViewModels/Pages/DeviceConnectionPageViewModel.cs#L288) · [弹窗徽标](../EGGtCSPlatform/Views/DeviceConnectionDialogView.axaml#L123) | 高 |
| B-D05 | [DeviceConnectionPageView.axaml 179–183](../EGGtCSPlatform/Views/Pages/DeviceConnectionPageView.axaml#L179) | 字号预览正文直接使用 `#44546A`，脱离产品正文配色。 | §1 `ProductText`＝`#232B38` 可作预览正文。字号已使用 `FontSize14`＝14。 | 低 |
| B-D06 | [DeviceConnectionPageView.axaml 285–296](../EGGtCSPlatform/Views/Pages/DeviceConnectionPageView.axaml#L285) | 「恢复出厂设置」以局部 `#FFF2F2` 底、`#E05252` 边和连接错误文本色构造危险按钮，独立于共享按钮的交互状态，且局部值会覆盖按钮主题的对应属性。 | §2.1 `Button.outline.danger` 已定义危险描边按钮，常态 `ProductSurface` `#FFFFFF` 底、`ProductControlDanger` `#F56C6C` 字和边，悬停使用 `ProductControlErrorSurface` `#FEF0F0` 等主题配色。R6 可引用 §1 `ProductControlRadius`。 | 中 |

## DeviceConnectionDialogView.axaml

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-G01 | [DeviceConnectionDialogView.axaml 40–69、282–295](../EGGtCSPlatform/Views/DeviceConnectionDialogView.axaml#L40) | 「取消」和「连接」两套命名主题重复设置 75×32 和圆角 6，按钮白底或白字写成 `White`。主按钮局部重写了主色的三个交互状态。Headless 已确认现有按钮有实际模板，圆角 6 生效。 | §2.1 `Button.active` 提供主色、白字和状态配色。紧凑变体可继续共用对齐、宽度，并通过 §1 `ProductRoleButtonHeight`＝32、`ProductControlRadius`＝6 和 `ProductSurface` `#FFFFFF` 表达共用外观。 | 低 |
| B-G02 | [DeviceConnectionDialogView.axaml 74–83、99–108](../EGGtCSPlatform/Views/DeviceConnectionDialogView.axaml#L74) | `TextBox.connection-input` 与 `ComboBox.connection-combo` 各写一份白底、32 高、R6、1 描边、14 字号和前景。两者实际使用类型模板，局部样式覆盖类型默认几何。 | §2.2 默认 `TextBox` 圆角 3，`ComboBox` 圆角 4。该弹窗已有一致的 R6 外观，可将重复的公共 Setter 并入同一局部样式，引用 §1 `ProductControlRadius`、`ProductSurface`、`ProductStimulusInputBorder` `#E2E8F2`、`FontSize14`。 | 低 |
| B-G03 | [DeviceConnectionDialogView.axaml 93–98](../EGGtCSPlatform/Views/DeviceConnectionDialogView.axaml#L93) | 禁用文本框声明硬编码底 `#F2F4F8`、边 `#E4E8F0` 及设备选项前景。Headless 核实两项十六进制实际被模板边框的主题值覆盖，`ProductDeviceOptionText` 前景仍生效，与禁用下拉的灰字不同。 | §2.2 默认文本框和下拉已提供 `ProductTrainingChip` `#F5F7FA` 底、`ProductControlDivider` `#E4E7ED` 边。禁用前景采用 §1 `ProductControlDisabledText` `#C0C4CC`，与[文本框模板](../EGGtCSPlatform/Controls/TextBox.axaml#L377)和[下拉模板](../EGGtCSPlatform/Controls/ComboBox.axaml#L209)一致。 | 中 |
| B-G04 | [DeviceConnectionDialogView.axaml 123–156](../EGGtCSPlatform/Views/DeviceConnectionDialogView.axaml#L123) | 「未连接」徽标底为 `#1AE91919`，与同一位置已资源化的「已连接」徽标处理不一致。 | §1 错误浅底 `ProductFeedbackErrorSurface`＝`#FDE8E8`，错误字使用现有 `ProductFeedbackError` `#E91919`。成功徽标已用 `ProductFeedbackSuccessBadgeSurface`。 | 中 |
| B-G05 | [DeviceConnectionDialogView.axaml 266–272](../EGGtCSPlatform/Views/DeviceConnectionDialogView.axaml#L266) | 状态行的 `StatusColor` 绑定把十六进制字符串直接用作前景。错误 `#E91919` 和普通提示 `#6B7D99` 与令牌同值，已连接的 `#258A5B` 又与弹窗顶部的成功绿不同。 | §1 前景按状态引用 `ProductFeedbackError` `#E91919`、`ProductTextMuted` `#6B7D99`、`ProductPrimary` `#3941B6`，连接成功用徽标同款 `ProductExcellent` `#38A169`。[绑定源初始化](../EGGtCSPlatform/ViewModels/DeviceConnectionDialogViewModel.cs#L52) · [已连接分支](../EGGtCSPlatform/ViewModels/DeviceConnectionDialogViewModel.cs#L280) · [状态选择](../EGGtCSPlatform/ViewModels/DeviceConnectionDialogViewModel.cs#L410) | 中 |

## 运行页专用控件与主题

### ExperimentRunInlineComboBoxTheme.axaml

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-C01 | [ExperimentRunInlineComboBoxTheme.axaml 49–51](../EGGtCSPlatform/Controls/ExperimentRunInlineComboBoxTheme.axaml#L49) | 波形下拉浮层直接写圆角 8，背景、边框和阴影已采用资源。 | §2.5 波形变体的浮层标准就是 8，对应 §1 `CornerMd`。触发器的圆角 3 来自内联主题，高度 24 来自波形变体。 | 低 |

### EegWaveformChannel.axaml

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-C02 | [EegWaveformChannel.axaml 31–42](../EGGtCSPlatform/Controls/EegWaveformChannel.axaml#L31) | 「信号良好」文字的前景为 `#91A0B4`。整行当前由 `IsVisible="False"` 隐藏，属于重新启用时才会出现的色差。 | §1 若作为明确的良好状态文字，采用 `ProductFeedbackSuccessText` `#237246`。字号继续用 `FontSize10`＝10。 | 低 |

### TimelineRangeNavigator.cs

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-C03 | [TimelineRangeNavigator.cs 25、175–186、198–207](../EGGtCSPlatform/Controls/TimelineRangeNavigator.cs#L175) | 轨道与选区在 C# 有另一套硬编码回退色，手柄阴影路径直接绘制白色和 `#61041F48`。页面的轨道与选区取主题 Setter，手柄仍按固定配色绘制。 | 主题已使用 §1 `ProductStimulusBorder` `#ECF2F8` 和 `ProductPrimarySelection` `#CCD0F7`，回退可沿用同键，手柄白底对应 `ProductSurface` `#FFFFFF`。基准未列手柄专用阴影，保留其几何并以命名资源承载色值。[导航器主题](../EGGtCSPlatform/Controls/TimelineRangeNavigator.axaml#L14) | 低 |

### StimulationPeriodOverlay.cs

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-C04 | [StimulationPeriodOverlay.cs 51–56](../EGGtCSPlatform/Controls/StimulationPeriodOverlay.cs#L51) | 运行页单列波形的刺激区间蒙层直接解析 `#0DE46EFF`。多列路径通过共用波形绘制控件又写了一份同值。 | §1 无刺激区间蒙层键和标准值。当前两条绘制链的 `#0DE46EFF` 可登记为同一业务画刷并按主题读取，保持现有区间色和透明度。`ProductAnodeSurface` `#FDF6FF` 是电极极性资源。[同值引用](../EGGtCSPlatform/Controls/WaveformPlotSurface.cs#L466) | 中 |

### RunLoadingSpinner.cs

| 编号 | 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- | --- |
| B-C05 | [RunLoadingSpinner.cs 28–31、62–63](../EGGtCSPlatform/Controls/RunLoadingSpinner.cs#L28) | 运行阶段徽标的加载点依赖 `Brushes.White` 默认和回退，旁边的「进行中」文字已引用产品白色资源。 | §1 `ProductSurface`＝`#FFFFFF`。阶段主题可将同一资源赋给 `SpinnerBrush`，与 §2.5 运行标记一致。[徽标模板](../EGGtCSPlatform/Controls/ExperimentStageControl.axaml#L121) | 低 |

## 核对结论与边界

- 运行监控的标题、标签、摘要、阻抗折叠按钮及主操作已复用基准记录的类和主题。状态环 120×120 为页面实例显式规格，视觉验收也断言了这一尺寸。阻抗采集值的单独字体 URI 有 `kΩ` 内置字形验收用例。[视觉验收源码](../EGGtCSPlatform.VisualTests/VisualTestApp.cs#L383)
- 波形工具栏的六个下拉统一使用 `ExperimentRunWaveformComboBoxTheme`，历史播放按钮和两个光标开关已用自己的局部主题。多个波形布局的通道高度可按控件基准由调用方覆盖。
- 资源复用与有意几何覆盖均以最终模板为准。未将历史日期框的 4、波形下拉触发器的 3 或结果标题的 13 判为规格错误。图形资产内部配色及跨页面共用主题本身未列入问题数。
- 本次执行源码扫描和隔离 Headless 抽查。抽查复用了现有 Avalonia 12.1.1 构建产物，覆盖设备列表断连徽标、设备弹窗按钮和禁用字段，以及耐受历史三种筛选控件圆角。未启用真实设备或执行完整的视觉回归。

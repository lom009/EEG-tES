# 设计一致性排查 C 组 · 言语训练结果页面

2026-12-03，按当前工作区源码复查。标准值取自[基准清单](设计一致性排查-基准清单.md) §1、§2.1–2.4、§2.6 和 §4。源码对照仅用于定位同角色元素和确认资源作用域。每行计一项，同一问题的重复位置列在一起。中表示同角色控件的外观或交互状态明显分叉，或状态色传达错误语义。低表示可确认的资源重复、局部几何差异或固定字号。高适用于影响关键操作或结果判读的问题。

## 汇总

共 **36 项**，高 **0**、中 **13**、低 **23**。优先处理演示结果页另写的逐句详情开关主题（C12），以及实验结果页用同一个红色显示导出成功和失败的问题（C05）。

| 核查文件 | 高 | 中 | 低 |
| --- | ---: | ---: | ---: |
| `SpeechExperimentResultsPageView.axaml` | 0 | 4 | 3 |
| `SpeechTrainingStyles.axaml` | 0 | 1 | 3 |
| `TrainingResultThemes.axaml` | 0 | 0 | 0 |
| `SpeechTrainingResultsPageView.axaml` | 0 | 4 | 1 |
| `PictureNamingPageView.axaml` | 0 | 2 | 9 |
| `SpeechRirSettingsView.axaml` | 0 | 0 | 1 |
| `SpeechComparisonChart.cs` | 0 | 0 | 5 |
| `SpeechExperimentResultsPageViewModel.cs` 的行状态展示属性 | 0 | 1 | 0 |
| `SpeechRirPreviewControl.cs` | 0 | 1 | 1 |

六个指定 AXAML 文件中，十六进制颜色共 **17 处**。当前颜色测试逐值登记了这些存量用法。AXAML 的 `FontSize` 属性、属性元素与 Setter 中，数字字面量均为 **0 处**。专属绘图和状态绑定的 C# 代码中，另有 **9 处**十六进制颜色和 **2 处**固定字号。清单也记录了已有等义令牌的命名色和写死的状态画刷。[颜色及字号检查源码](../EGGtCSPlatform.Tests/AxamlDesignResourceTests.cs#L47)

## 逐文件清单

### `desktop/EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml`

| 编号与行号 | 发现 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [C01 · L13、30–35、63、69–71](../EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml#L13) | 页级 `TextBlock.muted` 覆盖了整页静音文字的前景色。与另两页同名的「实验时间」「被试ID」等字段，以及与图片命名详情同层的表头，统一变为 `ProductTrainingTextMuted`（`#7C91B1`）。 | §2.6 `SpeechTrainingStyles` 的 `TextBlock.muted` 为 `FontSize13`、`ProductTextMuted`（`#6B7D99`）。§2.6 的 `SpeechResultTab` 已另行管理未选页签字色。 | 中 |
| [C02 · L18–19、54、88、117](../EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml#L18) | 普通和选中页签的页级 Style 再写了一次内边距、常态和选中字色。三个页签均显式指定共享主题。 | §2.6 `TrainingResultThemes.SpeechResultTab` 已集中定义 `12,10`、`ProductTrainingTextMuted` 和选中的 `ProductPrimary`（`#3941B6`）。 | 低 |
| [C03 · L21、64、91、120](../EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml#L21) | 页级 `ComboBox` Style 把三个结果筛选控件的 `MinHeight` 和触发器圆角覆盖为 34、6。图片命名页中同一「单次训练详情」位置的轮次下拉使用 36、5。 | §2.6 `SpeechTrainingStyles` 基础结果下拉为最小高 36、圆角 5、`FontSize13`、`ProductTrainingPanelBorder`（`#DFE6F3`）。§2.2 默认 ComboBox 圆角 4，此处模板主体绑定到实际生效的 6，浮层仍由全局模板取 4。 | 中 |
| [C04 · L25、50](../EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml#L50) | 同组结果主卡的内边距各自覆盖。左侧摘要在三页都写 `16,20`，右侧结果主体分别取本页 `16,8`、演示结果页 `16,20`、图片命名详情沿用 `24`。 | §2.6 `Border.card` 定义内边距 24、白底、圆角 8、`ProductCardShadow`。如果左右结果主卡统一采用已有的 `16,20`，§1 有等值 `ProductPanelPadding`。 | 低 |
| [C05 · L52](../EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml#L52) | 全局结果提示用 `#DB493C`，导出成功、导出失败、读取失败和比较条件提示全部呈红色。图片命名的结果操作消息统一用默认正文色。见[结果视图模型 L272–281、320–334](../EGGtCSPlatform/ViewModels/Pages/SpeechExperimentResultsPageViewModel.cs#L272)及[图片命名 L200](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L200)。 | §1 成功文字 `ProductFeedbackSuccessText`（`#237246`）、错误文字 `ProductFeedbackErrorText`（`#B72B33`）。比较条件的普通说明可沿用 §2.6 次要文字。 | 中 |
| [C06 · L135](../EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml#L135) | 「单次训练详情」页签里，位于指标卡之后、结果表之前的「逐句结果」是默认 14 加 SemiBold。图片命名页同一位置的「逐题结果」使用 `heading`，为 17 SemiBold。 | 两者同为页签内逐条结果表标题，可共用 §2.6 `TextBlock.heading`（`FontSize17`、SemiBold）。左栏 `.soft` 内的摘要小标题属于另一层级。 | 中 |
| [C07 · L146](../EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml#L146) | 已用 `SpeechSentenceDetail` 的开关又写了 `Padding="6"`。显示边框的内边距由主题模板内部直接设置。 | §2.6 `SpeechSentenceDetail` 的模板统一提供内边距 6、圆角 4、1 像素描边和 20×20 图标。 | 低 |

### `desktop/EGGtCSPlatform/Views/Pages/SpeechTrainingStyles.axaml`

| 编号与行号 | 发现 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [C08 · L20、33、49、54、58、62、67、74、126、135、139、143、148、185、234、247](../EGGtCSPlatform/Views/Pages/SpeechTrainingStyles.axaml#L20) | 卡片、按钮、数字输入的白底和操作状态的反白文字分别写成命名色 `White`，各调用页一起继承这组字面值。 | §1 `ProductSurface` 为 `#FFFFFF`。§2.1 的 `Button.active` 已用这个画刷呈现反白文字。 | 低 |
| [C09 · L34](../EGGtCSPlatform/Views/Pages/SpeechTrainingStyles.axaml#L34) | 基础言语按钮描边使用 `#E0E7F4`，基准把它记为该样式的存量值。 | §1、§2.1 的普通按钮描边为 `ProductControlBorder`（`#DCDFE6`）。基准没有精确保留 `#E0E7F4` 的独立键，合并到通用按钮边框会改变色值。 | 低 |
| [C10 · L27、91、153、184、210、233–237](../EGGtCSPlatform/Views/Pages/SpeechTrainingStyles.axaml#L91) | `.soft`、`.speech-action` 和字段触发器都在写 6。数字字段将外层圆角传给 `PART_TextBox` 后，内层实际描边 `PART_BorderElement` 又固定为 6，调用方改外层圆角时两处可能分离。 | §1 `ProductControlRadius` 为 6，§2.6 也规定这些类用 6。§2.2 普通 TextBox 的圆角 3 来自 Fluent。此处外层模板传值和内层选择器共同覆盖了该默认值。 | 低 |
| [C11 · L168–179](../EGGtCSPlatform/Views/Pages/SpeechTrainingStyles.axaml#L168) | `.speech-field` 的箭头路径写死 `#E6000000`。全局 ComboBox 通过 `Label#DropDownGlyph.Foreground` 表达悬停、按下和禁用，该 Path 填色没有跟随标签前景。 | §2.2 复用 ComboBox 的模板部件状态，使用 §1 `ProductPrimaryHover`（`#4C54C7`）、`ProductPrimaryPressed`（`#3037A5`）、`ProductControlDisabledText`（`#C0C4CC`）。基准未列 `#E6000000` 的同值键。见 [ComboBox 的状态规则](../EGGtCSPlatform/Controls/ComboBox.axaml#L179)。 | 中 |

### `desktop/EGGtCSPlatform/Views/Pages/TrainingResultThemes.axaml`

两项命名主题均有生产页面复用。页签（L2–13）和详情开关（L15–24）的样式及状态符合 §2.6。详情开关模板里的圆角 4 是该专用控件的标准值。调用方的重复与绕用见 C02、C07、C12。该文件计 **0 项**。

### `desktop/EGGtCSPlatform/Views/Pages/SpeechTrainingResultsPageView.axaml`

| 编号与行号 | 发现 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [C12 · L13–39、320](../EGGtCSPlatform/Views/Pages/SpeechTrainingResultsPageView.axaml#L13) | 逐句表格的「详情」按钮另建 `ResultDetailsToggleTheme`，常态浅底无描边、圆角 5、内边距 `6,5`、选中为品牌实底和白字。另两页同作用的按钮使用共享眼睛图标和浅色选中态。 | §2.6 `TrainingResultThemes.SpeechSentenceDetail` 为 `ProductSurface` 白底、`ProductTrainingTableDivider` 1 像素描边、圆角 4、内边距 6、20×20 图标，选中为 `ProductPrimarySurface`（`#EEF0FF`）和品牌描边。 | 中 |
| [C13 · L43–67、197–213](../EGGtCSPlatform/Views/Pages/SpeechTrainingResultsPageView.axaml#L43) | 同名「导出实验结果」「复制配置」按钮另写模板、`MinHeight=32`、`Padding=10,5`。两个按钮暂未接入且保留全不透明，文字还显式用正常 `ProductText`。另两页的同名入口使用默认言语按钮并装配相同的 SVG 和标签。 | §2.6 `SpeechTrainingStyles` 基础按钮为最小高 34、圆角 5、内边距 `14,5`、字号 14，基础禁用态透明度 0.45。统一这组结果操作的模板与禁用反馈。 | 中 |
| [C14 · L99、143](../EGGtCSPlatform/Views/Pages/SpeechTrainingResultsPageView.axaml#L99) | 「实验时间」值单独缩为 13，「点位」值单独缩为 12。另两份结果页的同名栏位和本页相邻的摘要值用默认 14。 | §2.6 普通 `TextBlock` 为 `FontSize14`，保留当前点位允许换行的行为。L178 的「测试模式」缺少另两页同位置的同名字段，未用作字号对照。 | 低 |
| [C15 · L231–265](../EGGtCSPlatform/Views/Pages/SpeechTrainingResultsPageView.axaml#L231) | 与言语实验结果页和图片命名详情同级的四列结果指标重写了内部排列。两页都显示的「已完成句数」在此用 20×20 图标和 18 常规字重，言语实验单次详情用 16×16 图标和 18 SemiBold，且卡片底色与内边距不同。 | §2.6 `Border.soft` 提供浅底 `ProductStimulusTile`（`#FAFBFC`）、圆角 6、内边距 14。本页和图片命名详情已经使用。§1 `FontSize18` 可共用。基准未为指标标签图标或数字字重指定统一档，应由同组共享变体承载这些属性。 | 中 |
| [C16 · L297、311](../EGGtCSPlatform/Views/Pages/SpeechTrainingResultsPageView.axaml#L297) | 同级逐条结果表头使用 `ProductStimulusTile` 和顶角 `8,8,0,0`，行分隔用 `ProductResultTableDivider`。另两页的逐句、逐题结果表使用共同的言语训练表头和分隔色。 | §1 `ProductTrainingTableHeader`（`#F4F7FB`）、`ProductTrainingTableDivider`（`#DFE7F3`）。参照[实验结果表](../EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml#L135)和[图片命名结果表](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L214)。基准未给这类表头统一顶角。 | 中 |

### `desktop/EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml`

| 编号与行号 | 发现 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [C17 · L13–29、165](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L13) | 「干扰模式」开关另写滑轨、滑点和交互状态。触发器宽 58、滑轨最小高 28、圆角 14、滑点 20，字用 12，未选色为 `#AAB7CA`，滑点和标签直接写白色。 | §2.4 已有同类业务开关 `StimulusChannelToggleTheme` 56×24、圆角 12、白色滑点 16、`FontSize14` Medium、未选/禁用 `ProductDisabled`（`#AEB9CC`）。其模板共用同一个文字内容，复用尺寸与状态方案时需保留本页随状态切换的「开」「关」。白色取 §1 `ProductSurface`（`#FFFFFF`）。 | 中 |
| [C18 · L30–31](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L30) | 已选评分按钮字色写为 `#237246`，判错按钮文字写为 `#B72B33`。描边已引用语义资源。 | §1 `ProductFeedbackSuccessText`（`#237246`）、`ProductFeedbackErrorText`（`#B72B33`），分别可等值替换。 | 低 |
| [C19 · L32、173](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L32) | 继续或开始训练按钮的禁用态用 ID 选择器手写 `#ADB9CB`、白字、不透明度 1。 | §2.6 `Button.speech-action:disabled` 提供 `ProductStimulusDisabledText`（`#ACB7C8`）、白字、不透明度 1、无描边。可复用该禁用配色和状态，现有文字按钮是否采用图文模板需按其内容决定。 | 低 |
| [C20 · L76、78–79](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L76) | 干扰词三处灰色（`#8B9098`、`#555C67`、`#777E89`）直接写在控件上，第四个用继承色。 | §1 提供 `ProductTextMuted`（`#6B7D99`）等语义文字资源。基准没有干扰词各灰阶的同值键。保留既有刺激视觉强度需要为各色建立语义资源，字号 52、54 当前都已引用基准键。 | 低 |
| [C21 · L90](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L90) | 言语训练提示徽标的底色 `#FFF0ED`、字色 `#B94232` 为字面量。 | §1 `ProductTrainingAttentionSurface`（`#21FD5B38`）和 `ProductTrainingAttention`（`#FD5B38`）已用于言语训练的提示徽标，见[包络训练对应提示](../EGGtCSPlatform/Views/Pages/EnvelopeStimulationPageView.axaml#L226)。 | 低 |
| [C22 · L95–96](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L95) | 「正确」「错误」计数分别使用 `#009B59`、`#DD3748`。组内同角色的评分计数已使用共享语义资源。 | §1 `ProductExcellent`（`#38A169`）和 `ProductFeedbackError`（`#E91919`），见[包络训练对应计数](../EGGtCSPlatform/Views/Pages/EnvelopeStimulationPageView.axaml#L239)。 | 低 |
| [C23 · L99](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L99) | 渐入渐出提示卡已用专用阴影令牌，白色卡面仍写成命名色 `White`。 | §1 `ProductSurface`（`#FFFFFF`）。同时保留既有 `ProductPictureRampShadow`（`0 4 5 0 #333941B6`）。 | 低 |
| [C24 · L120](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L120) | 评分操作卡的外框色 `#D9E1EF`、阴影 `0 2 6 0 #226885B3` 手写，与同页已有令牌化的训练容器和卡片方案分离。 | §1 训练面板描边 `ProductTrainingPanelBorder`（`#DFE6F3`）、§2.6 普通卡阴影 `ProductCardShadow`（`0 4 12 0 #336885B3`）。基准未列与当前阴影参数完全一致的资源。 | 低 |
| [C25 · L154–155](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L154) | 「图片材料」「呈现顺序」是训练设置字段，仍匹配基础下拉。相邻工作流内，设置参数的包络训练字段与 RIR 背景噪声都使用 `.speech-field`。本页两个字段触发器圆角为 5，使用训练面板描边。 | §2.6 `ComboBox.speech-field` 采用圆角 6、`ProductStimulusInputBorder`（`#E2E8F2`）边和 `ProductStimulusBorder`（`#ECF2F8`）禁用底。图中训练设置字段可用该类，结果轮次筛选仍按基础下拉核对。 | 中 |
| [C26 · L172](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L172) | 「本轮已结束」成功提示直接写 `#279D61`，覆盖 `muted` 的文字画刷。 | §1 `ProductFeedbackSuccessText`（`#237246`），可继续保留 `muted` 提供的 13 号次要文字规格。 | 低 |
| [C27 · L208](../EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml#L208) | 「单次训练详情」中的同名「训练次数」字段标签在此使用默认 14、主文字色，言语实验结果页的同一筛选标签使用 `muted`。 | §2.6 `TextBlock.muted` 为 `FontSize13` 与 `ProductTextMuted`（`#6B7D99`）。言语实验页字色覆盖另外计入 C01。 | 低 |

### `desktop/EGGtCSPlatform/Views/Pages/SpeechRirSettingsView.axaml`

| 编号与行号 | 发现 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [C28 · L9–11、15–17、21–23、25–27、33](../EGGtCSPlatform/Views/Pages/SpeechRirSettingsView.axaml#L9) | 13 个坐标、时长与 SNR 输入已复用 `StimulusNumericInput`，每处重复写 `Height="32"` 和 `CornerRadius="6"`。外面真正显示的边框是 `PART_Spinner`，模板转发调用方的圆角。 | §1 有 `ProductStimulusNumericHeight`（32）和 `ProductControlRadius`（6）。§2.4 规定外框几何由调用方设置。坐标列和单值列分别使用 `6,0`、`8,0`，基准没有对应的等值 Padding 键，此处不判定间距缺陷。 | 低 |

### `desktop/EGGtCSPlatform/Controls/SpeechComparisonChart.cs`

| 编号与行号 | 发现 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [C29 · L29、150–152](../EGGtCSPlatform/Controls/SpeechComparisonChart.cs#L29) | 单序列趋势线和点外圈固定为 `#A044FF`，点内填充使用 `Brushes.White`。 | §1 `ProductPrimary`（`#3941B6`）可用作单序列的品牌强调色，`ProductSurface`（`#FFFFFF`）为同值点底。基准没有趋势线专用紫色键。若需保留紫色，需以语义画刷集中定义该序列色。 | 低 |
| [C30 · L30、159–167](../EGGtCSPlatform/Controls/SpeechComparisonChart.cs#L159) | 绘图坐标轴文字固定为 `#91A4C1`、`Typeface.Default` 和 11 号。用户切换字号档后，固定的 11 不随档位更新。 | §1 `ProductTrainingChartAxis`（`#A9BAD4`）、`AlibabaPuHuiTi`、动态 `FontSize11`。绘图控制可读取这些主题资源并在字号更新时重绘。 | 低 |
| [C31 · L56、60–62](../EGGtCSPlatform/Controls/SpeechComparisonChart.cs#L56) | 提示浮层文字 `#EEEEEE`、背景 `#CC222222` 直接构造画刷。 | §1 提供浅色产品表面 `ProductSurface`（`#FFFFFF`）与正文 `ProductText`（`#232B38`）。基准未定义此深色悬浮提示的同值资源或专用主题，保留深色外观需要主题资源承载这对配色。 | 低 |
| [C32 · L55–58](../EGGtCSPlatform/Controls/SpeechComparisonChart.cs#L55) | `ToolTip.FontSize = 12` 固定了自定义提示浮层的字号属性。 | §1 动态 `FontSize12`（100% 为 12），并核对提示内容里的 TextBlock 是否继承该字号。 | 低 |
| [C33 · L132](../EGGtCSPlatform/Controls/SpeechComparisonChart.cs#L132) | 绘制趋势网格线时重复创建 `#DFE7F3` 的画刷。 | §1 已有同值的 `ProductTrainingTableDivider`（`#DFE7F3`）作为训练结果分隔画刷。 | 低 |

### `desktop/EGGtCSPlatform/ViewModels/Pages/SpeechExperimentResultsPageViewModel.cs`

| 编号与行号 | 发现 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [C34 · L413–419](../EGGtCSPlatform/ViewModels/Pages/SpeechExperimentResultsPageViewModel.cs#L413) | 状态徽标前景和背景以十六进制字符串从视图模型送入。[实验结果页 L83](../EGGtCSPlatform/Views/Pages/SpeechExperimentResultsPageView.axaml#L83) 绑定后，「完成」用 `#EAF6EF` / `#32A269`，「中断」和「进行中」共用 `#FDEBEC` / `#EF4444`，后者也呈错误红色。 | §1 完成用 `ProductFeedbackSuccessSurface`（`#EBF6EF`）和 `ProductFeedbackSuccessText`（`#237246`），中断用 `ProductFeedbackErrorSurface`（`#FDE8E8`）和 `ProductFeedbackErrorText`（`#B72B33`）。基准未列「进行中」徽标的专用键，可按普通状态使用 `ProductTrainingChip`（`#F5F7FA`）和 `ProductText`（`#232B38`）。 | 中 |

### `desktop/EGGtCSPlatform/Controls/SpeechRirPreviewControl.cs`

| 编号与行号 | 发现 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [C35 · L24、29](../EGGtCSPlatform/Controls/SpeechRirPreviewControl.cs#L24) | 图面、外框和水平参考线直接用 `Brushes.White` 和 `Brushes.LightGray`。 | §1 白色表面 `ProductSurface`（`#FFFFFF`）、训练图表框线 `ProductTrainingChartBorder`（`#E6EBF4`）及轴线 `ProductTrainingChartAxis`（`#A9BAD4`）。 | 低 |
| [C36 · L31、53–54](../EGGtCSPlatform/Controls/SpeechRirPreviewControl.cs#L31) | 生效 RIR、直达声和早晚分界用框架固定画刷 `RoyalBlue`、`SeaGreen`、`DarkOrange`。页面图例也在文本中写死三种色名。 | §1 中可按主曲线、辅标记、分界强调的角色采用 `ProductPrimary`（`#3941B6`）、`ProductExcellent`（`#38A169`）、`ProductTrainingAttention`（`#FD5B38`）。基准未定义 RIR 专属三色。若改用现有主题画刷，须同步 [RIR 图例 L40](../EGGtCSPlatform/Views/Pages/SpeechRirSettingsView.axaml#L40) 的颜色表达。 | 中 |

## 共享文件实际复用

| 共享文件 | 已核实的加载与使用 |
| --- | --- |
| `SpeechTrainingStyles.axaml` | 实验结果、单轮演示结果、图片命名都在视图内直接 `StyleInclude`，使用默认文字和 `heading`、`muted`、`card`、`soft`、按钮或下拉基样式。RIR 设置由[包络训练父页 L26、518](../EGGtCSPlatform/Views/Pages/EnvelopeStimulationPageView.axaml#L25)引入该样式并承载子视图，RIR 的 `ComboBox.speech-field` 实际匹配。主要覆盖发生在实验结果页的静音文字和筛选下拉、单轮演示结果页的图文操作，以及图片命名的开关和继续按钮。 |
| `TrainingResultThemes.axaml` | 实验结果与图片命名各合并一次字典，各有三个 TabItem 显式使用 `SpeechResultTab`，各有一个表格行模板使用 `SpeechSentenceDetail`。单轮演示结果页以单面板呈现，逐句开关能复用共享主题，目前走自定义主题 C12。RIR 设置没有结果页签或逐条详情入口。 |

## 核查记录

- 读完六个 AXAML、四个同名 code-behind 和两份专属绘图控件，追到结果行颜色的视图模型属性。父页、应用资源和全局控件主题用于确认样式链。语音复制配置弹窗也由实验新建页调用，属于共用弹窗。静态 SVG、位图和图标按素材处理。
- 使用现有 Avalonia 12.1.1 测试程序集做无界面属性探针，核实了实验结果下拉 34/6、图片命名下拉 36/5、独立挂载 RIR 下拉 32/4，以及生产父页中的 RIR 下拉 36/6。最后一组禁用底实际为 `#ECF2F8`。RIR 坐标数值框的外层和模板步进器圆角均实际为 6。高度数字为 `MinHeight` 或显式 `Height` 属性，未测量窗口最终渲染高度、像素及视觉效果。
- C 组的「实验结果」主卡标题统一使用 `heading`。内嵌摘要标题、说明文字、全屏刺激与计时各有自己的层级。按同功能位置对照后记录 C06，文字规格的不同层级保留原有设计。

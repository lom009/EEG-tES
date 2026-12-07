# EEG-tES 桌面设计令牌变更清单

本次只提出变更候选，供确认后再实施。源码以当前工作区为准。生成清单时未构建、未运行自动测试、未截图。

## 1. Figma 读取与差异总表

| 直接读取的集合 | 已读取 / 集合变量总数 | 模式 | 来源 |
| --- | ---: | --- | --- |
| 01 Primitive / Color | 28 / 28 | Value | `VariableCollectionId:139:1087` |
| 02 Semantic / Color | 26 / 26 | Light | `VariableCollectionId:139:1088` |
| 03 Foundation / Dimension | 25 / 25 | Value | `VariableCollectionId:139:1089` |
| 04 Component | 6 / 6 | Value | `VariableCollectionId:139:1090` |

02 的 26 个颜色全部解析到 01 的原始值，04 的 6 个变量均为直接定义的尺寸，两组无未读变量。Figma 颜色按最接近的八位色值记载，透明色使用 Avalonia 的 `#AARRGGBB`。本次另直接复查了禁用输入、页签、状态徽标和边框等画布样本。旧提取第 9 节和附录 B 的画布色值只作历史旁证，除明确注明复查的样本外，其他节点未逐一重读。[Figma 文件](https://www.figma.com/design/1sFpUX3GlXOiFhODJu8GRK/EEG-tES-?node-id=1010-6075) · [既有 Figma 提取](/private/tmp/eeg-figma-spec/figma-extract.md)

**共 86 条颜色差异或语义缺口。A 3、B 2、C 6、D 75。** 其中有 10 个候选值对照、10 个专用语义键缺口、66 个源码专用颜色未找到设计对应。计数以一个色值及其画刷为一项，独立画刷单计。D 项是保留或暂缓建议。同色 37 项单独合计。尺寸和原始色缺项另列，均不计入颜色差异。

- **A** 可直接换值或按用途补键，影响小。
- **B** 值可对齐，影响多处可见状态，改前后看界面。
- **C** 同键混用或设计角色有冲突，先确认用途或拆键。
- **D** 建议保留现状或暂缓补键，理由逐项列出。

源码范围为 [DesignTokens.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml>) 的 112 个颜色及独立画刷，加上已确认覆盖相同用途的弹窗颜色。通用主题的旧深色梯度、图片及源图中的固定色、阴影组合的几何数据另有用途，本表按语义色及组件用色对照。这里只用颜色相近且有同类用途的项目做换值对照。

| 源码键 | 当前值 | Figma 变量名 | Figma 值 | 差异类型 | 来源 | 分级与理由 |
| --- | --- | --- | --- | --- | --- | --- |
| 同色 37 项 | 一致 | 已对应的角色或画布颜色 | 一致 | 同色 | `VariableID:147:1088`、`146:1091`、`149:1091` 等，另有既有第 9 节画布对照 | 包括主强调色、主要文字、白色表面、刺激输入默认边线、良好阻抗和黑色弹窗遮罩。色值一致的领域用途仍各自保留。 |
| `ProductColorPrimaryHover` / `ProductPrimaryHover` | #4C54C7 | `brand/hover` | #565FE0 | 近似不同 | `VariableID:147:1089` | B · 同用途换值。共用按钮、复选框、运行页和滚动条悬停色同时变亮，需查看实态。 |
| `ProductColorPrimaryPressed` / `ProductPrimaryPressed` | #3037A5 | `brand/pressed` | #2934CF | 近似不同 | `VariableID:147:1090` | B · 同用途换值。共用控件的按下色更偏蓝，图标按钮的持续选中态也复用该色。 |
| `ProductColorSurfaceSubtle` / `ProductSurfaceSubtle` | #F8FAFC | `background/subtle` | #ECF2F8 | 近似不同 | `VariableID:145:1090` | C · 先拆分用作禁用按钮前景的画刷，再按页面确认哪些浅底应采用设计值。 |
| `ProductColorBorder` / `ProductBorder` | #DCE5F1 | `border/default` | #E2E8F2 | 近似不同 | `VariableID:146:1091` | A · 同用途换值，引用限于电极角色按钮和小按钮的默认边线。 |
| `ProductColorDisabled` / `ProductDisabled` | #AEB9CC | `brand/disabled` | #ACB7C8 | 近似不同 | `VariableID:147:1091` | C · 同时用于禁用状态和可点击的关闭轨道，两者要分别确认用色。 |
| `ProductColorStimulusDisabledInput` / `ProductStimulusDisabledInput` | #ECF2F8 | `background/disabled` | #ACB7C8 | 近似不同 | `VariableID:145:1092`、`588:21972` | C · 设计节点的禁用输入实际用 `background/subtle`，保留浅底并将 `background/disabled` 用于经确认的独立用途。 |
| `ProductColorTabSurface` / `ProductTabSurface` | #EDF2F8 | `background/subtle` | #ECF2F8 | 近似不同 | `VariableID:145:1090`、`248:4182` | C · 电极未选页签可对齐，先确认同键的已选角色、通道选择器及言语训练禁用下拉是否同步。 |
| `ProductColorFeedbackErrorSurface` / `ProductFeedbackErrorSurface` | #FDE8E8 | —（画布设备状态徽标） | #1AE91919（约 10% 红） | 近似不同 | `309:18282` | D · 设备错误徽标约 10% 红在白底上的视觉接近源码实色，参数告警继续用实色可避免随底板换色。 |
| `ProductColorFeedbackSuccessSurface` / `ProductFeedbackSuccessSurface` | #EBF6EF | —（画布成功徽标） | #1A38A169（约 10% 绿）、#E7F4ED（实色） | 近似不同 | `355:14324、267:5911` | C · 成功标记和轮廓按钮悬停复用一键，徽标实色和透明底需分开确认。 |
| `ProductSettingsBackground` | #F5F7FB | `background/page` | #F5F7FA | 近似不同 | `VariableID:145:1087` | C · 设备页等整页背景可核对应用 `background/page`，运行页按钮底色应与页面底色分开决定。 |
| —（拟补 `ProductColorTextTertiary` / `ProductTextTertiary`） | — | `text（icon）/tertiary` | #7D7E80 | Figma 有源码无 | `VariableID:146:1087` | A · 可补三级文字颜色，先只接入确认属于三级的提示或元数据。 |
| —（拟补 `ProductColorTextInverse` / `ProductTextInverse`） | — | `text（icon）/inverse` | #FFFFFF | Figma 有源码无 | `VariableID:146:1089` | D · 多个按钮已有同色前景，统一重接前先确认暗底文字的独立维护需求。 |
| —（拟补 `ProductColorBorderStrong` / `ProductBorderStrong`） | — | `border/strong` | #ACB7C8 | Figma 有源码无 | `VariableID:146:1093` | D · 刺激禁用文字同色，缺少明确需要强边框的现有控件映射。 |
| —（拟补 `ProductColorBorderSelected` / `ProductBorderSelected`） | — | `border/selected` | #3941B6 | Figma 有源码无 | `VariableID:146:1094` | D · 角色选中边线与品牌主色同色，当前可沿用对应控件的引用。 |
| —（拟补 `ProductColorBorderInverse` / `ProductBorderInverse`） | — | `border/inverse` | #FFFFFF | Figma 有源码无 | `VariableID:169:1087` | D · 电极优状态的白色边线已有实现，可在白边需要独立变化时补。 |
| —（拟补 `ProductColorFeedbackSuccess` / `ProductFeedbackSuccess`） | — | `feedback/success` | #38A169 | Figma 有源码无 | `VariableID:147:1094` | D · 成功提示与优级阻抗目前共享同色，只有独立维护通用成功色时才拆并保留电极键。 |
| —（拟补 `ProductColorFeedbackInfo` / `ProductFeedbackInfo`） | — | `feedback/info` | #2F86FF | Figma 有源码无 | `VariableID:148:1087` | A · 可补独立的信息提示色，普通控件使用时可避开电极专用键限制。 |
| —（拟补 `ProductColorFeedbackWarning` / `ProductFeedbackWarning`） | — | `feedback/warning` | #F3A619 | Figma 有源码无 | `VariableID:148:1088` | D · 中等阻抗与通用警告用途不同，现有通用控件的另一种警告色需要先配对。 |
| —（拟补 `ProductColorFeedbackOrange` / `ProductFeedbackOrange`） | — | `feedback/orange` | #FD5B38 | Figma 有源码无 | `VariableID:212:2122` | D · 包络提示有同色的专用 `ProductTrainingAttention`，通用使用场景明确后再补。 |
| —（拟补 `ProductColorFeedbackPurple` / `ProductFeedbackPurple`） | — | `feedback/purple` | #9536F3 | Figma 有源码无 | `VariableID:217:2132` | D · 现由阳极色及刺激概览复用，在通用紫色反馈出现后再补。 |
| `ProductColorPrimaryLight2` / `ProductPrimaryLight2` | #6F76D8 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:7](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:7>)，Figma 对应未读到 | D · Fluent 的明暗阶资源有固定别名约束，库内未定义这些梯级。 |
| `ProductColorPrimaryLight3` / `ProductPrimaryLight3` | #9CA1E8 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:9](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:9>)，Figma 对应未读到 | D · Fluent 的明暗阶资源有固定别名约束，库内未定义这些梯级。 |
| `ProductColorPrimaryDark2` / `ProductPrimaryDark2` | #262C8A | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:13](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:13>)，Figma 对应未读到 | D · Fluent 的明暗阶资源有固定别名约束，库内未定义这些梯级。 |
| `ProductColorPrimaryDark3` / `ProductPrimaryDark3` | #1D226E | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:15](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:15>)，Figma 对应未读到 | D · Fluent 的明暗阶资源有固定别名约束，库内未定义这些梯级。 |
| `ProductColorPrimarySurface` / `ProductPrimarySurface` | #EEF0FF | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:17](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:17>)，Figma 对应未读到 | D · 用于品牌浅底、悬停边线或文字及表头选区，库内没有同角色的品牌浅色。 |
| `ProductColorPrimaryBorderSubtle` / `ProductPrimaryBorderSubtle` | #C9CDF2 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:19](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:19>)，Figma 对应未读到 | D · 用于品牌浅底、悬停边线或文字及表头选区，库内没有同角色的品牌浅色。 |
| `ProductColorPrimarySelection` / `ProductPrimarySelection` | #CCD0F7 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:21](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:21>)，Figma 对应未读到 | D · 用于品牌浅底、悬停边线或文字及表头选区，库内没有同角色的品牌浅色。 |
| `ProductColorDangerSurface` / `ProductDangerSurface` | #FFF1F0 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:76](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:76>)，Figma 对应未读到 | D · 是危险操作的浅底，`feedback/error` 是实色提示，直接用会削弱前背景层次。 |
| `ProductBatchErrorCount` | #E55252 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:94](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:94>)，Figma 对应未读到 | D · 现有 `BatchDeleteResultDialogView` 状态用色缺少同用途设计实例，保留操作状态区分。 |
| `ProductBatchErrorSurface` | #FFF6F6 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:95](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:95>)，Figma 对应未读到 | D · 现有 `BatchDeleteResultDialogView` 状态用色缺少同用途设计实例，保留操作状态区分。 |
| `ProductBatchErrorText` | #B43D3D | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:96](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:96>)，Figma 对应未读到 | D · 现有 `BatchDeleteResultDialogView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductBatchSuccessText` | #4F8A63 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:97](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:97>)，Figma 对应未读到 | D · 现有 `BatchDeleteResultDialogView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductConnectionErrorText` | #C53B3B | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:98](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:98>)，Figma 对应未读到 | D · 现有 `DeviceConnectionPageView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductConnectionLabel` | #65718A | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:99](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:99>)，Figma 对应未读到 | D · 现有 `DeviceConnectionPageView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductControlDangerHover` | #F78989 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:102](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:102>)，Figma 对应未读到 | D · 现有 `Button` 状态用色缺少同用途设计实例，保留操作状态区分。 |
| `ProductControlDisabledBorder` | #EBEEF5 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:103](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:103>)，Figma 对应未读到 | D · 现有 `Button` 部件边线或分隔线缺少同角色绑定，保留当前边线层次。 |
| `ProductControlDisabledText` | #C0C4CC | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:104](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:104>)，Figma 对应未读到 | D · 通用控件历史禁用主题，先核对其设计版式和禁用可读性，刺激参数已有自己的禁用文字色。 |
| `ProductControlDivider` | #E4E7ED | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:105](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:105>)，Figma 对应未读到 | D · 现有 `ButtonSpinner` 部件边线或分隔线缺少同角色绑定，保留当前边线层次。 |
| `ProductControlPlaceholderText` | #A8ABB2 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:107](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:107>)，Figma 对应未读到 | D · 现有 `ComboBox` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductControlPreviewSurface` | #F2F3F5 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:108](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:108>)，Figma 对应未读到 | D · 现有 `Button` 部件外观缺少同用途的设计变量或节点证据。 |
| `ProductControlSuccessHover` | #85CE61 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:110](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:110>)，Figma 对应未读到 | D · 现有 `Button` 状态用色缺少同用途设计实例，保留操作状态区分。 |
| `ProductControlTextSecondary` | #606266 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:112](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:112>)，Figma 对应未读到 | D · 现有 `Button` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductControlWarning` | #E6A23C | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:113](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:113>)，Figma 对应未读到 | D · 是通用控件警告主题，需先确认和中等阻抗以外的 Figma 警告样式是否对应。 |
| `ProductControlWarningHover` | #EBB563 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:114](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:114>)，Figma 对应未读到 | D · 现有 `Button` 状态用色缺少同用途设计实例，保留操作状态区分。 |
| `ProductDebugDivider` | #CBD5E1 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:115](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:115>)，Figma 对应未读到 | D · 现有 `CommunicationDebugWindow` 部件边线或分隔线缺少同角色绑定，保留当前边线层次。 |
| `ProductDeviceOptionText` | #8A98AD | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:116](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:116>)，Figma 对应未读到 | D · 现有 `DeviceConnectionDialogView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductDeviceWarningSurface` | #FFE7E3 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:117](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:117>)，Figma 对应未读到 | D · 现有 `ElectrodeConfigurationPageView` 状态用色缺少同用途设计实例，保留操作状态区分。 |
| `ProductDividerStrong` | #475569 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:118](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:118>)，Figma 对应未读到 | D · 现有 `CommunicationDebugWindow` 部件边线或分隔线缺少同角色绑定，保留当前边线层次。 |
| `ProductElectrodeInstructionText` | #8190A8 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:119](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:119>)，Figma 对应未读到 | D · 现有 `ElectrodeConfigurationPageView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductColorFormHoverBorder` / `ProductFormHoverBorder` | #C4CFDF | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:124](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:124>)，Figma 对应未读到 | D · 是表单悬停边线，`border/default` 对应普通状态。 |
| `ProductInlineErrorText` | #D64545 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:128](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:128>)，Figma 对应未读到 | D · 现有 `ApplicationUpdateWindow` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductPanelDivider` | #E8EDF4 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:129](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:129>)，Figma 对应未读到 | D · 现有 `BasicView` 部件边线或分隔线缺少同角色绑定，保留当前边线层次。 |
| `ProductPictureFixationMarker` | #8297B6 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:130](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:130>)，Figma 对应未读到 | D · 现有 `PictureNamingPageView` 部件外观缺少同用途的设计变量或节点证据。 |
| `ProductPictureIncorrectBorder` | #E04B4B | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:131](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:131>)，Figma 对应未读到 | D · 现有 `PictureNamingPageView` 部件边线或分隔线缺少同角色绑定，保留当前边线层次。 |
| `ProductResultTableDivider` | #E8EDF5 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:132](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:132>)，Figma 对应未读到 | D · 属于图表或表格的局部结构样式，需先核对相应绘制状态和边线用途。 |
| `ProductRunAcquisitionActive` | #36A66F | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:133](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:133>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductRunControlBorder` | #DDE3EC | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:134](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:134>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductRunControlText` | #34455D | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:135](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:135>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductRunDetailText` | #2F3B4E | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:136](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:136>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductRunIncomplete` | #E65058 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:137](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:137>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductRunInfoBorder` | #D8E5F5 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:138](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:138>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductRunInfoSurface` | #F2FFFFFF | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:139](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:139>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductRunSettingsText` | #33445B | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:140](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:140>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductRunStimulationActive` | #36A86A | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:141](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:141>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductRunSummaryLabel` | #718199 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:142](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:142>)，Figma 对应未读到 | D · 运行页专用状态或部件样式，缺少适用界面的同用途变量绑定。 |
| `ProductSimulationControlSurface` | #E8ECF4 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:144](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:144>)，Figma 对应未读到 | D · 现有 `SimulationGeneratorWindow` 部件外观缺少同用途的设计变量或节点证据。 |
| `ProductSimulationTextMuted` | #637189 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:145](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:145>)，Figma 对应未读到 | D · 现有 `SimulationGeneratorWindow` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductSingleStimulusErrorText` | #EE525C | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:146](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:146>)，Figma 对应未读到 | D · 现有 `SingleStimulusExperimentDialogView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductSingleStimulusFieldBorder` | #DDE6F2 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:147](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:147>)，Figma 对应未读到 | D · 现有 `SingleStimulusExperimentDialogView` 部件边线或分隔线缺少同角色绑定，保留当前边线层次。 |
| `ProductTextHint` | #7889A1 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:150](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:150>)，Figma 对应未读到 | D · 现有 `BatchDeleteResultDialogView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductTextMetadata` | #7A8BA8 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:151](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:151>)，Figma 对应未读到 | D · 现有 `ApplicationUpdateWindow` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductTextSecondary` | #64748B | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:152](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:152>)，Figma 对应未读到 | D · 现有 `BatchExportDialogView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductTextSectionHeading` | #27364D | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:153](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:153>)，Figma 对应未读到 | D · 现有 `BatchDeleteResultDialogView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductTextSlate` | #334155 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:154](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:154>)，Figma 对应未读到 | D · 现有 `CommunicationDebugWindow` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductTextStrong` | #26364E | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:155](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:155>)，Figma 对应未读到 | D · 现有 `ExperimentRunPageView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductToleranceFieldLabel` | #7185A4 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:156](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:156>)，Figma 对应未读到 | D · 现有 `ToleranceSubjectDialogView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductToleranceWarning` | #FF6949 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:157](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:157>)，Figma 对应未读到 | D · 现有 `ToleranceTestPageView` 状态用色缺少同用途设计实例，保留操作状态区分。 |
| `ProductTrainingChartAxis` | #A9BAD4 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:158](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:158>)，Figma 对应未读到 | D · 属于图表或表格的局部结构样式，需先核对相应绘制状态和边线用途。 |
| `ProductTrainingChartBorder` | #E6EBF4 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:159](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:159>)，Figma 对应未读到 | D · 属于图表或表格的局部结构样式，需先核对相应绘制状态和边线用途。 |
| `ProductTrainingPanelBorder` | #DFE6F3 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:160](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:160>)，Figma 对应未读到 | D · 现有 `PictureNamingPageView` 部件边线或分隔线缺少同角色绑定，保留当前边线层次。 |
| `ProductTrainingTableDivider` | #DFE7F3 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:161](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:161>)，Figma 对应未读到 | D · 属于图表或表格的局部结构样式，需先核对相应绘制状态和边线用途。 |
| `ProductTrainingTableHeader` | #F4F7FB | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:162](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:162>)，Figma 对应未读到 | D · 属于图表或表格的局部结构样式，需先核对相应绘制状态和边线用途。 |
| `ProductTrainingTextMuted` | #7C91B1 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:163](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:163>)，Figma 对应未读到 | D · 现有 `SpeechExperimentResultsPageView` 文字层级或状态有独立用途，缺少相同角色的设计绑定。 |
| `ProductUtilityControlSurface` | #F7F9FC | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:164](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:164>)，Figma 对应未读到 | D · 现有 `BatchDeleteResultDialogView` 部件外观缺少同用途的设计变量或节点证据。 |
| `ProductWaveformGuide` | #CAD5E4 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:165](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:165>)，Figma 对应未读到 | D · 属于图表或表格的局部结构样式，需先核对相应绘制状态和边线用途。 |
| `ProductWaveformSettingsLabel` | #7C8BA0 | — | — | 源码有 Figma 无 | [DesignSystem/DesignTokens.axaml:166](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:166>)，Figma 对应未读到 | D · 属于图表或表格的局部结构样式，需先核对相应绘制状态和边线用途。 |

## 2. 影响面

脚本解析了 `Views`、`Controls` 下的所有 `.axaml` 和 `App.axaml`，共 119 个文件。统计属性值、元素正文中的 `StaticResource` / `DynamicResource`，以及命名资源声明的 `ResourceKey`。同一文件中的多次引用分别计数，文件数去重。画刷到色值的定义只出现在令牌字典，不算作界面文件的色值直接引用。另查了这两目录下的代码资源查找，未找到对这十个候选键的额外直接调用。通用控件在各页面实例化以及外部主题的隐式消费会扩大实态影响，未虚计为源码引用。

| 按受影响文件数排序 | 画刷键 · 次数 / 文件数 | 色值键 · 次数 / 文件数 | 去重文件 | App 别名下游 |
| --- | --- | --- | ---: | --- |
| `PrimaryHover` | `ProductPrimaryHover` · 63 / 37 | `ProductColorPrimaryHover` · 1 / 1 | 37 | `ScrollBarThumbFillPointerOver`、`DataGridRowSelectedHoveredBackgroundBrush`、`DataGridRowSelectedHoveredUnfocusedBackgroundBrush`、`SystemAccentColorLight1` |
| `PrimaryPressed` | `ProductPrimaryPressed` · 66 / 34 | `ProductColorPrimaryPressed` · 1 / 1 | 34 | `ScrollBarThumbFillPressed`、`ScrollBarButtonArrowForegroundPressed`、`SystemAccentColorDark1` |
| `SurfaceSubtle` | `ProductSurfaceSubtle` · 20 / 11 | `ProductColorSurfaceSubtle` · 0 / 0 | 11 | — |
| `Disabled` | `ProductDisabled` · 18 / 10 | `ProductColorDisabled` · 0 / 0 | 10 | — |
| `SettingsBackground` | `ProductSettingsBackground` · 5 / 4 | 无独立色值键 · 0 / 0 | 4 | — |
| `TabSurface` | `ProductTabSurface` · 4 / 3 | `ProductColorTabSurface` · 0 / 0 | 3 | — |
| `FeedbackSuccessSurface` | `ProductFeedbackSuccessSurface` · 3 / 3 | `ProductColorFeedbackSuccessSurface` · 0 / 0 | 3 | — |
| `FeedbackErrorSurface` | `ProductFeedbackErrorSurface` · 2 / 2 | `ProductColorFeedbackErrorSurface` · 0 / 0 | 2 | — |
| `Border` | `ProductBorder` · 2 / 1 | `ProductColorBorder` · 0 / 0 | 1 | — |
| `StimulusDisabledInput` | `ProductStimulusDisabledInput` · 1 / 1 | `ProductColorStimulusDisabledInput` · 0 / 0 | 1 | — |

### 强调色别名

| `App.axaml` 资源 | 源码色值键 | 校对 |
| --- | --- | --- |
| `SystemAccentColor` | `ProductColorPrimary` | 两个 `FluentTheme.Palettes` 的 `Accent` 也直接指向本色 |
| `SystemAccentColorLight1` | `ProductColorPrimaryHover` | 本次候选 |
| `SystemAccentColorLight2` | `ProductColorPrimaryLight2` | 框架明阶，同类颜色未在 Figma 定义 |
| `SystemAccentColorLight3` | `ProductColorPrimaryLight3` | 框架明阶，同类颜色未在 Figma 定义 |
| `SystemAccentColorDark1` | `ProductColorPrimaryPressed` | 本次候选 |
| `SystemAccentColorDark2` | `ProductColorPrimaryDark2` | 框架暗阶，同类颜色未在 Figma 定义 |
| `SystemAccentColorDark3` | `ProductColorPrimaryDark3` | 框架暗阶，同类颜色未在 Figma 定义 |

悬停的 63 处画刷引用含 `App.axaml` 内 3 个别名声明。按下的 66 处画刷引用含 `App.axaml` 内 2 个别名声明。两项各另有 1 个色值别名。上表所列悬停、按下别名在统计范围内无第二层显式资源引用，框架仍可按资源名消费滚动条和表格状态。主色 `ProductColorPrimary` 的 4 处直接引用包含两套 Fluent 色板、应用级 `SystemAccentColor` 别名及登录页一处引用。应用根当前请求的是 Light，Dark 色板保留同一主强调色绑定。[App.axaml 强调色别名](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/App.axaml:154>) · [Fluent 色板](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/App.axaml:431>)

### 主要页面与控件文件

去除 `App.axaml` 后，取十项候选直接引用总次数最高的十个文件。同次数按路径排序。上面的候选表已按各候选覆盖的文件数排序。

| 页面或控件 | 候选键直接引用数 | 主要部位 |
| --- | ---: | --- |
| [ElectrodeThemes.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/ElectrodeThemes.axaml>) | 14 | 模式页签、角色按钮及小按钮 |
| [CheckBox.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/CheckBox.axaml>) | 13 | 复选框，含勾选、按下、禁用 |
| [ExperimentRunPageView.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml>) | 12 | 运行页按钮、结果及波形复选框 |
| [IconButton.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/IconButton.axaml>) | 11 | 图标按钮，含轮廓成功悬停和持续选中 |
| [Button.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/Button.axaml>) | 8 | 共用按钮主题，含普通和强调按钮 |
| [StimulusChannelToggleTheme.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulusChannelToggleTheme.axaml>) | 8 | 刺激通道开关和固定通道轨道 |
| [StimulusOptionItemTheme.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulusOptionItemTheme.axaml>) | 6 | 刺激范式选项边线和选中底色 |
| [ToggleButton.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/ToggleButton.axaml>) | 6 | 共用开关悬停、按下及禁用 |
| [StartExperimentPageView.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/StartExperimentPageView.axaml>) | 6 | 实验方式切换和被试表单分区 |
| [HistoryControlThemes.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/HistoryControlThemes.axaml>) | 5 | 历史页表格列、下拉与复选框 |

## 3. 测试约束

以下是按源码断言推导的结果。单独修改色值定义、保留现有键和所有引用的候选改动，未发现会触发 `AxamlDesignResourceTests` 失败的断言。

| 检查 | 绑定的要求 | 对变更的影响 |
| --- | --- | --- |
| `PageColorsUseDesignResources`、`HexColor` 与 `ExistingColors` | 扫描页面及控件颜色属性中的十六进制字面量。允许项按文件和大写色值记录，首次消费后从集合移除，最后要求没有多余项。跳过 `DesignTokens.axaml` 与 `App.axaml` 的 `Application.Resources` 子树。 | 调整或新增令牌字典里的色值无需改白名单。迁移某个白名单字面量时同步删掉对应文件和旧色条目，否则剩余项断言失败。改页面中的字面量或再添一处同色字面量会触发新字面量断言。 |
| `CommonLightControlThemesDoNotUseLegacyDarkOrSystemBlueTokens` | 14 个浅色控件主题的属性禁用部分旧深色键及字面量 `#409EFF`、`#337ECC`、`#ECF5FF`、`#A0CFFF`、`#0078D7`、`#2F86FF`，跳过预览节点。 | 判属性文字，不解引用。令牌字典中的 `#2F86FF` 不触发。把该蓝色写成受查主题里的直接色值会失败。普通信息提示若获准接入，使用独立的语义画刷。 |
| `ElectrodeSelectionAndGoodImpedanceColorsAreReservedForTheirSemanticRoles` | `ElectrodeColorResource` 匹配 `ProductSelected`、`ProductGood` 及对应的 `ProductColor*` 键。令牌定义免查，仅点位良好状态、阻抗列表指定角色和质量样式、图例的 `Ellipse` 等位置获准使用。 | 只换定义色值不触发。普通控件引用这组键会失败，把它们改名则可能绕过用途检查，应保留专用键和限制。 |
| `FluentThemeUsesProductAccentInBothVariants` | Light 和 Dark 的 `Accent` 精确等于 `{StaticResource ProductColorPrimary}`。 | 源码主色值可变但本次同色。删除任一色板或改用字面量、画刷、其他键都会失败。 |
| `AppOverridesSystemAccentPaletteAndInteractiveFluentResources` | 根主题为 `Light`。7 个色值别名须指向现有指定键。15 个交互画刷别名须存在并指向已定义的 `ProductPrimary*`。 | 悬停和按下更新色值不受影响。移除缺少 Figma 对应的明暗阶键、改名或换掉指定色值别名会失败。 |
| `TextBoxThemeKeepsPrimaryFocusBorderVisible` | 最后一个聚焦边框样式必须引用 `{DynamicResource ProductPrimary}`。 | 换令牌值不改变断言。如换为其他画刷键，即使同色也会失败。 |
| `FontSizesUseDynamicResources` / `ControlThemesDoNotContainNestedTemplateSelectors` | 检查字面量字号与模板内多段选择器。 | 颜色值调整不涉及这两项。 |

[设计资源测试](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform.Tests/AxamlDesignResourceTests.cs:116>)

**视觉断言的具体风险。** `envelope` 和 `envelope-interactions` 走同一视觉宿主。其 `AssertTrainingStyles` 对禁用语速与延时数字框中 `PART_Spinner` 的底色精确要求 `#ECF2F8`。如果将 `ProductStimulusDisabledInput` 直接改成 `#ACB7C8`，执行到该状态就会失败。它也要求禁用下拉底色 `#ECF2F8`，输入框边线 `#E2E8F2`，禁用动作按钮底色 `#ACB7C8`。禁用下拉在言语样式里引用 `ProductTabSurface`，如果拆项，须跑实际禁用状态确认级联结果。仅将 `ProductBorder` 改成 `#E2E8F2` 不改变输入框独立的 `ProductStimulusInputBorder`。耐受度视觉宿主还对聚焦边线锁定 `#3941B6`，本轮该主色同色。[视觉断言](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform.VisualTests/EnvelopeVisualApp.cs:1132>) · [数字输入禁用模板](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulusNumericInput.axaml:115>) · [耐受度视觉断言](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform.VisualTests/ToleranceVisualApp.cs:731>)

## 4. 需要确认的用途

| 候选 | 现有界面的变化和建议 |
| --- | --- |
| `PrimaryHover` | 运行页复选框及共用按钮的指针移入状态会变亮，刺激输入与角色按钮的悬停边线也会变化。可换值，和常态 `#3941B6` 放在同张图里检查差异。[ExperimentRunPageView.axaml:179](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml:179>) · [StimulusNumericInput.axaml:109](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulusNumericInput.axaml:109>) |
| `PrimaryPressed` | 按下的面、字和边线会更偏蓝。图标按钮 `.active` 静态状态也用按下值，需要和真正按下状态一起看。可先保留组件用法，视觉确认后再判断是否有独立持续选中需求。[IconButton.axaml:319](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/IconButton.axaml:319>) |
| `SurfaceSubtle` | 电极角色按钮和信息块、通道映射行、耐受度卡片、开始实验表单、图片命名及言语结果的指标底色会变深。三处还把它用作禁用按钮的前景。建议先用独立的 `ProductColorTextOnDisabled` / `ProductTextOnDisabled` 保留现行禁用按钮文字，再判断浅底哪些接入 `background/subtle`。[ElectrodeThemes.axaml:156](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/ElectrodeThemes.axaml:156>) · [ConfirmationButtonTheme.axaml:22](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/ConfirmationButtonTheme.axaml:22>) · [ApplicationUpdateWindow.axaml:33](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/ApplicationUpdateWindow.axaml:33>) · [ElectrodeConfigurationPageView.axaml:211](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/ElectrodeConfigurationPageView.axaml:211>) · [PhysicalChannelMappingPageView.axaml:69](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/PhysicalChannelMappingPageView.axaml:69>) · [ToleranceTestPageView.axaml:23](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/ToleranceTestPageView.axaml:23>) |
| `Border` | 电极页角色按钮（含 2D／3D 切换）与小按钮（含重置视角）的默认边线会微微变浅。两个引用均为默认边线，可直接换值；现行参数输入的 `ProductStimulusInputBorder` 已等于目标设计值。[ElectrodeThemes.axaml:48](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/ElectrodeThemes.axaml:48>) · [ElectrodeConfigurationPageView.axaml:25](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/ElectrodeConfigurationPageView.axaml:25>) |
| `Disabled` | 按钮、复选框、更新窗口和图片命名开关的禁用底色或边线会变化；刺激通道轨道的未选普通态也会一起变。建议将关闭态与禁用态分别决定，若需拆分可保留现值给 `ProductStimulusToggleOff`。[CheckBox.axaml:162](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/CheckBox.axaml:162>) · [StimulusChannelToggleTheme.axaml:13](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulusChannelToggleTheme.axaml:13>) · [PictureNamingPageView.axaml:28](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml:28>) |
| `StimulusDisabledInput` | 刺激参数与言语训练共用数字控件。画布节点 `588:21972` 的底绑定 `background/subtle`，文字节点 `588:21973` 却绑定 `background/disabled`。底和字如果都改为 `#ACB7C8`，值和单位会与底色一样。建议维持 `#ECF2F8`，如需新增通用禁用底则用 `ProductColorBackgroundDisabled` / `ProductBackgroundDisabled`，接入经确认的独立场景。[StimulusNumericInput.axaml:115](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulusNumericInput.axaml:115>) |
| `TabSurface` | 电极未选模式页签的设计确实为 `#ECF2F8`，节点 `248:4182` 直接绑定。此键还负责已选的普通角色按钮、刺激通道选择器和言语训练禁用下拉。建议先核对共用是否符合设计，若只改模式页签，新增 `ProductElectrodeInactiveTabSurface` 并只迁移该处。[ElectrodeThemes.axaml:5](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/ElectrodeThemes.axaml:5>) · [ImpedanceStatusItem.axaml:43](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/ImpedanceStatusItem.axaml:43>) · [SpeechTrainingStyles.axaml:86](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/SpeechTrainingStyles.axaml:86>) |
| `FeedbackErrorSurface` | 源码用于刺激参数错误及通道分配错误徽标。Figma 的样本是设备错误徽标，原色约 10% 红，白底混色可近似源码实色。在非白底直接改成透明红会随层变化，建议维持参数实底。[StimulusParameterEditor.axaml:143](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulusParameterEditor.axaml:143>) · [StimulationChannelAllocationEditor.axaml:99](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulationChannelAllocationEditor.axaml:99>) |
| `FeedbackSuccessSurface` | 源码同时用于参数及通道成功徽标、成功轮廓按钮的悬停底色。设计有透明徽标，也有实色标签。若确认徽标使用 `#1A38A169`，已有 `ProductFeedbackSuccessBadgeSurface` 可供同类使用，悬停底色按自己的状态核对。[StimulusParameterEditor.axaml:51](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulusParameterEditor.axaml:51>) · [StimulationChannelAllocationEditor.axaml:40](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/StimulationChannelAllocationEditor.axaml:40>) · [IconButton.axaml:282](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/IconButton.axaml:282>) |
| `SettingsBackground` | 设备连接页、通信调试窗口、模拟生成器窗口及运行页紧凑按钮会变化。建议先比对证实设备页等整页需用 `background/page`，按需要新增 `ProductColorPageBackground` / `ProductPageBackground`。紧凑按钮保留独立填充。[DeviceConnectionPageView.axaml:13](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/DeviceConnectionPageView.axaml:13>) · [SimulationGeneratorWindow.axaml:13](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/SimulationGeneratorWindow.axaml:13>) · [CommunicationDebugWindow.axaml:17](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/CommunicationDebugWindow.axaml:17>) · [ExperimentRunCompactButtonTheme.axaml:13](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/ExperimentRunCompactButtonTheme.axaml:13>) |

阻抗优、良、中、差以及选中、阳极等角色有各自的视觉含义。即便良好阻抗和通用信息色都是 `#2F86FF`，仍保留已受测试保护的点位语义键。直接复查的 Figma 点位母版 `248:3848` 使用浅紫填充和旧品牌边线，当前项目以统一的点位选中、检测与标签行为为准，母版仅作样式参考。

## 5. Figma 有、源码缺少专用键的情况

差异总表已逐项列出 10 个缺专用键的角色及建议名称。另有以下需要确认边界的项目。

- `background/overlay`（`VariableID:149:1091`）确认为黑色 `#000000`。源码已经有 `DialogOverlayColor` / `DialogOverlay`，实际由正式弹窗宿主引用三次。无需补重复的 `ProductColorBackgroundOverlay` / `ProductBackgroundOverlay`。如未来统一键名，用新键原位替换旧键和全部引用。透明度另见尺寸清单。[App.axaml:234](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/App.axaml:234>) · [DialogAdornerHost.axaml:18](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Dialog/DialogAdornerHost.axaml:18>)
- `text（icon）/tertiary` 确认为 `#7D7E80`。`ProductTextSecondary`、`ProductTextHint` 和 `ProductTextMetadata` 均已有各自引用，不按名称批量改。直读节点 `399:5867` 上的绑定属于名为「num（隐藏这一层）」的容器，缺少可见用例时先只作补键候选。[DesignTokens.axaml:150](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:150>)
- `background/page` 和 `background/disabled` 的专用匹配缺口分别合并在 `SettingsBackground` 和 `StimulusDisabledInput` 的 C 项，以免重复计数。`background/page 2`、`border/subtle`、`text（icon）/disabled` 已有同值刺激组件键。如需推广通用命名，先查清现有引用再迁移。
- 01 的 `brand/500`、`brand/700` 和 `neutral/500` 已通过悬停、按下和三级文字候选覆盖。`green/400 #36B57D`（`VariableID:142:1091`）、`orange/400 #FD7557`（`143:1087`）、`red/500 #FE4E4E`（`143:1089`）、`cyan/500 #00B5DA`（`143:1092`）无已确认的同角色通用键，先按实际用途引入，勿替换已定义的反馈等级。
- 01 的 `blue-gray/500 #6885B3`、`shadow/floating #296885B3` 和 `shadow/control #1F6885B3` 是效果颜色（`VariableID:143:1093`、`158:1088`、`158:1089`）。`shadow/control` 已出现在历史控件的固定阴影字面量中。只在对应阴影的偏移、模糊、扩展和颜色都确认后补组合资源。[DesignTokens.axaml:168](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:168>) · [HistoryControlThemes.axaml](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/HistoryControlThemes.axaml>)

## 6. 尺寸令牌候选

03 有 25 个全局尺寸定义，04 有 6 个组件尺寸。本表列出全部 31 个变量，并标明可补或可复用的键。值相同的现有用法仍需核对用途。可独立用于间距或高度的数值采用 `x:Double`，内边距和边框厚度采用 `Thickness`，圆角采用 `CornerRadius`，网格列宽或行高按网格属性类型使用。复用时可先面向新调用及已确认的等值位置。

| Figma 变量 | 值 | 源码候选名 | 源码现状与建议 | 来源 |
| --- | ---: | --- | --- | --- |
| `space/0` | 0 | 沿用字面量 | 零间距多用于显式清空，一致性收益有限。 | `VariableID:150:1087` |
| `space/2` | 2 | ProductSpace2 | 可抽取常用细间距。角色选中图标的边距已有 2 的局部组合。 | `VariableID:150:1088` |
| `space/4` | 4 | ProductSpace4 | App 的 `SpacingXs` 是 `Thickness=4`。数字间距与内边距按属性类型复用。 | `VariableID:150:1089` |
| `space/6` | 6 | ProductSpace6 | 电极角色图标和文字的间距已有 6。 | `VariableID:150:1090` |
| `space/8` | 8 | ProductSpace8 | App 的 `SpacingSm` 为 `Thickness=8`，电极信息行和刺激组件已有间距 8。 | `VariableID:150:1091` |
| `space/10` | 10 | ProductSpace10 | `FormInput` 里已有 `Spacing=10`，确认所属同一组间距后抽取。 | `VariableID:150:1092` |
| `space/12` | 12 | ProductSpace12 | 通用卡片和图例有 12 的内边距，同一属性类型才共用。 | `VariableID:150:1093` |
| `space/16` | 16 | ProductSpace16 | App 的 `SpacingMd` 为 `Thickness=16`，电极侧栏与运行页分栏已有 16。 | `VariableID:150:1094` |
| `space/20` | 20 | ProductSpace20 | `ProductPanelPadding=16,20` 已使用此档，保留非对称组合。 | `VariableID:151:1087` |
| `space/24` | 24 | ProductSpace24 | 电极页和运行页页面栏间距已有 24。 | `VariableID:151:1088` |
| `space/32` | 32 | ProductSpace32 | 可先补间距档位，使用时区分间距与高度。 | `VariableID:151:1089` |
| `space/40` | 40 | ProductSpace40 | 可先补间距档位，使用时区分间距与高度。 | `VariableID:151:1090` |
| `space/64` | 64 | ProductSpace64 | 按需补间距实例，外壳页头的 64 使用页头高度键。 | `VariableID:151:1091` |
| `radius/none` | 0 | ProductRadiusNone（按需） | 常见字面量 0，集中表达直角有复用场景再补。 | `VariableID:151:1092` |
| `radius/xs` | 4 | 复用 CornerSm，或 ProductRadiusXs | 现有 `CornerSm` 和 `ProductCalendarPopupRadius` 都是 4，保留组件独立语义。 | `VariableID:151:1093` |
| `radius/sm` | 6 | 复用 ProductControlRadius | 现有 6，电极小按钮等已引用。 | `VariableID:151:1094` |
| `radius/md` | 8 | 复用 CornerMd，或 ProductRadiusMd | 现有 `CornerMd=8`，阻抗图例圆角仍为字面量 8。 | `VariableID:152:1087` |
| `radius/lg` | 12 | 复用 ProductCardRadius | 现有 `ProductCardRadius` 与 `CornerLg` 同为 12。 | `VariableID:152:1088` |
| `radius/xl` | 16 | 复用 ProductElectrodePanelRadius，或 ProductRadiusXl | 现有 `ProductElectrodePanelRadius=16`。先确认独立用途。 | `VariableID:152:1089` |
| `radius/full` | 999 | ProductRadiusFull | 刺激成功徽标有 999 的字面量。`CornerPill=20` 是固定半径，保留。 | `VariableID:152:1090` |
| `opacity/disabled` | 40% | ProductOpacityDisabled | 只接入确认采用 40% 的禁用态。电极未选不可用点是 45%，电极模式页签禁用为 55%，其他禁用策略需按控件核对。 | `VariableID:152:1091` |
| `opacity/muted` | 30% | ProductOpacityMuted | 用于已有项目规则中的已分配点位降显。当前电极模板看到的 45% 是未分配不可用点，勿当作同状态。 | `VariableID:152:1092` |
| `opacity/overlay` | 45% | ProductOpacityOverlay | 当前正式遮罩打开后是 60%，旧注入路径的黑底层是 50%。是否改成 45% 需先确认遮罩场景。 | `VariableID:152:1093` |
| `stroke/default` | 1 | ProductBorderThicknessDefault | 常见 1，包括角色按钮、数字输入与共用控件，实线轮廓可用同型 `Thickness`。 | `VariableID:152:1094` |
| `stroke/selected` | 2 | ProductBorderThicknessSelected | `PrimaryBorderThickness=2` 已在文本框、列表和图标按钮主题使用，须核对状态；点位或路径描边如需使用以数值类型引用。 | `VariableID:153:1087` |
| `electrode/size` | 40 | ProductElectrodeSize（先确定尺寸口径） | Figma 变量 40，2.0 母版及源码二维点均为 44，定位依赖 22 半径。保留现状，单独确认是否未来统一。 | `VariableID:153:1088` |
| `control/height/sm` | 28 | ProductControlHeightSm | 尺寸档为 28，电极上方小按钮实际高 30，图标 28 属于不同角色。按同稿确认的紧凑控件接入。 | `VariableID:153:1089` |
| `control/height/md` | 32 | ProductControlHeightMd | `ProductRoleButtonHeight`、`ProductStimulusNumericHeight` 均为 32，运行页紧凑按钮也写 32。可先共用同档的默认高度，保留组件尺寸语义。 | `VariableID:153:1090` |
| `control/height/lg` | 40 | ProductControlHeightLg | `ProductModeTabHeight=40`，日期选择器也是 40。只覆盖同档控件。 | `VariableID:153:1091` |
| `panel/width` | 400 | ProductPanelWidth | 电极右栏、运行页右栏已写 400，确认列宽用途后可命名。`BasicView` 的 MaxWidth 400 有不同约束。 | `VariableID:153:1092` |
| `header/height` | 64 | ProductHeaderHeight | `BasicView` 第一行高 64，首页同高的底部区域另有用途。 | `VariableID:153:1093` |

间距还存在 App 的 `SpacingLg=28` 和页面混合边距。组件自定义尺寸包含 72 宽的刺激数字格，以及多处 30、36、38 高的控件。独立圆角、点位布局和固定头图比例需要保留页面或组件语义。电极 44 尺寸目前对应共享 `ElectrodeHeadMapLayout` 的 22 半径，任何将来调整需在采集、刺激、物理通道映射三个入口一致验证。[App.axaml:185](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/App.axaml:185>) · [DesignTokens.axaml:179](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/DesignSystem/DesignTokens.axaml:179>) · [ElectrodePoint.axaml:24](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Controls/ElectrodePoint.axaml:24>) · [ElectrodePositionCatalog.cs:15](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/ViewModels/Pages/ElectrodePositionCatalog.cs:15>) · [BasicView.axaml:37](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/BasicView.axaml:37>) · [ElectrodeConfigurationPageView.axaml:21](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/ElectrodeConfigurationPageView.axaml:21>) · [ExperimentRunPageView.axaml:284](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform/Views/Pages/ExperimentRunPageView.axaml:284>)

## 7. 执行顺序和验证方案

1. **保存当前基线。** 用户确认清单后，用同一份当前源码在 `/private/tmp` 的副本构建并跑所选场景。保持字号、系统缩放、窗口尺寸、素材、数据和控件状态一致。基线有失败时先记下用例和原因，避免把既有问题算到色值改动上。
2. **先处理 A。** 从默认电极边线开始。三级文字和通用信息色按确认过的实际用途接入。旧键已有调用时，先核对全部引用。
3. **再处理 B。** 悬停和按下分别换值，并保留两套色板与全部系统别名的绑定。分别截图默认、悬停、按下、键盘聚焦和持续选中，检查滚动条和表格的已选悬停。
4. **最后处理 C。** 先按用途决定共用或拆分，再迁移确认对应的控件。刺激数字框的禁用背景和文字要一起核对。若另行确认尺寸变更，单独做一轮对比。D 逐项保留或延期，等待对应用例。
5. **测试和视觉复查。** 先跑 `AxamlDesignResourceTests`，再跑 `StimulusConfigurationNavigationTests`、`StimulationChannelConfigurationTests`（含 `SharedElectrodeTests.cs` 的分部测试）、`ElectrodeGeometryConfigurationTests`、`StimulusParameterPolicyTests`、`ExperimentRunPageViewModelTests`。如果改动触及窗体、页面模板或资源连接，最后跑完整 `EGGtCSPlatform.Tests`。设备状态使用既有视觉宿主的模拟场景。硬件流程和颜色更改保持分离。

在临时副本的 `desktop` 目录，测试和视觉宿主可分别使用以下入口。

```sh
dotnet test EGGtCSPlatform.Tests --filter 'FullyQualifiedName~AxamlDesignResourceTests'
dotnet test EGGtCSPlatform.Tests --filter 'FullyQualifiedName~StimulusConfigurationNavigationTests|FullyQualifiedName~StimulationChannelConfigurationTests|FullyQualifiedName~ElectrodeGeometryConfigurationTests|FullyQualifiedName~StimulusParameterPolicyTests|FullyQualifiedName~ExperimentRunPageViewModelTests'
dotnet run --project EGGtCSPlatform.VisualTests -- --scenario=electrode-configuration --output-directory=/private/tmp/eeg-figma-spec/token-visual/before/electrode-configuration --timeout-seconds=60
```

输出建议分别使用 `/private/tmp/eeg-figma-spec/token-visual/before/<场景>/` 与 `/private/tmp/eeg-figma-spec/token-visual/after/<场景>/`，需要时将对照图放进同目录下的 `diff/<场景>/`。按同名截图比对，视觉宿主未主动截取的悬停、按下、弹窗覆层状态，在相同设置下补拍。

| VisualTests 场景 | 截图和状态对照 |
| --- | --- |
| `electrode-configuration`、`electrode-configuration-shared`、`eeg-mapping` | 未选／选中页签、默认角色边线和小按钮、阻抗下拉与图例、二维点位的共享／检测状态、物理通道映射行。确认头图与点位在不同入口及模式中尺寸、坐标一致。 |
| `stimulus-configuration`、`stimulus-configuration-figma-tacs`、`numeric-corners` | 范式卡片悬停／按下、关闭和禁用的通道开关、数字输入从聚焦到禁用的描边和读数、参数告警和成功徽标。 |
| `experiment-run`、`start-experiment-history` | 运行页各阶段、表格选中后悬停、复选框、紧凑按钮、历史筛选与分页，补看滚动条悬停及按下。 |
| `device-connection`、`device-connection-extra-large`、`simulation-generator` | 整页背景、小窗口和较大字号，以及设备状态标签、模拟窗口输入及确认按钮。 |
| `envelope`、`envelope-interactions`、`picture-naming`、`tolerance` | 禁用下拉和数字控件、训练动作按钮、指标板、干扰开关和耐受度信息卡片。关注上述精确颜色断言。 |
| `login`、`home`、`dialog-adorner` | 登录焦点及首页控件，已打开弹窗的遮罩颜色、透明度、关闭过渡和叠层。 |
| `head3d-dialog`、`head3d-dialog-interactive`，以及 `electrode-configuration-3d`、`electrode-configuration-shared-3d`、`electrode-configuration-role-labels-3d` | 该项目的 3D 验收需要 Windows WebView2，macOS 跳过。在 Windows 验证原生渲染、遮罩、点位颜色和极性标签。保留同平台的前后图，原生叠层用整窗截图。 |

实际应用固定请求浅色，前后对比以浅色可见结果为准。另确认 Dark 色板仍能解析同一主强调色引用。视觉场景入口与细分后缀以宿主代码和说明为据。[场景入口](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform.VisualTests/Program.cs:14>) · [视觉验收说明](</Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform.VisualTests/README.md:103>)

## 8. 待确认和未执行的验证

- 02 与 04 变量集合均已完整读取。颜色对照表中标记「Figma 对应未读到」的项目，缺少同用途变量或已确认画布证据，不能由此断言整个图稿没有该色。
- 需确认 C 项的用途范围，尤其是通用浅底与禁用前景、刺激开关的关与禁用、禁用数字框、页签复用，以及页面和紧凑按钮的底色。遮罩 60% 和 45% 的差异、电极 44 和 40 的差异属于独立尺寸取舍。
- 源码断言和引用已静态核对。测试运行、前后截图和原生 3D 验证均留待批准实际变更后执行。

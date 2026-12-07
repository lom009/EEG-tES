# 设计一致性排查 · A 组实验配置页面

以 2026-12-03 当前工作区为准。对照《设计一致性排查基准清单》§1、§2.1–2.4、§2.6 和 §4，追踪页面局部属性、样式作用域、类型主题、模板部件和状态绑定。行号指本次排查的源码位置。同一问题在同一文件中的重复实例合并为一条。严重程度按当前视觉影响判定，**高**表示明显视觉缺陷或可能引起操作判断偏差，**中**表示影响视觉一致性，**低**表示资源复用或维护问题。 [设计一致性排查基准清单](设计一致性排查-基准清单.md)

## 汇总

共 **62 条**，高 **4**、中 **23**、低 **35**。

| 范围 | 高 | 中 | 低 | 合计 |
| --- | ---: | ---: | ---: | ---: |
| 新建实验页 | 0 | 3 | 4 | 7 |
| 刺激方案配置页 | 1 | 2 | 0 | 3 |
| 电极配置页 | 0 | 2 | 3 | 5 |
| 物理通道映射页 | 3 | 1 | 2 | 6 |
| 包络刺激页 | 0 | 6 | 6 | 12 |
| 页面专属控件与样式 | 0 | 9 | 20 | 29 |

优先处理多靶点电流分配错误仍呈成功绿、物理通道映射保存失败仍呈成功绿、重复通道禁用保存时按钮仍像可用，以及二维头模跨页缩放和位置偏移。

共扫描 19 个范围内的 AXAML 文件，发现 **20 处十六进制颜色属性**和 **0 处数字字面量 `FontSize`**。AXAML 的颜色白名单允许这些存量出现，清单按视觉和资源一致性记录。专属 C# 绘图中的固定字号与内嵌 3D 样式的固定字号单列。原生窗口和字体缩放的实际显示效果未做逐状态实测。 [颜色与字号规则](页面开发规范.md#2-机器强制规则)

## 页面

### [StartExperimentPageView.axaml](../EGGtCSPlatform/Views/Pages/StartExperimentPageView.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 69、117、246、335、366、379、463、515、527 行 | 模式选中反白、表单面板、候选浮层及相关次按钮直接使用命名色 `White`。 | §1 `ProductSurface` `#FFFFFF`。白色表面及反白前景可使用同一已登记画刷。 | 低 |
| 182、293、415 行 | 实验摘要、被试信息和导入参数包三块并列容器各自写 `CornerRadius="6"`。 | §1 `ProductControlRadius=6`。§2.4 的刺激配置区块也是圆角 6，三处可引用该几何令牌。 | 低 |
| 227–233 行 | 实验日期已复用 `DateSelectionPicker`，实例再次写死高度 40，固定了与当前默认值相同的尺寸。 | §2.3 `DateSelectionPicker` 默认高 40、圆角 4、`ProductFormBorder` 描边 1。高度可随主题继承。 | 低 |
| 357–370 行 | 被试 ID 候选浮层的 `BoxShadow="0 4 10 #30000000"` 在页面内自定义，与普通选择浮层阴影规格分离。 | §1、§2.2 `ProductComboPopupShadow` 为 `0 2 12 0 #1A000000`，适合该附着在字段下方的普通选项浮层。 | 中 |
| 442 行 | 导入实验参数包的虚线轮廓硬编码 `#D7E2F2`。 | §1 `ProductBorder` `#DCE5F1` 对应普通容器描边。虚线属性独立保留。 | 低 |
| 460–468、524–535 行 | 「选择文件」和「导入另一个」调用同一个 `ImportPackageCommand`，在空状态和已导入状态分别使用 40 高、圆角 6 和 32 高、圆角 4，两处又各写白底与描边。 | §2.1 `Button.outline` 提供白底、品牌描边及文字和交互态。同一上传操作两态适用同一套按钮几何。使用现成紧凑规格时，§1 的 `ProductControlRadius=6` 可覆盖默认圆角 4。 | 中 |
| 542–567 行 | 主流程入口用透明基底 `ExperimentButtonTheme` 手工拼主色填充、32 高、圆角 6、白字。该主题只有悬停透明度，异步命令禁用时仍呈主色，也没有专门的按下色。 | §2.1 `Button.active` 的填充四态，或 §2.4 同流程 `ElectrodePrimaryButtonTheme` 的 32 高、圆角 6、主色底与反白。对应 `ProductPrimary`、`ProductPrimaryHover`、`ProductPrimaryPressed`、`ProductDisabled` 和 `ProductSurface`。 | 中 |

### [StimulusConfigurationPageView.axaml](../EGGtCSPlatform/Views/Pages/StimulusConfigurationPageView.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 131–155 行 | 「进入电极配置与检测」在 `StimulusFlatButtonTheme` 上写死 32 高、圆角 6、常态主色与 `White`。该平面主题没有悬停、按下与禁用配色，主流程相邻页面已有具备这些状态的主按钮。 | §2.4 `ElectrodePrimaryButtonTheme` 提供 `ProductRoleButtonHeight=32`、圆角 6、主色、反白及交互态。`ProductControlRadius=6` 和 `ProductSurface=#FFFFFF` 均在 §1。 | 中 |
| 193、196 行 | 「峰值电流」编辑器给 `ActiveTrackBrush` 设置页面本地值 `ProductPrimary`，优先级高于组件的 `^:allocated` Setter。`IsAllocated` 为真时，状态徽标可变绿，滑轨仍停留在主色。 | §2.4 复用 `StimulusParameterEditor` 与 `StimulusSliderTheme`。由组件主题控制常态 `ProductPrimary` `#3941B6` 及已分配态 `ProductExcellent` `#38A169`，见 `StimulusParameterEditor.axaml` 100–105、140–142 行。 | 中 |
| 249 行 | 多靶点卡给 `StimulationChannelAllocationEditor` 只传 `BalanceText`。该文本会显示电流不平衡或分配量不足，组件缺少 `HasError` 时仍使用绿色徽标。254 行的单组实例会传错误状态。 | §2.4 的分配容器应启用错误分支，按靶点有效性切换 `ProductFeedbackErrorSurface` `#FDE8E8` 和 `ProductFeedbackError` `#E91919`。可核对组件模板 40–64、99–104 行及 `StimulusConfigurationModels.cs` 427–455 行。 | 高 |

### [ElectrodeConfigurationPageView.axaml](../EGGtCSPlatform/Views/Pages/ElectrodeConfigurationPageView.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 27–38 行 | 同一头模工具栏中，「重置视角」复用电极次按钮主题，翻转朝向另写 `#BFFFFFFF`、胶囊圆角 15 与内边距 `14,0`。 | §2.4 `ElectrodeSmallButtonTheme` 高 30、圆角 6、内边距 `10,0`、浅底描边。如需保留翻转按钮的半透明表面，§1 有 `ProductSurfaceTranslucent` `#80FFFFFF`，现有 75% 与该资源的 50% 有差异。 | 中 |
| 54–61 行 | 支持刺激点位的提示文字写死 `#FF543D`。颜色落在错误或警示色域，但绑定文案是支持范围和点位清单。 | §1 已登记提示文字 `ProductElectrodeInstructionText` `#8190A8` 和该提示底色 `ProductDeviceWarningSurface` `#FFE7E3`。基准没有登记该橙红前景的同语义键。 | 中 |
| 106 行 | 分栏拖动柄常态是硬编码 `#D1D5DB`，悬停和按下已引用主题色。 | §1 `ProductBorder` `#DCE5F1` 对应常态边界，`ProductPrimary` 与 `ProductPrimaryPressed` 覆盖现有交互态。 | 低 |
| 208–214 行 | 刺激角色组卡片使用硬编码描边 `#E0E7F2`，与相同电极组件所用的 `ProductBorder` 不同。 | §1 `ProductBorder` `#DCE5F1`。§2.4 角色按钮在 `ElectrodeThemes.axaml` 51–54 行已采用相同的描边语义。 | 低 |
| 367、399 行 | 两种模式的「清除」都引用了阻抗等级色 `ProductBad`。它与错误反馈当前同色，令牌语义仍不同。 | §1、§4 `ProductFeedbackError` `#E91919` 对应清除等危险反馈，`ProductBad` `#E91919` 对应阻抗不良。 | 低 |

### [PhysicalChannelMappingPageView.axaml](../EGGtCSPlatform/Views/Pages/PhysicalChannelMappingPageView.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 14–36 行 | 页面复用二维头模与点位坐标，宿主却使用 `2*,24,*` 分栏，把头模放到标题下并设上距 `-20`。采集页是 `*,5,400`，头模右距 125，外壳还会对映射页额外补 44 顶距。`Viewbox` 根据宿主尺寸等比缩放，同一窗口下两页的点位屏幕坐标和头模尺度没有共同约束。 | §2.4 共用 851×782 画布和 `ElectrodeHeadMapLayout`。两页 ViewModel 都调用 `GetPointOrigin`。按项目的采集页基线复用宿主可用矩形。见 `ElectrodeConfigurationPageView.axaml` 21–22、75–85 行、`ElectrodeHeadMap.axaml` 10–11 行及 `PageContentMarginConverter.cs` 11–14 行。 | 高 |
| 15、40、88 行 | 两张并列白卡和列表背景用 `White`，两张卡片分别写死圆角 12。 | §1 `ProductSurface` `#FFFFFF`、`ProductCardRadius=12`。 | 低 |
| 57–66 行 | 「保存映射」手写品牌底与白字，页面本地值覆盖默认类型主题对前景和背景的交互 Setter。检测到重复通道时 `SaveCommand.CanExecute` 为假，按钮主色底和白字仍与常态相同。 | §2.1 `Button.active` 提供 `ProductPrimary`、`ProductPrimaryHover`、`ProductPrimaryPressed`、`ProductDisabled` 四态。紧凑主操作可对照 §2.4 高 32、圆角 6 的 `ElectrodePrimaryButtonTheme`。重复时禁用见 `PhysicalChannelMappingPageViewModel.cs` 118、137–150、182–189 行。 | 高 |
| 69、109 行 | 说明容器和映射列表行分别重复常量圆角 6。 | §1 `ProductControlRadius=6`，适用于这里以 6 为标准的紧凑容器。 | 低 |
| 71–82 行 | `StatusText` 一律显示为硬编码绿色 `#2FA56A`，其中包含加载配置非法、保存失败和保存成功。`ValidationText` 又让重复通道阻塞消息沿用普通说明色。 | §1 `ProductExcellent` `#38A169` 表示成功，`ProductFeedbackError` `#E91919` 表示保存失败或阻塞校验，普通通道范围说明仍用次要文字颜色。对应分支见 `PhysicalChannelMappingPageViewModel.cs` 100–102、145–153、207–215 行。 | 高 |
| 93–109 行 | 局部样式将选中行设成浅底品牌字，且内部不透明卡面覆盖了容器的大部分悬停和选中底色，右侧映射项的主体缺少清晰的背景变化。 | §2.2 `ListBoxItem` 常态透明、悬停 `ProductPrimarySurface`、选中 `ProductPrimary` 配 `ProductSurface`。若继续使用行卡模板，状态底色需应用到实际可见的卡面。 | 中 |

### [EnvelopeStimulationPageView.axaml](../EGGtCSPlatform/Views/Pages/EnvelopeStimulationPageView.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 89、146、184 行 | 波形上区和时间轴使用 `White`，刺激预览区的次级表面直接写 `#F8FAFD`。3 区相邻，表面颜色均有可用的语义资源。 | §1 `ProductSurface` `#FFFFFF` 与 `ProductSurfaceSubtle` `#F8FAFC`。保留语音图与刺激图的层次。 | 低 |
| 101、116、128、152–153 行 | 两个堆叠波形的网格刷来源不同，语音网格继承 `WaveformPlotSurface.cs` 240 行的硬编码默认值 `#DCE6F4`，刺激图显式传入边框资源。原声与包络的曲线色又在页面写死 `#78C5FB`、`#FF704D`。 | 同一图表的普通网格可复用当前刺激图区的 §1 `ProductStimulusInputBorder` `#E2E8F2`。基准无原声或语音包络曲线色键，曲线色需分别保留其语义，不能用品牌或阻抗色按近似值代替。 | 中 |
| 214–216 行 | 波形外框写死 `#DCE5F4`、圆角 12。相同图表内部的两道边线已经取图表主题画刷。 | §1 `ProductTrainingChartBorder` `#E6EBF4` 对应图表边线，`ProductCardRadius=12` 对应外框几何。 | 低 |
| 223–228 行 | 固定橙底橙字状态徽标同时显示正常引导、播放、错误和完成。在一轮完成时，相同文案又以绿色显示在页脚。 | §1 `ProductTrainingAttention` `#FD5B38` 与其浅底用于提醒。完成可沿用 `ProductExcellent` `#38A169` 或 `ProductFeedbackSuccessSurface` `#EBF6EF`，错误沿用 `ProductFeedbackError` `#E91919` 和错误浅底。状态来源见 `EnvelopeStimulationPageViewModel.cs` 717–738 行。 | 中 |
| 233、239、245、251、374 行 | 四个计数块手写 `ProductStimulusTile` 底和内边距 10，外角为 0。同页刺激方案摘要的同类次级表面已使用 `Border.soft`。 | §2.6 `Border.soft` 是 `ProductStimulusTile` `#FAFBFC` 底、圆角 6、内边距 14。横排计数块如需保持紧凑，可沿用共享外观并保留内边距变体。 | 中 |
| 268、270 行 | 单词评分卡面白底用 `White`，细边线直接写 `#E3E7F3`。评分结果的有色上边另由绑定覆盖。 | §1 白色卡面使用 `ProductSurface` `#FFFFFF`，常态细边线可沿用训练面板的 `ProductTrainingPanelBorder` `#DFE6F3`。 | 低 |
| 36、370 行 | 两张主卡都使用 `card`。左卡继承 24 内边距，右卡本地覆写为 `16,20,16,20`，相同外观母件的内容离边距离发生变化。 | §2.6 `Border.card` 默认内边距 24、圆角 8、`ProductCardShadow`。当前页面作用域没有右侧紧凑卡的独立样式。 | 中 |
| 397 行 | 「训练设置」上方分隔线填充直接写 `#D8DFEA`。 | §1 `ProductPanelDivider` `#E8EDF4` 对应面板分隔。 | 低 |
| 459、465、484、502、512–513 行 | 六个已复用 `StimulusNumericInput` 的实例各自硬编码 `Height=32` 和 `CornerRadius=6`。主题通过 `TemplateBinding` 使用实例几何，这些常量实际生效。 | §1 `ProductStimulusNumericHeight=32`、`ProductControlRadius=6`。§2.4 允许调用方指定几何，`8,0` 是本页紧凑内边距，与基准中另一变体 `ProductStimulusNumericPadding=8,4` 分属不同用法。 | 低 |
| 549 行 | 本轮完成说明使用自定义绿 `#31A46A`，本页正确计数与开训按钮均已使用业务成功色。 | §1 `ProductExcellent` `#38A169`，与页内同语义反馈一致。 | 低 |
| 552–553 行 | 「再来一次训练」手写绿色 `#32A269`、`White` 和圆角 6，同页的开训动作已复用 `start`。局部颜色也会覆盖通用颜色状态。 | §2.6 `Button.start` 用 `ProductExcellent` `#38A169`、反白及无边框。保留紧凑圆角 6 时可引用 §1 `ProductControlRadius`。 | 中 |
| 531–538、550–551 行 | 同一个「重播」动作在运行中使用 `speech-action` 图标模板，结束态换成无图标普通禁用按钮，按钮圆角从 6 回到 5，禁用表现也从专用灰底变成普通透明度。 | §2.6 `Button.speech-action` 采用圆角 6、20×20 图标、图文间距 8、禁用底 `ProductStimulusDisabledText` `#ACB7C8`。 | 中 |

## 页面专属控件与样式

### [SpeechRirSettingsView.axaml](../EGGtCSPlatform/Views/Pages/SpeechRirSettingsView.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 9–11、15–17、21–23、25–27、33 行 | 13 个 RIR 数值字段的高度 32、圆角 6 重复为实例字面量。 | §1 `ProductStimulusNumericHeight=32`、`ProductControlRadius=6`。继续使用 §2.4 `StimulusNumericInput`，保留三列输入和单列输入的局部内边距差。 | 低 |

### [StimulusModeItem.axaml](../EGGtCSPlatform/Controls/StimulusModeItem.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 26、51 行 | 自定义范式导航卡直接写圆角 6 和选中白色描边。 | §1 `ProductControlRadius=6`、`ProductSurface` `#FFFFFF`。保持 §2.4 `StimulusModeItem` 的专用模板及半透明选中底。 | 低 |

### [StimulusOptionItemTheme.axaml](../EGGtCSPlatform/Controls/StimulusOptionItemTheme.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 14、45、58 行 | 分段项常态底和选中文字使用 `White`，单项状态四角写死 6。在组两端的非对称圆角已有单独 Setter。 | §1 `ProductSurface` `#FFFFFF`、`ProductControlRadius=6`。§2.4 保留分段组两端的非对称几何。 | 低 |

### [StimulusSectionCard.axaml](../EGGtCSPlatform/Controls/StimulusSectionCard.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 21 行 | 刺激方案各配置卡共用同一模板，模板内部的 6 圆角仍写成常量。 | §2.4 卡片圆角 6，已有 §1 `ProductControlRadius=6` 可引用。标题仍用 `FontSize16`、SemiBold、`ProductText`。 | 低 |

### [StimulusParameterEditor.axaml](../EGGtCSPlatform/Controls/StimulusParameterEditor.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 119–125 行 | 数值输入的宽、高、内边距均用令牌，圆角仍为常量 6。 | §1 并用 `ProductControlRadius=6`、`ProductStimulusNumericWidth=72`、`ProductStimulusNumericHeight=32`、`ProductStimulusNumericPadding=8,4`。 | 低 |

### [StimulusParameterEditor.cs](../EGGtCSPlatform/Controls/StimulusParameterEditor.cs)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 71–80 行 | 刺激滑轨两端的默认画刷复制了 `#3941B6` 和 `#E2E8F2`。参数模板通过 `TemplateBinding` 把这两个属性转发到实际滑轨。 | §1 `ProductPrimary` `#3941B6`、`ProductStimulusInputBorder` `#E2E8F2`。默认值可从命名主题提供，已分配态取 `ProductExcellent`。 | 低 |

### [StimulationChannelAllocationItem.axaml](../EGGtCSPlatform/Controls/StimulationChannelAllocationItem.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 43–50 行 | 分配行的电流输入复用了数字输入控件及高、内边距令牌，圆角仍复制为 6。 | §1 `ProductControlRadius=6`，与该控件使用的 `ProductStimulusNumericHeight=32` 一起引用。 | 低 |

### [ElectrodeThemes.axaml](../EGGtCSPlatform/Controls/ElectrodeThemes.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 7、146 行 | 模式页签和电极主按钮重复写圆角 6，同字典的角色按钮及小按钮已使用令牌。 | §1 `ProductControlRadius=6`。§2.4 两个主题的高度仍分别是 40 和 32。 | 低 |
| 32 行 | 选中页签阴影内联 `0 4 4 0 #400018CC`，和产品品牌阴影没有共享来源。 | §1 `ProductPrimaryPanelShadow` `0 4 10 0 #333941B6` 是现有品牌阴影对照。基准无同几何的页签阴影，若保留原深度可抽出专用令牌。 | 低 |

### [ImpedanceActionButtonTheme.axaml](../EGGtCSPlatform/Controls/ImpedanceActionButtonTheme.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 12 行 | 阻抗检测按钮常态背景直接使用 `White`。 | §1 `ProductSurface` `#FFFFFF`。§2.4 该按钮有专用的 34 高和圆角 7。 | 低 |

### [ImpedanceStatusList.axaml](../EGGtCSPlatform/Controls/ImpedanceStatusList.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 24 行 | 「刺激通道映射与阻抗」和「采集阻抗状态」标题用硬编码 `#1E2633`，同侧并列的「点位映射」用 `ProductText`。两者恰好均为 18 Bold。 | §1 `ProductText` `#232B38`、§2.4 阻抗列表标题 18 Bold。同级标题统一前景即可。 | 低 |
| 38、143–159 行 | 「检测中」和「未通过」同用阻抗不良红色状态点和标签。正在检测时，同一行将「停止」操作也画成危险色。 | §1、§4 `ProductBad` `#E91919` 对应不良结果。进行中可使用 §2.1 的信息强调 `ProductPrimary` `#3941B6`，停止操作保留危险色。 | 中 |
| 130、153 行 | 校验提示独立写圆角 6，检测中的停止按钮又内联一款浅红底 `#FFF8F7`。模板已有主题危险浅底。 | §1 `ProductControlRadius=6`，及同文件校验区域使用的 `ProductDangerSurface` `#FFF1F0`。若停止操作要保留更浅的颜色，基准未列出 `#FFF8F7` 对应的专用键。 | 低 |

### [ImpedanceStatusItem.axaml](../EGGtCSPlatform/Controls/ImpedanceStatusItem.axaml)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 21–22 行 | 阻抗列表卡行手写 `4 4 10 0 #1A2B4166` 阴影和圆角 12。 | §1 `ProductCardRadius=12` 可直接复用。通用 `ProductCardShadow` 为 `0 4 12 0 #336885B3`，浅行卡阴影没有同值令牌。 | 低 |
| 25、128–155 行 | 未检测质量点用硬编码 `#C6CDDA`，五级已检测状态都使用共享语义色。 | §1 已有 `ProductDisabled` `#AEB9CC` 和 `ProductControlDisabledText` `#C0C4CC` 供禁用使用。未检测是独立语义，基准未列出同值键，可保留现有中性灰并补专用令牌。 | 低 |
| 42–65 行 | 紧凑刺激通道选择器写 `Height=26`、圆角 13，未改类型主题的 `MinHeight=32`。当前类名 `stimulation-channel` 也不会触发已有的 `logical-channel` 模板部件规则。 | §2.2 默认 `ComboBox` 最小高 32、圆角 4。这里实例的圆角覆盖实际为 13，高度仍受 32 的下限约束。`ComboBox.logical-channel` 已提供 `10,0,2,0` 内容内边距及 10 号箭头，见 `ComboBox.axaml` 42–56、221–231 行。 | 中 |
| 51–53、118–120 行 | 冲突态给选择器设置红色边框刷，实际边框厚度一直是 0，只有下方提示徽标能呈现错误色。 | §2.2 `ComboBox` 默认 1 像素描边，`Border#Background` 通过模板绑定接收厚度和颜色。启用冲突描边时可配 §1 `ProductFeedbackError` `#E91919`，保留 §2.4 的通道冲突提示。 | 中 |

### [ElectrodeHead3D.cs](../EGGtCSPlatform/Controls/ElectrodeHead3D.cs)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 69–70 行 | 3D 头模加载动画与提示用两份硬编码 `#4148C5`。 | §1 `ProductPrimary` `#3941B6` 是加载反馈的品牌强调色对照，加载控件和文字可共用该画刷。 | 低 |
| 155–163 行 | 传入网页坐标层的点位前景和五级状态色来自模型中复制的十六进制值，默认色又在此处写死 `#F8FBFF`。2D 的主题状态色可随产品画刷更新，3D 状态色会留在旧值。 | §1、§2.4 已分配底为 `ProductElectrodeSelectedSurface` `#E9EBFF`，点位默认渐变是 `ProductColorPointTop` `#EBEBFD` 到 `ProductColorPointBottom` `#F7F7FF`，五级色复用 `ProductExcellent` / `ProductGood` / `ProductMedium` / `ProductPoor` / `ProductBad`。由宿主传入匹配资源，模型色值见 `ElectrodeConfigurationModels.cs` 423–438 行。 | 低 |

### [WebAssets/Head3D/style.css](../EGGtCSPlatform/WebAssets/Head3D/style.css)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 18、32–34 行 | 内嵌 3D 点位使用固定 CSS 字号，普通点 14，双角色上 11 下 10。2D 双角色上下均由 `FontSize11` 提供，3D 下半额外缩小一档，且不能接收动态字号。 | §1、§2.4 普通点 `ProductPointFontSize=14`，多行或刺激单标签 `ProductPointMultilineFontSize=12`，双角色 2D 实际使用 `FontSize11=11`（`ElectrodePoint.axaml` 57–66、86–87 行）。网页可接收宿主提供的样式值。 | 中 |
| 35–36 行 | 共用电极的分隔线直接写 `white` 和 `#475569`。后一项与 2D 分隔线是同一个色值。 | §1 `ProductSurface` `#FFFFFF`、`ProductDividerStrong` `#475569`，对应 `ElectrodePoint.axaml` 68–69 行。 | 低 |

### [WebAssets/Head3D/scene-source.js](../EGGtCSPlatform/WebAssets/Head3D/scene-source.js)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 127、132 行 | 3D 标签焦点轮廓内联 `#4148c5`，默认文字兜底又复制一份 `#232B38`。页面实际载入由该源码打包的 `scene.js`。 | §1 `ProductPrimary` `#3941B6` 及 `ProductText` `#232B38`，可由宿主传给网页使用。 | 低 |

### [SpeechRirPreviewControl.cs](../EGGtCSPlatform/Controls/SpeechRirPreviewControl.cs)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 24、29、31、53–54 行 | RIR 预览图的白底、灰色边框与零线、三种业务标记均使用框架命名画刷。 | §1 图表底 `ProductSurface` `#FFFFFF`，图框 `ProductTrainingChartBorder` `#E6EBF4`，次级图表线可对照 `ProductTrainingChartAxis` `#A9BAD4`。基准没有 RIR 生效曲线、直达声或分界线的专用色键，三色需各自对应页面图例。 | 低 |

### [SpeechStimulusPreviewControl.cs](../EGGtCSPlatform/Controls/SpeechStimulusPreviewControl.cs)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 88–94、130–140 行 | 刺激预览轴和数据曲线写死 `#9AAAC2`、`#A6A0FF`、`#9536F3`；组件自带网格笔又复制 `#E2E8F2`，本页实例的可见网格已由外层控件提供。 | §1 刻度轴用 `ProductTrainingChartAxis` `#A9BAD4`，该网格值对应 `ProductStimulusInputBorder` `#E2E8F2`。基准没有预览波形与包络线颜色键，`ProductAnode` 的同色只对应电极角色。 | 中 |
| 194–201 行 | 绘图内的电流刻度字号固定 11，随应用字号预设更新的只有外围 AXAML 文字。 | §1 `FontSize11=11`。可在控件属性上绑定动态资源，再传给 `FormattedText`。 | 中 |

### [SpeechTrainingTimeAxis.cs](../EGGtCSPlatform/Controls/SpeechTrainingTimeAxis.cs)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 22、64 行 | 共用时间轴硬编码 `#7288AB`，语音振幅轴硬编码 `#A9BAD4`，同图的轴名文字已经走图表轴资源。 | §1 `ProductTrainingChartAxis` `#A9BAD4`。基准未定义时间轴单独的强调色。 | 中 |
| 34–40、76–82 行 | 时间轴和振幅轴的刻度数字在 `FormattedText` 中分别固定 11 和 10，随字号预设改变时不能跟随周围文字缩放。 | §1 `FontSize11=11`、`FontSize10=10`。两轴可保留各自默认字号档并接收动态资源。 | 中 |

### [SpeechTrainingPlayhead.cs](../EGGtCSPlatform/Controls/SpeechTrainingPlayhead.cs)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 25、55 行 | 播放光标的合成渲染和回退画笔分别硬编码 `#2563EB`。 | §1 有交互强调 `ProductPrimary` `#3941B6`，无语音播放光标的同色键。可用一个语义颜色来源供两种渲染路径。 | 低 |

### [EnvelopeStimulationPageViewModel.cs](../EGGtCSPlatform/ViewModels/Pages/EnvelopeStimulationPageViewModel.cs)

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| 1134–1142 行 | 包络页单词卡的 `Accent` 和两个评分按钮前景由 ViewModel 返回颜色字符串。评分错误使用 `#E53E3E`，同页错误计数用产品错误红。正确、次要文字又重复了两种现有资源色。 | §1 已有 `ProductExcellent` `#38A169`、`ProductFeedbackError` `#E91919`、`ProductTextMuted` `#6B7D99`，可由视图按评分状态选择。未评分描边 `#A9BAD4` 与图表轴同色，基准未列出同语义的专用键。 | 中 |

## 核对范围与已确认的主题差异

- 五个入口均已核对。专属子视图含 `ToleranceHistoryView` 和 `SpeechRirSettingsView`。耐受记录实际沿用 `HistoryDatePickerTheme`、`HistoryComboBoxTheme`、`HistoryStyles` 和 `HistoryPagination`，该子视图没有独立发现。启动页历史日期输入的内层圆角 4 与其他历史下拉的圆角 6 分别符合各自命名主题。 [耐受记录子视图](../EGGtCSPlatform/Views/Pages/ToleranceHistoryView.axaml) · [基准 §2.3](设计一致性排查-基准清单.md#23-历史记录和日期)
- 另核对了这五页的 `.axaml.cs`、子视图 `.axaml.cs`，以及 `AnimatedExpander`、`StimulusOptionSelector`、`StimulationChannelAllocationEditor`、`ImpedanceLegend`、`SpeechScoreButtonsPanel`、`SpeechWaveformCache`、`SpeechWaveformReveal` 等专属依赖。跨页面共享的 `ExperimentInputStyles`、`HistoryStyles`、`SpeechTrainingStyles`、`ComboBox`、`ElectrodeHeadMap`、`ElectrodePoint`、`WaveformPlotSurface` 和 `StimulusWaveformControl` 用于追踪实际值，清单只记录其在 A 组实例中的具体影响。
- 实验新建的被试 ID 和备注输入由 `TextBox.experiment-input` 覆盖为圆角 0。类型主题原本从 Fluent 继承圆角 3。物理映射的普通下拉继承 `ComboBox` 圆角 4，包络页和 RIR 子视图的 `ComboBox.speech-field` 实际圆角 6，阻抗紧凑选择器则有专门的实例尺寸。上述主题的有意差别按各自用途判断。 [基准 §2.2](设计一致性排查-基准清单.md#22-输入选择及其部件) · [默认控件几何核查](页面开发规范依据/default-geometry.md)
- 刺激方案页「参数设置」的 `ProductStimulusParameterBorder` 已在基准登记。其他 `StimulusSectionCard` 沿用 `ProductStimulusBorder`，各卡标题规格均为 16 SemiBold。电极侧栏的单模式页头为 16 Medium，「点位映射」与阻抗列表区块标题为 18 Bold，分别按所在层级核对。运行页的 18 SemiBold 和 13 Medium 分属监控与结果详情，标准限于各自区块。 [基准 §2.4](设计一致性排查-基准清单.md#24-刺激配置电极和阻抗) · [基准 §3](设计一致性排查-基准清单.md#3-experimentrunpageview-局部样式)
- 3D 的模型材质、灯光、隐藏 HTML 工具条和静态 SVG 作为绘图资产或渲染细节处理。内嵌网页的可见点位样式、加载反馈和由桌面主题分叉的颜色已核对。 [3D 资源说明](../EGGtCSPlatform/WebAssets/Head3D/README.md)

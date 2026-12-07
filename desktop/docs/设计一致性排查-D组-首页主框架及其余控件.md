# 设计一致性排查 D 组 · 首页、主框架及其余控件

以 2026-12-03 当前工作区和[设计一致性排查基准清单](设计一致性排查-基准清单.md)为准。§1 用于核对共享资源，§2 用于核对控件用途和实际默认值。按生效的主题、页面覆盖和设计预览逐项核对。缺少同义资源时记录现值。高表示关键操作的呈现或状态语义受影响，中表示状态、层级或字号行为不一致，低表示资源复用和可维护性偏差。一条记录可包含需要同时处理的多处同类声明。

## 汇总

共记录 **41 条**，高 **0**、中 **7**、低 **34**。最值得先处理的是全局 `Window` 继承字号固定、`CheckBox` 模板截留实例字号，以及 `TextBox` 禁用且只读时的描边。三项都在 Avalonia 12.1.1 Headless 中复核。默认 `TextBox` 圆角实际为 **3**，由 Fluent 的 `ControlCornerRadius` 提供。默认 `ComboBox` 圆角为 **4**，由项目主题明确设置。默认 `Button` 实际为 **4**。三者符合基准收录的当前规格。

已逐名盘点 `Controls/` 的 **82 个 AXAML** 与 **61 个 C# 文件**。实际核对 D 组 **45 个控件 AXAML**、**16 个控件 C#**、**11 个首页、主框架和通用弹窗 AXAML**，并复核两份设备连接视图。D 组检查的生产 AXAML 中，`FontSize` 数字字面量为 **0**。覆盖文件、排除项和实测范围见文末。

## 通用主题与共享控件

### Controls/Button.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L106、116](../EGGtCSPlatform/Controls/Button.axaml#L106) | 普通和 small 圆角填入已有资源同值的 4 和 6。 | §2.1 普通 R4、small R6，分别对应 §1 的 `CornerSm` 和 `ProductControlRadius`。smaller 的 R5 是单独规格。 | 低 |
| [L249–265](../EGGtCSPlatform/Controls/Button.axaml#L249) | outline 的警告、危险、成功悬停共五个底色或边色以十六进制内联。全局 IconButton 对应变体已用资源，还各有一套具体配色。 | §2.1 的 outline 状态有浅色悬停底和状态描边。§1 已提供 `ProductControlErrorSurface` 及各语义的常态和悬停色。在基准中找不到这五个浅色的同值键。 | 低 |

### Controls/ButtonSpinner.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L55、69](../EGGtCSPlatform/Controls/ButtonSpinner.axaml#L55) | 步进器作为独立母件时以字面值定义外框 R6。作为数值框模板部件时，改由外层传入圆角。两个默认定义可独立漂移。 | §2.2 两个母件的默认外框都为 6，可引用 §1 `ProductControlRadius`。保留内层外框的模板转发。 | 低 |

### Controls/CheckBox.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L40、49–57](../EGGtCSPlatform/Controls/CheckBox.axaml#L49) | 常态勾选框把背景写成透明，控件自身声明的白底没有传给可见方框。批量导出的三项复选框位于浅色面板，未选框因此透出底色。 | §2.2 标准是白色系常态、通用描边，模板部件可接收默认 `ProductSurface`（`#FFFFFF`）及调用方的背景值。 | 中 |
| [L83–95](../EGGtCSPlatform/Controls/CheckBox.axaml#L83) | 默认字号只设在内容呈现器内部。Headless 将 CheckBox 实例设为 18，呈现器仍为 14。 | §2.2 基础内容字号是 §1 的动态 `FontSize14`。在控件层提供默认值并由模板转发，供同级标签一起按档位缩放或按场景覆盖。 | 中 |

### Controls/ComboBox.axaml 与 Controls/ComboBoxItem.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [ComboBox.axaml L53、148](../EGGtCSPlatform/Controls/ComboBox.axaml#L53) · [ComboBoxItem.axaml L101–110](../EGGtCSPlatform/Controls/ComboBoxItem.axaml#L101) | 默认触发器、浮层和单项浮层的圆角各自填 4。浮层边沿与首尾项高亮需贴合，分开维护容易失配。 | §2.2 保留触发器、浮层、首尾贴边的 R4，§1 的 `CornerSm` 可承载同值圆角。首尾不对称圆角要保持对应边角。 | 低 |

### Controls/DateSelectionPicker.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L12](../EGGtCSPlatform/Controls/DateSelectionPicker.axaml#L12) | 通用日期输入面写了命名色 `White`。 | §2.3 日期输入面为白底，§1 已有等值 `ProductSurface`（`#FFFFFF`）。 | 低 |
| [L40](../EGGtCSPlatform/Controls/DateSelectionPicker.axaml#L40) | 默认「输入日期」占位硬编码 `#AAB7CC`，同控件的历史筛选主题用共享画刷。 | §2.3 记录了两个日期主题。可参照 [HistoryDatePickerTheme 的日期占位](../EGGtCSPlatform/Controls/HistoryControlThemes.axaml#L276)使用 §1 的 `ProductStimulusDisabledText`（`#ACB7C8`）。基准没有为普通日期占位另列一个同值键。 | 低 |

### Controls/ExperimentInputStyles.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L5、17](../EGGtCSPlatform/Controls/ExperimentInputStyles.axaml#L5) | 通用实验表单输入常态和聚焦模板部件各写了一次 `White`，耐受受试者弹窗也继承这一写法。 | §2.2 这两个状态保留白底，统一引用 §1 的 `ProductSurface`（`#FFFFFF`）。该类的 R0 为独立规格。 | 低 |

### Controls/FormInput.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L31、48](../EGGtCSPlatform/Controls/FormInput.axaml#L31) | 登录账号和密码输入的共享母件把标签色与输入框圆角直接写进模板。 | §2.2 标签为 20 Medium、`#4F607D`，基准无同值语义色键。输入面 R8 有 §1 的等值 `CornerMd`，字号已引用动态资源。 | 低 |

### Controls/HistoryControlThemes.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L100、151–152](../EGGtCSPlatform/Controls/HistoryControlThemes.axaml#L100) | 历史下拉主体与浮层各写 R6，浮层阴影也内联一个专色。 | §2.3 历史下拉主体 R6 可引用 §1 的 `ProductControlRadius`。基准无历史浮层阴影 `0 2 8 0 #1F6885B3` 的同值键，§2.2 的通用浮层阴影是另一规格。 | 低 |
| [L203、220](../EGGtCSPlatform/Controls/HistoryControlThemes.axaml#L203) | 登录、实验和结果共用的历史复选主题，常态边色和半选反白记号直接写颜色。 | §2.3 已记录边色 `#BAC4D3`，基准无同值键。反白标记对应 §1 的 `ProductSurface`（`#FFFFFF`）。 | 低 |

### Controls/HistoryPagination.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L25](../EGGtCSPlatform/Controls/HistoryPagination.axaml#L25) | 当前页码在主色底上使用命名色 `White`。 | §2.3 当前页码为品牌底、白字，反白文字可沿用 §1 `ProductSurface`（`#FFFFFF`）。 | 低 |

### Controls/HistoryStyles.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L12、56](../EGGtCSPlatform/Controls/HistoryStyles.axaml#L12) | 历史操作按钮与搜索框各填一个圆角字面值 6。 | §2.3 两者都为 R6，可共同引用 §1 的 `ProductControlRadius`，分页派生的 R2 另有定义。 | 低 |

### Controls/IconButton.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L127](../EGGtCSPlatform/Controls/IconButton.axaml#L127) | small 变体自行定义 6，普通按钮 small 也维护相同圆角。 | §2.1 两个 small 变体同为 R6，可取 §1 `ProductControlRadius`。当前生产视图未找到直接使用 IconButton 的实例。 | 低 |

### Controls/IndexFeatureCard.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L56、64](../EGGtCSPlatform/Controls/IndexFeatureCard.axaml#L56) | 首页卡母件的阴影层和裁切层分别写 R8。两层需要使用相同的卡面角度。 | §2.1 卡面是 R8，可共用 §1 的 `CornerMd`。 | 低 |
| [L131](../EGGtCSPlatform/Controls/IndexFeatureCard.axaml#L131) | 悬停阴影包含硬编码色。常态阴影和悬停阴影在同一属性上走两种配置方式。 | §2.1 悬停规格为 `0 8 30 0 #596885B3`。§1 只有常态 `ProductCardShadow`，基准未提供同值的悬停键。 | 低 |

### Controls/IndexFeatureCard.cs

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L61–65](../EGGtCSPlatform/Controls/IndexFeatureCard.cs#L61) | 母件的默认说明色在 C# 里从 `#6B7D99` 构造。首页设备未连接卡显式用主题画刷，其余普通说明走这一固定默认值。 | §1 `ProductTextMuted` 是同色同用途。所有次要说明可使用该画刷，同时保留显式传入的连接成功色。 | 低 |

### Controls/Label.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L102](../EGGtCSPlatform/Controls/Label.axaml#L102) | `Label.subtle-hover` 的静止字色为 `#909399`，悬停已引用品牌资源。该类在设计器预览中有实例。 | §2.1 文字状态以语义画刷管理，§1 未提供这个静止色的同值键。基准未给该类指定其他色值。 | 低 |

### Controls/NumericUpDown.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L57、66](../EGGtCSPlatform/Controls/NumericUpDown.axaml#L57) | 默认圆角字面值 6 通过模板传给 ButtonSpinner。该值与被复用部件的默认圆角分开维护。 | §2.2 数值输入与步进器都为 R6，可引用 §1 `ProductControlRadius`（6）。 | 低 |

### Controls/RunModeSelector.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L15–16、64、76](../EGGtCSPlatform/Controls/RunModeSelector.axaml#L15) | 顶栏模式选择的白底、两种选中状态的反白字和外框色都使用颜色字面量。 | §2.5 顶栏模式选择为白底加描边、品牌滑块。白底和反白对应 §1 的 `ProductSurface`。`#D9E5F4` 没有对应的同值键，基准未给描边另定色值。 | 低 |

### Controls/StimulusButtonSpinnerTheme.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L35](../EGGtCSPlatform/Controls/StimulusButtonSpinnerTheme.axaml#L35) | 跨流程的刺激步进器把按钮列左分隔线写为 `#E3E8F0`，基础 ButtonSpinner 用共享分隔线画刷。 | §2.4 要求刺激步进器有左分隔线。§1 的 `ProductControlDivider`（`#E4E7ED`）已用于同作用的通用步进器，基准没有当前刺激专色的同值键。 | 低 |

### Controls/StimulusSliderThumbTheme.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L22–23](../EGGtCSPlatform/Controls/StimulusSliderThumbTheme.axaml#L22) | 刺激滑块内圆写 `White`，小阴影也在模板中直接填色。 | §2.4 内圆白色可引用 §1 `ProductSurface`（`#FFFFFF`）。`0 0 3 0 #26051F48` 在基准中没有同值阴影资源。 | 低 |

### Controls/ToggleButton.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L55](../EGGtCSPlatform/Controls/ToggleButton.axaml#L55) | 默认开关的外边框有自己的圆角字面值 6。 | §2.2 开关外框 R6 可引用 §1 `ProductControlRadius`。 | 低 |

### Controls/TextBox.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L382–389](../EGGtCSPlatform/Controls/TextBox.axaml#L382) | 全局只读样式与禁用主题同时命中模板边框时，只读描边覆盖禁用描边。Headless 测得普通禁用边为 `#E4E7ED`，禁用且只读为 `#DCDFE6`，两者底色相同。 | §2.2 禁用边为 §1 的 `ProductControlDivider`（`#E4E7ED`），只读态单独使用常态边色时应限于启用状态。 | 中 |

### Controls/Window.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L20](../EGGtCSPlatform/Controls/Window.axaml#L20) · [TabItem.axaml L17–49](../EGGtCSPlatform/Controls/TabItem.axaml#L17) | 窗口从 Fluent 取固定默认字号。默认 TabItem 及其纯文本呈现器继承 14。Headless 把 `FontSize14` 调到 18.2 后，窗口和页签仍为 14，同一窗口里的默认 Button 和 RadioButton 已增至 18.2。模拟生成器使用这一默认页签主题。 | §2.1 记录 Fluent 基准 14，§1 提供同档动态 `FontSize14`，标准档仍是 14。需要随应用字号缩放的默认文本应取同档资源。 | 中 |

## 首页、顶栏及关联弹窗

### Views/Pages/IndexView.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L17、187](../EGGtCSPlatform/Views/Pages/IndexView.axaml#L17) | 背景图下的兜底色 `#F4F6FC` 和页脚英文标语色 `#B6C2D3` 都写在页面上。 | §1 有共享设置底、文字和元数据色，未列首页这两个角色的同值键。保持首页背景图及现有色值须为现值建立语义引用。 | 低 |
| [L37–63](../EGGtCSPlatform/Views/Pages/IndexView.axaml#L37) · [BasicView.axaml L184–211](../EGGtCSPlatform/Views/BasicView.axaml#L184) | 同一 TA 头像在首页与主框架各写一套，主圆在 34 宽容器内分别靠左、靠右，状态点都在右下，两个页面的相对偏移相差 2。两处还分别手写头像白字与白描边。 | §1 头像已有共用 `ProductPrimary`、`ProductExcellent` 和动态 `FontSize13`，白字和白描边可统一为 `ProductSurface`。基准未指定头像对齐方向，应让两处使用同一头像布局。 | 低 |

### Views/BasicView.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L237、288](../EGGtCSPlatform/Views/BasicView.axaml#L237) | 返回和状态徽标都用了半透明共用底色，两处描边却各自写白色。 | §2.6 外壳使用共享表面色。§1 对应背景是 `ProductSurfaceTranslucent`（`#80FFFFFF`），纯白描边可取 `ProductSurface`（`#FFFFFF`）。两类元素的独立几何无统一值。 | 低 |

### ValueConverters/BatteryPercentToBrushConverter.cs

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L10–13、18–21](../EGGtCSPlatform/ValueConverters/BatteryPercentToBrushConverter.cs#L10) · [BasicView.axaml L87–117](../EGGtCSPlatform/Views/BasicView.axaml#L87) | 电池图标、边线和百分比共用一个转换器，四种状态色均由 C# 硬编码。 | §1 的 `AmberAccent` 和 `RedAccent` 与告警和低电量色同值。正常态的 `#2F86FF` 在基准中属于点位选择和良好阻抗语义，未知态 `#A6B1C0` 无同值键。基准没有电池专用色表，可抽出电池语义资源保留现色。 | 低 |

### Views/ConfirmDialogView.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L22、58、113、123](../EGGtCSPlatform/Views/ConfirmDialogView.axaml#L22) | 主按钮白字、次按钮和弹窗白底使用 `White`。关闭按钮悬停另写 `#F1F3F7`。 | §1 的 `ProductSurface` 可承担白字和白底。关闭按钮的 `#F1F3F7` 无同值键，基准未规定普通弹窗关闭按钮的其他悬停色。 | 低 |

### Views/BatchExportDialogView.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L45–54、118–122](../EGGtCSPlatform/Views/BatchExportDialogView.axaml#L45) | 「取消」使用本地尺寸和白底。Headless 确认模板能呈现文字，悬停及按下时底色均保持白色。 | §2.1 普通 Button 母件提供白底、浅品牌悬停底和深品牌按下底。次操作可以沿用母件的反馈并保留弹窗几何。 | 中 |
| [L15–43](../EGGtCSPlatform/Views/BatchExportDialogView.axaml#L15) | 「选择目录并导出」独立重写主按钮。Headless 确认按下时底色仍是悬停色 `#4C54C7`，禁用使用整钮透明度。 | §2.1 `Button.active` 的交互资源为 `ProductPrimary`、`ProductPrimaryHover`、`ProductPrimaryPressed` 和 `ProductDisabled`。本地模板的 34 高可以作为弹窗几何覆盖。 | 中 |
| [L19、50、62](../EGGtCSPlatform/Views/BatchExportDialogView.axaml#L19) | 主按钮的白字、次按钮的白底与弹窗的白色表面均为命名色。 | §1 同值共用画刷是 `ProductSurface`（`#FFFFFF`）。 | 低 |

### Views/BatchDeleteResultDialogView.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L94–104](../EGGtCSPlatform/Views/BatchDeleteResultDialogView.axaml#L94) · [BatchExportResultDialogView.axaml L101–111](../EGGtCSPlatform/Views/BatchExportResultDialogView.axaml#L101) | 两个批量结果弹窗的「确认」都直接给实例设置品牌底和白字。局部背景优先于母件状态，经过悬停和按下仍为同一主色。 | §2.1 同用途的 `Button.active` 管理常态、悬停、按下的三档品牌色及反白文字。两处可沿用同一变体和本地尺寸。 | 中 |
| [L19](../EGGtCSPlatform/Views/BatchDeleteResultDialogView.axaml#L19) | 批量删除结果弹窗面写 `White`，已使用共享的弹窗阴影。 | §1 弹窗白底对应 `ProductSurface`（`#FFFFFF`）。 | 低 |

### Views/BatchExportResultDialogView.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L19](../EGGtCSPlatform/Views/BatchExportResultDialogView.axaml#L19) | 批量导出结果弹窗面写 `White`。确认按钮的共因见批量删除结果弹窗条目。 | §1 弹窗白底对应 `ProductSurface`（`#FFFFFF`）。 | 低 |


### Views/LoginWindow.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L18、96–98、109、114](../EGGtCSPlatform/Views/LoginWindow.axaml#L18) | 登录画布兜底色、品牌标识三段渐变、半透明卡面和欢迎语文字都内联颜色。 | §1 有窗口、表面、半透明表面及正文资源，未列此登录构图的同值项。可资源化现值，保留登录专用背景、渐变和半透明度。 | 低 |
| [L41、123、125](../EGGtCSPlatform/Views/LoginWindow.axaml#L41) | 登录按钮主题和内容重复指定白字。行内错误也直接写 `#C73F4A`。 | §1 白字使用 `ProductSurface`。行内错误有 `ProductInlineErrorText`（`#D64545`）这一语义键，原红色没有同值键。 | 低 |

### Views/ApplicationUpdateWindow.axaml

| 位置 | 问题 | 基准对照 | 严重程度 |
| --- | --- | --- | --- |
| [L18–35](../EGGtCSPlatform/Views/ApplicationUpdateWindow.axaml#L18) | 窗口独立维护主按钮的常态、悬停、按下和禁用状态，大部分与全局主按钮同义。主色上的文字仍写 `White`。 | §2.1 `Button.active` 已提供三档品牌色、`ProductDisabled` 底和 `ProductSurface` 反白。窗口若需独立禁用前景或尺寸，在共享状态上做局部覆盖。 | 低 |
| [L40–42、48、74、104](../EGGtCSPlatform/Views/ApplicationUpdateWindow.axaml#L40) | 次按钮白底和边、窗口面、消息字、错误提示底色均内联。 | §1 白底有等值 `ProductSurface`。基准有 `ProductControlBorder`、`ProductTextSecondary` 和 `ProductDangerSurface` 等同用途资源，现有非白色值无同值键。 | 低 |


## 覆盖文件

下列路径以 `desktop/EGGtCSPlatform/` 为根。既有 A、B、C 组报告仅用于消除跨组重复计数。D 组的问题以本轮源码和探针结果为准。

### Controls 的 AXAML 文件

- `Border.axaml`、`Button.axaml`、`ButtonSpinner.axaml`、`CalendarPopup.axaml`、`CalendarTheme.axaml`、`CheckBox.axaml`、`ComboBox.axaml`
- `ComboBoxItem.axaml`、`DataGrid.axaml`、`DataGridCell.axaml`、`DataGridColumnHeader.axaml`、`DateSelectionPicker.axaml`、`ExperimentInputStyles.axaml`、`ExperimentRunModeButtonTheme.axaml`
- `FilterButton.axaml`、`FluentButtonSpinnerRepeatButton.axaml`、`FormInput.axaml`、`HeaderBanner.axaml`、`HistoryControlThemes.axaml`、`HistoryPagination.axaml`、`HistoryStyles.axaml`
- `IconButton.axaml`、`IndexFeatureCard.axaml`、`Label.axaml`、`ListBox.axaml`、`ListBoxItem.axaml`、`NumericUpDown.axaml`、`RadioButton.axaml`
- `RunModeSelector.axaml`、`SortColumnHeader.axaml`、`SortMenuItem.axaml`、`StimulusButtonSpinnerTheme.axaml`、`StimulusFlatButtonTheme.axaml`、`StimulusNumericInput.axaml`、`StimulusSliderTheme.axaml`
- `StimulusSliderThumbTheme.axaml`、`StimulusSliderTrackButtonTheme.axaml`、`StimulusSpinnerButtonTheme.axaml`、`SummaryCard.axaml`、`TabControl.axaml`、`TabItem.axaml`、`TextBlock.axaml`
- `TextBox.axaml`、`ToggleButton.axaml`、`Window.axaml`

### Controls 的 C# 文件

- `AnimatedExpander.cs`、`CalendarPopup.axaml.cs`、`DateSelectionPicker.cs`、`FilterButton.axaml.cs`、`FormInput.cs`、`HeaderBanner.axaml.cs`、`HistoryPagination.axaml.cs`
- `IconButton.cs`、`IndexFeatureCard.cs`、`RunModeSelector.cs`、`SliderTrackAppearance.cs`、`SortColumnHeader.axaml.cs`、`SortMenuItem.axaml.cs`、`StepNumericUpDown.cs`
- `StimulusNumericInput.cs`、`SummaryCard.axaml.cs`

### 首页、框架、弹窗与主题链

- [`Views/BasicView.axaml`](../EGGtCSPlatform/Views/BasicView.axaml)
- [`Views/MainWindow.axaml`](../EGGtCSPlatform/Views/MainWindow.axaml)
- [`Views/Pages/IndexView.axaml`](../EGGtCSPlatform/Views/Pages/IndexView.axaml)
- [`Views/Pages/MainView.axaml`](../EGGtCSPlatform/Views/Pages/MainView.axaml)
- [`Views/ConfirmDialogView.axaml`](../EGGtCSPlatform/Views/ConfirmDialogView.axaml)
- [`Views/BatchDeleteResultDialogView.axaml`](../EGGtCSPlatform/Views/BatchDeleteResultDialogView.axaml)
- [`Views/BatchExportDialogView.axaml`](../EGGtCSPlatform/Views/BatchExportDialogView.axaml)
- [`Views/BatchExportResultDialogView.axaml`](../EGGtCSPlatform/Views/BatchExportResultDialogView.axaml)
- [`Views/LoginWindow.axaml`](../EGGtCSPlatform/Views/LoginWindow.axaml)
- [`Views/ApplicationUpdateWindow.axaml`](../EGGtCSPlatform/Views/ApplicationUpdateWindow.axaml)
- [`Dialog/DialogAdornerHost.axaml`](../EGGtCSPlatform/Dialog/DialogAdornerHost.axaml)

- 同步核查上述视图中的同名代码文件 `Views/BasicView.axaml.cs`、`Views/MainWindow.axaml.cs`、`Views/Pages/IndexView.axaml.cs`、`Views/Pages/MainView.axaml.cs`、`Views/ConfirmDialogView.axaml.cs`、`Views/BatchDeleteResultDialogView.axaml.cs`、`Views/BatchExportDialogView.axaml.cs`、`Views/BatchExportResultDialogView.axaml.cs`、`Views/LoginWindow.axaml.cs`、`Views/ApplicationUpdateWindow.axaml.cs`、`Dialog/DialogAdornerHost.axaml.cs`。
- 资源加载、默认字号及绑定参照 `App.axaml`、`DesignSystem/DesignTokens.axaml`、`Services/FontScaleService.cs`、`ValueConverters/BatteryPercentToBrushConverter.cs`、`ValueConverters/PageContentMarginConverter.cs`。
- 设备连接专题复核了 `Views/DeviceConnectionDialogView.axaml`、`Views/Pages/DeviceConnectionPageView.axaml`、`ViewModels/DeviceConnectionDialogViewModel.cs`。页面及弹窗问题见 [B 组报告](设计一致性排查-B组-运行与测试页面.md#deviceconnectionpageviewaxaml)，其中「未连接」仍呈成功绿是 B 组高优先级项。
- `Controls/Fluent.LICENSE.txt` 是许可证。

### A、B、C 组所属控件

- A 组 AXAML `ConfirmationButtonTheme.axaml`、`ElectrodeHeadMap.axaml`、`ElectrodePoint.axaml`、`ElectrodePointButtonTheme.axaml`、`ElectrodePointPresenterTheme.axaml`、`ElectrodeThemes.axaml`、`ExperimentConfigurationDialog.axaml`、`ImpedanceActionButtonTheme.axaml`、`ImpedanceLegend.axaml`、`ImpedanceStatusItem.axaml`、`ImpedanceStatusList.axaml`、`StimulationChannelAllocationEditor.axaml`、`StimulationChannelAllocationItem.axaml`、`StimulusChannelToggleTheme.axaml`、`StimulusModeItem.axaml`、`StimulusOptionItemTheme.axaml`、`StimulusOptionSelector.axaml`、`StimulusParameterEditor.axaml`、`StimulusSectionCard.axaml`。
- B 组 AXAML `EegWaveformChannel.axaml`、`ExperimentDurationInput.axaml`、`ExperimentRunActions.axaml`、`ExperimentRunCompactButtonTheme.axaml`、`ExperimentRunCompactComboBoxItemTheme.axaml`、`ExperimentRunCompactComboBoxTheme.axaml`、`ExperimentRunInlineComboBoxTheme.axaml`、`ExperimentRunResources.axaml`、`ExperimentStageControl.axaml`、`RunPageCompletionButtonTheme.axaml`、`RunPageDangerButtonTheme.axaml`、`RunPageMonitorPrimaryButtonTheme.axaml`、`RunPagePrimaryButtonTheme.axaml`、`RunStatusIndicator.axaml`、`StimulusOverviewCard.axaml`、`TimelineRangeNavigator.axaml`、`WaveformHoverScope.axaml`、`WaveformSettingsFlyout.axaml`。
- A 组 C# `ElectrodeHead3D.cs`、`ElectrodeHeadMap.cs`、`ElectrodePoint.cs`、`ExperimentConfigurationDialog.cs`、`Head3DResourceServer.cs`、`ImpedanceLegend.cs`、`ImpedanceStatusItem.cs`、`ImpedanceStatusList.cs`、`RadarWaveIndicator.cs`、`SpeechRateInput.cs`、`SpeechScoreButtonsPanel.cs`、`SpeechStimulusPreviewControl.cs`、`SpeechTimelineMotion.cs`、`SpeechTrainingPlayhead.cs`、`SpeechTrainingTimeAxis.cs`、`SpeechWaveformCache.cs`、`SpeechWaveformReveal.cs`、`StimulationChannelAllocationEditor.cs`、`StimulationChannelAllocationItem.cs`、`StimulusModeItem.cs`、`StimulusOptionSelector.cs`、`StimulusParameterEditor.cs`、`StimulusSectionCard.cs`。
- B 组 C# `EegWaveformChannel.cs`、`ExperimentDurationInput.cs`、`ExperimentPhaseTimeline.cs`、`ExperimentRunActions.cs`、`ExperimentStageControl.cs`、`RunLoadingSpinner.cs`、`RunStatusIndicator.cs`、`RunStatusRingSurface.cs`、`StimulationPeriodOverlay.cs`、`StimulusOverviewCard.cs`、`TimelineRangeMath.cs`、`TimelineRangeNavigator.cs`、`WaveformAmplitudeAxis.cs`、`WaveformAmplitudeScale.cs`、`WaveformHoverScope.cs`、`WaveformSettingsFlyout.cs`。
- A/B 组 C# `EnvelopeWaveformRenderer.cs`、`EnvelopeWaveformTemplate.cs`、`StimulusWaveformControl.cs`、`WaveformPlotSurface.cs`。
- C 组 C# `SpeechComparisonChart.cs`、`SpeechRirPreviewControl.cs`。

### 未覆盖及验证边界

- D 组范围内无因时间或篇幅跳过的控件文件。A/B/C 组专属控件已在上一节逐项列出。全量逐状态渲染、静态图片与 SVG 资产内部颜色、系统窗口装饰和真实设备交互未做视觉验收。
- Headless 使用当前工作区源码的临时副本，保留真实 `App.axaml` 和控件模板。复核默认 `Button`、`TextBox`、`ComboBox` 的圆角，`TextBox` 两种禁用组合，`CheckBox` 方框和字号，窗口内默认 `TabItem`、`Button` 与 `RadioButton` 的字号缩放，首页卡片说明颜色，设备连接和批量导出弹窗按钮的内容与状态，以及批量导出结果的确认按钮。
- `MainView.axaml` 为导航承载层，`MainWindow.axaml` 承载它，`BasicView.axaml` 的 64、68 两行和背景渐变符合 §2.6。首页大标题 49、首页卡片标题 24 与说明 17、页头不同职责的 16 和 13 按各自基准核对。日期控件区分默认输入 R4、浮层 R4 和历史日期主题 R4。五个旧控件 `HeaderBanner`、`SummaryCard`、`FilterButton`、`SortColumnHeader`、`SortMenuItem` 的设计预览和旧色板按基准 §2.6 判定，未发现生产实例。

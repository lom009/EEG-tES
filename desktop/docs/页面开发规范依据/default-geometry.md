# EGGtCSPlatform 默认控件实际几何核查报告

> **核查对象**：`/Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform`（.NET 10、Avalonia `12.1.1`、`FluentTheme` + `App.axaml` 合并的 `Controls/*.axaml`）  
> **对齐目标**：通用默认 **高 `32`（`MinHeight=32`）、圆角 `6`（`ProductControlRadius`，`DesignSystem/DesignTokens.axaml:184`）**  
> **核查方式**：静态阅读仓库 `.axaml`/`.cs` 源码 + 在 `/private/tmp` 隔离加载本地 NuGet 缓存 `/Volumes/Mac 1/Codex/Projects/EEG-tES/.tools/nuget-packages/avalonia.themes.fluent/12.1.1/lib/net10.0/Avalonia.Themes.Fluent.dll` 实测 Fluent 12.1.1 资源与 `ControlTheme` 定义（只读，未修改仓库任何文件）。  
> **路径约定**：除注明绝对路径外，源码路径均相对 `/Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform`。

---

## 1. 通用基线与 Fluent 12.1.1 资源实测值

### 1.1 项目内关键基线资源

| 资源键 | 数值 | 源码位置 | 说明 |
| --- | --- | --- | --- |
| `ProductControlRadius` | `6` | `DesignSystem/DesignTokens.axaml:184` | 规范拟定的通用默认控件圆角 |
| `ProductStimulusNumericHeight` | `32` | `DesignSystem/DesignTokens.axaml:49` | 刺激数值框高度令牌（仅调用方引用，未写入 `StimulusNumericInput` 默认主题） |
| `ProductStimulusNumericPadding` | `8,4` | `DesignSystem/DesignTokens.axaml:50` | 刺激数值框内边距令牌 |
| `ProductCalendarPopupRadius` | `4` | `DesignSystem/DesignTokens.axaml:182` | 日期浮层圆角 |
| `PrimaryBorderThickness` | `2` | `App.axaml:185` | 被默认 `TextBox` 用作默认边框厚度（`Controls/TextBox.axaml:157`） |
| `FontSize14`（及 `12/16/20`） | 基准 `14`（`12/16/20`） | `App.axaml:390,392,394,398` | 动态字号，随 `FontScaleService` 按 85%/100%/115%/130% 缩放（`Services/FontScaleService.cs:28-56,118-126,197-198`） |
| `Window.FontSize` | `ControlContentThemeFontSize` = `14` | `Controls/Window.axaml:20` | 未显式设 `FontSize` 的控件继承此值；**注意 `FontScaleService` 不缩放 `ControlContentThemeFontSize`** |
| `ComboBoxMinHeight`（项目覆写） | `32` | `Controls/ComboBox.axaml:42` | 覆盖 Fluent 同名键（同为 `32`） |
| `ComboBoxPadding`（项目覆写） | `12,0,0,0` | `Controls/ComboBox.axaml:40` | 被同文件 `Style Selector="^"` 的 `Padding="0 10"`（`Controls/ComboBox.axaml:171`）覆盖 |
| `RadioButtonMinHeight`（项目覆写） | `32` | `Controls/RadioButton.axaml:18` | 覆盖 Fluent 同名键（同为 `32`） |

### 1.2 Avalonia.Themes.Fluent 12.1.1 实测资源值

> 来源：`/Volumes/Mac 1/Codex/Projects/EEG-tES/.tools/nuget-packages/avalonia.themes.fluent/12.1.1/lib/net10.0/Avalonia.Themes.Fluent.dll`（包内仅含编译后 DLL，无原始 `.axaml` 源码文件，故无上游行号）。

| Fluent 资源键 | 实测数值 | 类型 | 消费方（本次核查范围） |
| --- | --- | --- | --- |
| `ControlCornerRadius` | `3,3,3,3`（`3`） | `CornerRadius` | `TextBox`（生效）、`RadioButton`（生效）、`CalendarDatePicker`（生效）；`Button`（根 Setter 引用但被 `^:is(Button)` 覆写为 `4`） |
| `ControlContentThemeFontSize` | `14` | `Double` | `Window`（`Controls/Window.axaml:20`），向下继承给未设 `FontSize` 的控件 |
| `TextControlThemeMinHeight` | `32` | `Double` | `TextBox`（`Controls/TextBox.axaml:161`）、`NumericUpDown`（`Controls/NumericUpDown.axaml:54`）、`ButtonSpinner`（`Controls/ButtonSpinner.axaml:56`） |
| `TextControlThemeMinWidth` | `64` | `Double` | `TextBox`（`:162`）、`NumericUpDown`（`:55`）、`ButtonSpinner`（`:57`） |
| `TextControlThemePadding` | `10,6,6,5` | `Thickness` | `TextBox`（`:163`）、`NumericUpDown`（`:56`） |
| `TextControlBorderThemeThickness` | `1,1,1,1` | `Thickness` | 未被项目 `TextBox` 引用（项目改用 `PrimaryBorderThickness = 2`） |
| `TextControlBorderThemeThicknessFocused` | `2,2,2,2` | `Thickness` | `TextBox:focus`（`Controls/TextBox.axaml:307`）、`CalendarDatePicker:focus-within`（Fluent 默认） |
| `ButtonPadding` | `8,5,8,6` | `Thickness` | `Button` 根 Setter（`:54`），**但被 `:108` 的 `Padding="15 8"` 覆写**；`FluentTextBoxButton`（`TextBox.axaml:79`） |
| `ButtonBorderThemeThickness` | `1,1,1,1` | `Thickness` | `Button` 根 Setter（`:52`），被 `:109` 的 `BorderThickness="1"` 覆写 |
| `ComboBoxMinHeight` | `32` | `Double` | 项目 `Controls/ComboBox.axaml:42` 覆写为同值 `32` |
| `ComboBoxPadding` | `12,5,0,7` | `Thickness` | 项目 `Controls/ComboBox.axaml:40` 覆写为 `12,0,0,0`，又被 `:171` 覆写为 `0 10` |
| `ComboBoxThemeMinWidth` | `64` | `Double` | `ComboBox` 模板 `Border#Background`（`Controls/ComboBox.axaml:77`） |
| `ComboBoxBorderThemeThickness` | `1,1,1,1` | `Thickness` | `ComboBox` 根 Setter（`:52`），被 `:173` 的 `BorderThickness="1"` 覆写 |
| `RadioButtonMinHeight` | `32` | `Double` | 项目 `Controls/RadioButton.axaml:18` 覆写为同值 `32` |
| `RadioButtonBorderThemeThickness` | `1` | `Double` | `RadioButton` 模板椭圆描边（`Controls/RadioButton.axaml:47,57`） |
| `CalendarDatePickerMinHeight` | `32` | `Double` | 原生 `CalendarDatePicker`（Fluent 默认主题） |
| `CalendarDatePickerBorderThemeThickness` | `1,1,1,1` | `Thickness` | 原生 `CalendarDatePicker`（Fluent 默认主题） |
| `CheckBoxMinHeight` | `32` | `Double` | 未被项目 `CheckBox` 引用（项目 `:38` 改为 `MinHeight="22"`） |
| `TabItemMinHeight` / `TabItemHeaderFontSize` | `48` / `24` | `Double` | 未被项目 `TabItem` 引用（项目完全重写模板与样式） |

---

## 2. 默认控件实际几何逐项核查

> **说明**：以下均指 `App.axaml` 合并后**默认生效**的 `ControlTheme`（即页面直接写 `<Button />`、`<TextBox />` 等、不指定额外 `Theme="..."` 或局部覆写属性时的实际值）。

| # | 控件 | 生效主题来源 | 高度 / 最小高度（值与来源） | 圆角（值与来源） | 内边距（值与来源） | 字号（值与来源） | 禁用态（`:disabled`） | 聚焦态（`:focus` / `:focus-within`） |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | **Button** | `App.axaml:32` → `Controls/Button.axaml:48-318` | **未设置 `Height`/`MinHeight`**（Avalonia 默认 `MinHeight=0`、`Height=NaN`）。单行 14px 文本受 `Padding="15 8"` + `BorderThickness="1"`（`:108-109`）撑开，推算实渲染高约 **37–38**；无文字/小图标可 `<32`。（注：`.small` `Padding="6 2 6 3"` `:117`，`.smaller` `Padding="3 0 3 2"` `:124`） | **`4`**（`:104,106` `^:is(Button)` 覆写了 `:53` 的 `ControlCornerRadius=3`）。（注：`.small` 为 `6` `:116`，`.smaller` 为 `5` `:123`） | **`15,8,15,8`**（`:108` `Padding="15 8"` 覆写了 `:54` 的 `ButtonPadding=8,5,8,6`） | **`14`**（`:105` `FontSize14` → `App.axaml:392`，可缩放） | **已定义**：普通 `:148-152`、`.outline` `:241-245`、`.active` `:313-317` | **未在主题中定义** `:focus`/`:focus-visible`；未设 `FocusAdorner="{x:Null}"` |
| 2 | **TextBox** | `App.axaml:22` → `Controls/TextBox.axaml:151-390` | **`MinHeight = 32`**（`:161` `TextControlThemeMinHeight` → Fluent 12.1.1 = `32`，绑定 `PART_BorderElement` `:181`） | **`3`**（`:160` `ControlCornerRadius` → Fluent 12.1.1 = `3,3,3,3`） | **`10,6,6,5`**（`:163` `TextControlThemePadding` → Fluent 12.1.1 = `10,6,6,5`；另默认 `BorderThickness=2` 取自 `App.axaml:185` `PrimaryBorderThickness` `:157`） | **`14`**（`:159` `FontSize14` → `App.axaml:392`，可缩放） | **已定义**：Fluent 基础 `:281-287` + 项目浅色覆盖 `:377-385` | **已定义**：`:164` `FocusAdorner="{x:Null}"`；Fluent 基础 `:300-310`（聚焦边框厚 `2` `:307`）+ 项目覆盖 `:366-372`（`BorderBrush=ProductPrimary`） |
| 3 | **ComboBox** | `App.axaml:36` → `Controls/ComboBox.axaml:44-232` | **名义 `MinHeight = 32`**（`:42,56` `ComboBoxMinHeight=32`），**但单行实际被撑至约 39–40**：因 `:171` `Style Selector="^"` 将 `Padding` 覆写为 `0 10` 并绑定为 `PlaceholderTextBlock`/`ContentPresenter` 的 `Margin`（`:86,97`，上下共 `+20`） | **`4`**（`:53` 字面值 `4`；下拉浮层 `PopupBorder` `:148` 亦为 `4`） | **控件 `Padding = 0,10,0,10`**（`:171` 覆写了 `:40,46` 的 `ComboBoxPadding=12,0,0,0`），且模板内 `:83,95` 再叠加 `Padding="15 0 0 0"`，等效内容留白 `15,10,0,10` + 右列 `32`（`:68`） | **`14`**（`:45` `FontSize14` → `App.axaml:392`，可缩放） | **已定义**：`:210-219`（含 `Label#DropDownGlyph`） | **已定义**：`:47` `FocusAdorner="{x:Null}"`；`:205-207` `^:focus` 及 `^:dropdownopen` 设 `Border#Background` `BorderBrush=ProductPrimary` |
| 4 | **NumericUpDown** | `App.axaml:40` → `Controls/NumericUpDown.axaml:49-120`（内层 `Controls/ButtonSpinner.axaml:49-157`） | **`MinHeight = 32`**（`:54` `TextControlThemeMinHeight` → Fluent 12.1.1 = `32`；内层 `ButtonSpinner.axaml:56` 同为 `32`） | **`6`**（`:57` 字面值 `6`；内层 `ButtonSpinner.axaml:55` 同为 `6`；增减 `RepeatButton` `:87,102` 为 `6 3 3 6` / `3 6 6 3`） | **`10,6,6,5`**（`:56` `TextControlThemePadding` → Fluent 12.1.1 = `10,6,6,5`，经 `:79` 传给内层 `PART_TextBox`；`PART_Spinner` 设 `Padding="0"` `:68`） | **主题未设**；外层继承 `Window.axaml:20` 的 `14`（不缩放），实际文本由内层 `PART_TextBox`（`:76`）命中 `TextBox.axaml:159` 的 `FontSize14`（`14`，可缩放） | **已定义**：`:113-119`（外层前景 + `PART_Spinner` 背景/边框）+ `ButtonSpinner.axaml:147-153` + `FluentButtonSpinnerRepeatButton.axaml:38-41` | **已定义**：`:110-112` `^:focus-within:not(:disabled) /template/ ButtonSpinner#PART_Spinner` 设 `BorderBrush=ProductPrimary`（`ButtonSpinner.axaml:144-146` 同） |
| 5a | **CheckBox** | `App.axaml:34` → `Controls/CheckBox.axaml:32-223` | **`MinHeight = 22`**（`:38` 字面值 `22`；内部方框 `NormalRectangle` 固定 `14×14` `:56-57`） | **外层未设（默认 `0`）；勾选框 `NormalRectangle` 硬编码 `2`**（`:54`） | **控件 `Padding = 0`**（`:33`）；模板内 `PART_ContentPresenter` 硬编码 `Padding="6 0 0 0"`（`:87`，未 `TemplateBinding`） | **`14`**（模板内 `PART_ContentPresenter` `:90` 设 `FontSize14` → `App.axaml:392`，可缩放；控件自身继承 `Window` `14`） | **已定义**：未选 `:121-126`、选中 `:160-165`、半选 `:197-202`、文字 `:206-208` | **未在主题中定义** `:focus`/`:focus-visible`；未设 `FocusAdorner="{x:Null}"` |
| 5b | **RadioButton** | `App.axaml:24` → `Controls/RadioButton.axaml:19-175` | **模板高度 `32`**（`:18` 覆写 `RadioButtonMinHeight=32`，`:40` 内层指示器 `<Grid Height="{DynamicResource RadioButtonMinHeight}">` 撑高至 `32`；未在控件根部设 `MinHeight` Setter；圆圈本体 `20×20` `:43-44`） | **外层 `RootBorder` 为 `3`**（`:24` `ControlCornerRadius` → Fluent 12.1.1 = `3,3,3,3`）；指示器本身为 `Ellipse` 正圆 | **`8,0,0,0`**（`:25`，经 `:73` 作为 `PART_ContentPresenter` 的 `Margin`） | **`14`**（`:20` `FontSize14` → `App.axaml:392`，可缩放） | **已定义**：`:140-164`（引用 Fluent `RadioButton*Disabled` 资源） | **未在主题中定义** `:focus`/`:focus-visible`；未设 `FocusAdorner="{x:Null}"` |
| 6 | **TabItem** | `App.axaml:42` → `Controls/TabItem.axaml:17-90` | **未设置 `Height`/`MinHeight`**（Avalonia 默认 `MinHeight=0`、`Height=NaN`；未引用 Fluent `TabItemMinHeight=48`）。单行 14px 文本由内层 `Padding="15 5"`（`:43`）+ `BorderThickness="1"`（`:38`）撑开，推算约 **31–32**；空头可坍缩至 `12` | **外层未设（默认 `0`）；模板内两层 `Border` 硬编码 `10 10 0 0`**（`:32,39`，未 `TemplateBinding`） | **控件 `Padding = 0`**（`:22`）；内层 `PART_ContentPresenter` 硬编码 **`15,5,15,5`**（`:43` `Padding="15 5"`） | **未设置**，继承 `Window.axaml:20` 的 `ControlContentThemeFontSize = 14`（**不随字号预设缩放**；未引用 Fluent `TabItemHeaderFontSize=24`） | **已定义**：`:85-89` `^:disabled` | **未在主题中定义** `:focus`/`:focus-visible`；未设 `FocusAdorner="{x:Null}"` |
| 7a | **CalendarDatePicker**（原生） | 未被项目覆写 → `App.axaml:431` `FluentTheme`（`Avalonia.Themes.Fluent.dll 12.1.1`） | **`MinHeight = 32`**（Fluent `ControlTheme` 设 `MinHeight=CalendarDatePickerMinHeight` = `32`；模板内 `PART_TextBox` 未覆写 `MinHeight` 亦命中 `TextBox.axaml:161` `32`） | **`3`**（Fluent `ControlTheme` 设 `CornerRadius=ControlCornerRadius` = `3,3,3,3`） | **`4,4,4,4`**（Fluent `ControlTheme` 设 `Padding="4,4,4,4"`；模板内 `PART_TextBox` 设 `Padding="0,0,0,0"`） | **主题未设**；外层继承 `Window.axaml:20` 的 `14`，内层 `PART_TextBox` 命中 `TextBox.axaml:159` 的 `FontSize14`（`14`，可缩放） | **已定义**（Fluent 内置 `^:disabled` 设 `Border#Background` 与 `Button#PART_Button`） | **已定义**（Fluent 内置 `^:focus-within:not(CalendarDatePicker:focus) /template/ Border#Background`，边框厚 `TextControlBorderThemeThicknessFocused=2`） |
| 7b | **DateSelectionPicker**（业务封装） | `App.axaml:150` → `Controls/DateSelectionPicker.axaml:6-96` | **固定 `Height = 40`**（`:10` 字面值 `40`，**确为 40**；注：`HistoryDatePickerTheme` 为 `Height="30"` `Controls/HistoryControlThemes.axaml:249`） | **`4`**（`:15` 字面值 `4`；右侧图标遮罩 `:70` 硬编码 `0,3,3,0`；浮层 `CalendarPopup.axaml:18,35` 为 `ProductCalendarPopupRadius=4`） | **`12,0,12,0`**（`:11` `Padding="12,0"`，经 `:25` 传给内层 `PART_DatePicker`） | **`14`**（`:18` `FontSize14` → `App.axaml:392`，可缩放） | **已定义**：`:91-95` `^:disabled /template/ CalendarDatePicker#PART_DatePicker` | **已定义**：`:88-90` `^:focus-within /template/ CalendarDatePicker#PART_DatePicker`（`BorderBrush=ProductPrimary`） |
| 8 | **FormInput**（登录页） | `App.axaml:43` → `Controls/FormInput.axaml:21-74` | **整控件模板高 `96`（`28,8,60` `:24`），输入框 `PART_InputText` 固定 `Height = 60`**（`:38`）；控件根部无 Setter | **外层未设（默认 `0`）；输入框 `PART_InputText` 硬编码 `8`**（`:48`） | **外层未设（默认 `0`）；输入框 `PART_InputText` 硬编码 `16,0`**（`:39`） | **标题 `20`**（`:30` `FontSize20`）、**输入框 `16`**（`:42` `FontSize16`，均可缩放） | **自身未定义**；依赖内层 `TextBox`（`TextBox.axaml:377-385`）与 `TextBlock`（`TextBlock.axaml:37-40`）默认禁用态 | **已定义**：内层 `PART_InputText` 局部样式 `:55-59`（`TextBox:focus /template/ Border#PART_BorderElement` 设 `BorderBrush=ProductPrimary`、`BorderThickness=1`） |
| 9a | **StimulusNumericInput** | `App.axaml:65` → `Controls/StimulusNumericInput.axaml:31-129`（`StyleKeyOverride` 独立，不继承 `NumericUpDown` 主题，`Controls/StimulusNumericInput.cs:15-17`） | **主题未设置 `Height`/`MinHeight`**（内层 `PART_TextBox` `:57` 更设 `MinHeight="0"`）。裸用默认 `ShowButtonSpinner="True"`（`:39`）时，右侧两个 `16×16` 箭头 `Canvas`（`StimulusButtonSpinnerTheme.axaml:44,53`）+ 1px 边框撑为 **34**；若设 `ShowButtonSpinner="False"` 则缩至约 **21–22**。现网全靠调用方手写 `Height="32"` 或 `ProductStimulusNumericHeight`（`32`） | **主题未设置 `CornerRadius`**（Avalonia 默认 **`0`**，模板 `:49` 仅 `TemplateBinding`）。现网靠调用方手写 `6`（`ExperimentRunPageView.axaml:986` 手写 `5`） | **主题未设置 `Padding`**（Avalonia 默认 **`0`**，模板 `:45` `TemplateBinding` 给 `PART_Spinner`，`PART_TextBox` `:60` 设 `Padding="0"`）。调用方手写 `8,4` / `8,0` / `6,0` | **数值 `14`**（`:56,83` `FontSize14`）、**单位 `12`**（`:100` `FontSize12`，均可缩放） | **已定义**：`:115-128`（切禁用背景/边框，隐藏 `PART_TextBox` 并显示 `DisabledValueText` 及禁用态单位） | **已定义**：`:112-114` `^:focus-within /template/ ButtonSpinner#PART_Spinner`（`BorderBrush=ProductPrimary`） |
| 9b | **ExperimentDurationInput** | `App.axaml:106` → `Controls/ExperimentDurationInput.axaml:8-79`（独立 `ControlTheme` 无 `BasedOn`，不继承 `NumericUpDown` 主题） | **主题未设置 `Height`/`MinHeight`**（且未设 `Background`/`BorderBrush`/`BorderThickness`）。裸用时 `PART_TextBox` 命中 `TextBox.axaml:161` 的 `MinHeight=32` 并带 `Margin="-1"`（`:30`，净高 `30`），默认 `ShowButtonSpinner="True"`（`:12`）配 `StimulusButtonSpinnerTheme` 右侧两个 `16×16` 按钮，无边框时撑为 **32**、加 1px 边框后撑为 **34**、关按钮后为 **30**。现网两处调用均手写 `Height="32"`（`ExperimentStageControl.axaml:38`、`SingleStimulusExperimentDialogView.axaml:64`） | **主题未设置 `CornerRadius`**（Avalonia 默认 **`0`**，模板 `:22` 仅 `TemplateBinding`）。调用方手写 `5`（`ExperimentStageControl.axaml:43`）或 `6`（`SingleStimulusExperimentDialogView.axaml:70`） | **主题未设置 `Padding`**（Avalonia 默认 **`0`**，模板 `:32` `TemplateBinding` 给 `PART_TextBox`）。调用方手写 `8,0` | **主题未设置 `FontSize`**；模板 `:29` 转发 `TemplateBinding FontSize`，裸用继承 `Window.axaml:20` 的 `14`（**不缩放**；仅 `SingleStimulusExperimentDialogView.axaml:65` 手写 `FontSize14`，`ExperimentStageControl.axaml:35-53` 未设） | **已定义**：内层 `TextBox:disabled` `:51-61` + 外层 `^:disabled /template/ ButtonSpinner#PART_Spinner` `:74-78`（引用 `ExperimentRunResources.axaml:8-10`） | **已定义**：`:71-73` `^:focus-within /template/ ButtonSpinner#PART_Spinner`（`BorderBrush=ProductPrimary`） |

---

## 3. 对照「通用默认高 32、圆角 6」的差距与最小改动方案

> 仅描述最小改动方案，**未修改任何文件**。

| 控件 | 当前默认高 | 当前默认圆角 | 是否满足 32/6 | 与 32/6 的差距 | 满足 32/6 的最小改动（只描述，不改） |
| --- | --- | --- | --- | --- | --- |
| **NumericUpDown** | `MinHeight=32` | `6` | **满足** | 高度差 `0`；圆角差 `0`（字面值 `6`，未绑定令牌） | 几何无需改；可选将 `Controls/NumericUpDown.axaml:57` 与 `Controls/ButtonSpinner.axaml:55` 的字面值 `6` 改为 `{DynamicResource ProductControlRadius}`。 |
| **TextBox** | `MinHeight=32` | `3` | **部分满足（高满足，圆角不满足）** | 高度差 `0`；圆角差 `-3` | 将 `Controls/TextBox.axaml:160` 的 `CornerRadius` 从 `{DynamicResource ControlCornerRadius}` 改为 `{DynamicResource ProductControlRadius}`。 |
| **CalendarDatePicker（原生）** | `MinHeight=32` | `3` | **部分满足（高满足，圆角不满足）** | 高度差 `0`；圆角差 `-3` | 若允许直接用原生控件，可在 `Controls/` 新增覆写主题设 `CornerRadius="{DynamicResource ProductControlRadius}"`；更轻量的规范方案是约定业务统一使用 `DateSelectionPicker`，不为原生控件另建主题。 |
| **RadioButton** | 模板容器高 `32` | 外层 `3`（圆点为正圆） | **部分满足（高满足，外层圆角不满足）** | 高度差 `0`；外层圆角差 `-3`（仅带背景/边框时可见） | 将 `Controls/RadioButton.axaml:24` 改为 `CornerRadius="{DynamicResource ProductControlRadius}"`，并可选在根部补 `<Setter Property="MinHeight" Value="{DynamicResource RadioButtonMinHeight}" />`。圆点本体保持圆形豁免。 |
| **Button** | 无 `MinHeight`（单行推算 ~37–38） | `4` | **不满足** | 高度缺 `MinHeight=32` 且默认上下 `Padding=8` 使单行偏高约 `+5~6`；圆角差 `-2` | 在 `Controls/Button.axaml:104-111` 的 `^:is(Button)` 中增加 `MinHeight="32"`、将 `CornerRadius="4"` 改为 `{DynamicResource ProductControlRadius}`、将 `Padding="15 8"` 调整为如 `16 5` 或 `16 6`（使 14px 单行贴合 32px，同时保留 `.small`/`.smaller` 变体）。 |
| **ComboBox** | `MinHeight=32`，但单行实际被撑至 ~39–40 | `4` | **不满足** | `Padding="0 10"` 叠加后实渲染高度超出约 `+7~8`；圆角差 `-2` | 在 `Controls/ComboBox.axaml` 中将 `:53`（及视需 `:148` 浮层）的 `CornerRadius="4"` 改为 `{DynamicResource ProductControlRadius}`；将 `:171` 的 `Padding="0 10"` 改为 `0`（或合并掉 `:83,:95` 的重复 `Padding="15 0 0 0"`，改为单处 `12,4,0,4`），消除多余 20px 垂直外距。 |
| **CheckBox** | `MinHeight=22` | 外层 `0` / 方框 `2` | **不满足** | 高度差 `-10`；外层圆角差 `-6` / 14×14 方框圆角差 `-4` | 若要对齐通用行高 32，将 `Controls/CheckBox.axaml:38` 的 `MinHeight="22"` 改为 `32`（需核对显式写 `Height="22"` 的页面如 `LoginWindow.axaml:119`）。14×14 小勾选框 `NormalRectangle` 的 `CornerRadius="2"` 建议在规范中**豁免**（不宜改为 6）。 |
| **TabItem** | 无 `MinHeight`（单行推算 ~31–32） | 模板硬编码 `10 10 0 0` | **不满足** | 高度缺 `MinHeight=32` 约束；顶部圆角比 `6` 大 `+4`、底部为 `0` | 在 `Controls/TabItem.axaml:17-54` 补 `MinHeight="32"`、设 `CornerRadius="{DynamicResource ProductControlRadius}"`（若保留页签仅顶角圆角语义则用 `6 6 0 0`）并让 `:32,:39` 改用 `TemplateBinding CornerRadius`；顺带补 `FontSize="{DynamicResource FontSize14}"`。 |
| **DateSelectionPicker** | 固定 `Height=40` | `4` | **不满足** | 高度超出 `+8`（且固定 `Height` 无法随字号缩放增高）；圆角差 `-2` | 在 `Controls/DateSelectionPicker.axaml` 中将 `:10` 的 `Height="40"` 改为 `MinHeight="32"`（`StartExperimentPageView.axaml:230` 已有自身 `Height="40"` 可保原页大尺寸），将 `:15` 的 `CornerRadius="4"` 改为 `{DynamicResource ProductControlRadius}`，并将 `:70` 右侧遮罩圆角由 `0,3,3,0` 改为 `0,5,5,0`（及适配遮罩宽度，如 `31`）。 |
| **FormInput**（登录页） | 输入框固定 `Height=60`（整控件 `96`） | 输入框硬编码 `8` | **不满足**（登录页特例） | 输入框高超出 `+28`；圆角超出 `+2` | 仅 `LoginWindow.axaml:115-118` 使用，**建议在规范中作为登录页大号特例豁免**；若强制统一，需将 `Controls/FormInput.axaml:24,38` 改为 `32`、`:48` 改为 `{DynamicResource ProductControlRadius}` 并联动修改 `LoginWindow.axaml:115,117` 尺寸与坐标。 |
| **StimulusNumericInput** | 主题未设（裸用 `34` 或 `~21–22`） | 主题未设（默认 `0`） | **不满足（主题缺默认值）** | 裸用无 `MinHeight=32` 约束（含微调按钮时 34，无按钮时约 21–22）；圆角差 `-6` | 在 `Controls/StimulusNumericInput.axaml:34-40` 补 `MinHeight="{DynamicResource ProductStimulusNumericHeight}"`（32）、`CornerRadius="{DynamicResource ProductControlRadius}"`（6）及默认 `Padding`（如 `{DynamicResource ProductStimulusNumericPadding}` 或 `8,0`）；并调整 `Controls/StimulusButtonSpinnerTheme.axaml:44,53` 两个 16px `Canvas`（改为如 `14×14` 或 `Viewbox`）避免 `16+16+2=34` 顶穿 32。 |
| **ExperimentDurationInput** | 主题未设（裸用 `30`/`32`/`34`） | 主题未设（默认 `0`） | **不满足（主题缺默认值）** | 裸用无 `MinHeight=32`、无默认背景/边框/内边距；圆角差 `-6` | 在 `Controls/ExperimentDurationInput.axaml:11-12` 补 `MinHeight="32"`、`CornerRadius="{DynamicResource ProductControlRadius}"`（6）、`Padding="8,0"`、`FontSize="{DynamicResource FontSize14}"`（及默认 `Background`/`BorderBrush`/`BorderThickness="1"`），内层 `PART_TextBox` 补 `MinHeight="0"` 并配合缩小 `StimulusButtonSpinnerTheme` 按钮高度；`ExperimentStageControl.axaml:43` 可去掉/改为 `CornerRadius="6"`。 |

---

## 4. 读不到或不确定的项

1. **Fluent 12.1.1 上游 `.axaml` 行号未读到**：本地 NuGet 包 `/Volumes/Mac 1/Codex/Projects/EEG-tES/.tools/nuget-packages/avalonia.themes.fluent/12.1.1` 中只包含编译后的 `Avalonia.Themes.Fluent.dll`（无源码 `.axaml`）。所有 Fluent 资源值（如 `ControlCornerRadius=3`、`TextControlThemeMinHeight=32`、`CalendarDatePickerMinHeight=32`、`TextControlThemePadding=10,6,6,5` 等）与 `CalendarDatePicker` 的 `ControlTheme` Setter / 模板树均通过加载该 DLL 实测取得，数值确定，但无法提供上游 `.axaml` 行号。
2. **未锁定高度或由内边距撑开控件的精确渲染像素高度未经窗口实测**：本次为纯源码 + 资源反射核查，未启动应用窗口渲染 `Alibaba PuHuiTi 3.0` 字体，因此 `Button`（~37–38）、`ComboBox`（~39–40）、`TabItem`（~31–32）、`StimulusNumericInput`（无按钮时 ~21–22）等受文本行高影响的数值为基于源码 `Padding`、`BorderThickness` 与 14px 字体常见行高（~19–20px）的**推算值**，精确像素高度（含 85%/115%/130% 字号缩放档）需在运行态测量确认。
3. **默认键盘焦点框（`FocusAdorner`）运行时表现未经 UI 实测**：对 `Button`、`CheckBox`、`RadioButton`、`TabItem` 等未在自定义 `ControlTheme` 中写 `:focus`/`:focus-visible` 且未设 `FocusAdorner="{x:Null}"` 的控件，已核对 `FluentTheme` 含 `UseSystemFocusVisuals = True` 且 `App.axaml:163` 将 `SystemControlFocusVisualPrimaryBrush` 映射到 `ProductPrimary`，但键盘 Tab 导航时是否可见统一焦点框未经界面实测，故表中严格区分「未在主题中定义 `:focus`」与「已定义」。

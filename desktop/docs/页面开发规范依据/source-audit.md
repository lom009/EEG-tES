# EGGtCSPlatform 源码核对报告（页面开发规范基础审计）

- **审计目标**：`/Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform`（.NET 10，Avalonia 12.1.1，CommunityToolkit.Mvvm 8.4.2，`AvaloniaUseCompiledBindingsByDefault=true`，见 `EGGtCSPlatform/EGGtCSPlatform.csproj:3-21`）及其测试工程 `EGGtCSPlatform.Tests`、`EGGtCSPlatform.VisualTests`。
- **说明**：本文档全部结论均来自源码与 Python 静态统计脚本核对；文中相对路径均以 `desktop/` 下工程目录为基准（如 `EGGtCSPlatform/...`、`EGGtCSPlatform.Tests/...`、`EGGtCSPlatform.VisualTests/...`）。

---

## 1. 新增一个页面的完整步骤（以 PictureNaming 为例）

以 `PictureNaming`（图片命名训练）页面为样本，完整追踪其接入主应用导航、渲染、布局及测试所需的全部改动点。

### 1.1 可照做的新增页面清单

| 顺序 | 环节 | 文件与行号（PictureNaming 实证） | 具体做法 |
| --- | --- | --- | --- |
| 1 | **注册路由枚举** | `EGGtCSPlatform/MainApp/ApplicationPageNames.cs:3-15`（`PictureNaming = 11`） | 在 `ApplicationPageNames` 枚举追加新成员（注意数值不重复，现有 1、3–11）。 |
| 2 | **定义或复用 RouteData** | PictureNaming 复用了 `EGGtCSPlatform/MainApp/ExperimentRunRouteData.cs:146`；若需独立参数，在 `MainApp/` 新增 `public sealed record XxxRouteData(...)`（如 `EnvelopeStimulationRouteData.cs:4`、`ToleranceTestRouteData.cs:9`、`SpeechExperimentResultsRouteData.cs:80`）。 | 若页面无入参，可直接用 `Navigate(ApplicationPageNames.Xxx)`；若需入参，优先建独立 `sealed record`（PictureNaming 复用 `ExperimentRunRouteData` 导致无法靠重载区分，见下步）。 |
| 3 | **扩展 `INavigationRouter`** | `EGGtCSPlatform/Interfaces/INavigationRouter.cs:26-27` | 新增 `void Navigate(XxxRouteData routeData)`（或与已有 RouteData 冲突时像 PictureNaming 一样新增具名方法 `NavigatePictureNaming(ExperimentRunRouteData routeData)`）。注意：`INavigationRouter.cs:21-36` 为新方法提供了默认接口实现（抛出 `NotSupportedException`），避免破坏测试里的 stub router。 |
| 4 | **实现 `MainViewModel` 导航与路由守卫** | `EGGtCSPlatform/ViewModels/Pages/MainViewModel.cs:129-130`（入口转发）<br>`MainViewModel.cs:177-184`（提取 `creationMode`）<br>`MainViewModel.cs:254-270`（`GetCapabilityNavigationError` 能力守卫）<br>`MainViewModel.cs:273-281`（`RequiresDeviceConnection` 断连重定向） | ① 实现 `INavigationRouter` 新增方法，转发至 `Navigate(ApplicationPageNames.Xxx, routeData)`；<br>② 若使用新 RouteData 且含实验模式，需更新 `creationMode` `switch`；<br>③ 决定该页是否受设备能力开关限制（`GetCapabilityNavigationError`）及是否要求设备已连接（`RequiresDeviceConnection`，未连时自动重定向至 `DeviceConnection`）。 |
| 5 | **在 `Bootstrapper` 注册页面工厂分支** | `EGGtCSPlatform/Bootstrap/Bootstrapper.cs:537-539`（工厂分支）；无参页可先 `collection.AddTransient<XxxPageViewModel>()`（如 `Bootstrapper.cs:454-468`） | 在 `Func<ApplicationPageNames, object?, PageViewModel>` 的 `route switch` 中添加分支，校验 `routeData` 并构造 `XxxPageViewModel`。`PageFactory.GetPageViewModel` 直接委托给该 lambda（`MainApp/PageFactory.cs:6-10`）。 |
| 6 | **编写 PageViewModel** | `EGGtCSPlatform/ViewModels/Pages/PictureNamingPageViewModel.cs:20,41-55,392-400` | 继承 `PageViewModel(ApplicationPageNames.Xxx, "页面标题")`；放在 `EGGtCSPlatform.ViewModels.Pages` 命名空间，类名以 `ViewModel` 结尾（供 `ViewLocator` 反射匹配）。按需重写 `HeaderBadges`、`HeaderAction`、`CanGoBack`、`OnNavigatedFrom()`、`RequiresAsyncNavigation`、`PrepareToLeaveAsync()`、`UpdateExperimentIdentity(...)`；若持有定时器/CTS/音频/订阅，实现 `IDisposable`（`MainViewModel.DisposePage` 会在 `GoBack`/`GoHome` 时调用 `OnNavigatedFrom()` 和 `Dispose()`，`MainViewModel.cs:318-323`）。 |
| 7 | **编写 PageView（`.axaml` + `.axaml.cs`）** | `EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml:1-5`<br>`EGGtCSPlatform/Views/Pages/PictureNamingPageView.axaml.cs:16-20` | 命名空间与类名必须严格符合 `ViewLocator.cs:23-27` 规则：`.ViewModels.` → `.Views.` 且 `ViewModel` → `View`（即 `EGGtCSPlatform.Views.Pages.PictureNamingPageView` 对应 `EGGtCSPlatform.ViewModels.Pages.PictureNamingPageViewModel`）。根节点声明 `x:DataType="pages:XxxPageViewModel"` 以支持编译绑定。 |
| 8 | **配置页面顶部边距策略（如需要右侧通顶面板）** | `EGGtCSPlatform/ValueConverters/PageContentMarginConverter.cs:11-14` | `BasicView` 默认通过 `PageContentMarginConverter` 给页面顶部加 `44px` 外边距以避开 `68px` 页头；若新页面需要右侧面板通顶对齐页头（如电极页、包络训练页、图片命名页），必须把新 ViewModel 类型加入该转换器白名单，并在页面左侧主区自行加 `Margin="0,44,0,0"`。 |
| 9 | **接入入口页面触发跳转** | `EGGtCSPlatform/ViewModels/Pages/ElectrodeConfigurationPageViewModel.cs:173-177,1437-1438`<br>`EGGtCSPlatform/Views/Pages/ElectrodeConfigurationPageView.axaml:428-429` | 在上游页面 ViewModel 调用 `_router.Navigate...(...)`，并在上游 View 暴露入口控件。 |
| 10 | **补充单元测试与设计规范检查** | `EGGtCSPlatform.Tests/PictureNamingTests.cs:14-334`（页面 VM 单元测试）<br>`EGGtCSPlatform.Tests/MainViewModelNavigationTests.cs:386-421`（路由断连/能力守卫测试）<br>`EGGtCSPlatform.Tests/AxamlDesignResourceTests.cs:74-187`（字号与颜色资源门禁） | ① 编写 `XxxTests.cs` 覆盖路由校验、状态流转、离页清理；<br>② 在 `MainViewModelNavigationTests` 补充该路由的断连重定向/能力拦截用例（**注意：当前 `MainViewModelNavigationTests.cs:386-392` 尚未把 `PictureNaming` 和 `EnvelopeStimulation` 加入 `DisconnectedCommunicationRoutesAreRedirectedToDeviceConnection` 理论数据**）；<br>③ 确保新 `.axaml` 不含硬编码字号和未登记的 `#HEX` 色值，否则 `AxamlDesignResourceTests` 失败。 |
| 11 | **（可选）视觉验收宿主场景** | `EGGtCSPlatform.VisualTests/PictureNamingVisualApp.cs:21-262`<br>`EGGtCSPlatform.VisualTests/Program.cs:17-19` | 在 `EGGtCSPlatform.VisualTests` 新增 `*VisualApp` 并在 `Program.BuildAvaloniaApp` 注册 `--scenario=...` 分支。 |

### 1.2 最容易遗漏的步骤

1. **`ViewLocator` 命名强约定**（`ViewLocator.cs:23-27`）：只做 `.Replace(".ViewModels.", ".Views.").Replace("ViewModel", "View")`，无显式注册表。若把 View 放错目录/命名空间或类名不严格对称，运行时只会静默渲染 `Not Found: ...` 文本而编译不报错。
2. **`MainViewModel` 里的两处路由守卫**（`MainViewModel.cs:254-281`）：只加了 `Bootstrapper` 和 `Navigate` 重载、漏改 `GetCapabilityNavigationError` 和 `RequiresDeviceConnection`，会导致设备未连接或能力被禁用时仍能进入页面。另外 `creationMode` 提取（`MainViewModel.cs:177-184`）若未覆盖新 `RouteData`，会默认按 `AcquisitionAndStimulation` 检查能力，可能在单采集/单刺激模式下误拦截。
3. **`PageContentMarginConverter` 顶部 `44px` 偏移**（`ValueConverters/PageContentMarginConverter.cs:11-14`）：标准页面**不要**自己再加顶部 `44px` 边距，否则与页头间出现双重空隙；通顶双栏页面则**必须**登记到此转换器并在左栏自补 `Margin="0,44,0,0"`。
4. **`OnNavigatedFrom()` vs `IDisposable` 生命周期差异**（`MainViewModel.cs:229-231,296,312-323`）：前进压栈（`Navigate`）只调用 `OnNavigatedFrom()` **不调用** `Dispose()`；返回/回首页（`GoBack`/`GoHome`）才调用 `DisposePage`（`OnNavigatedFrom()` + `Dispose()`）。如果页面在 `OnNavigatedFrom()` 中直接 `Dispose()` 了不可复用资源（如 `PictureNamingPageViewModel.cs:392` 那样），但之后又可能从下游页面返回回来，就会出现已释放对象异常（PictureNaming 是终端页所以安全，中间页切忌照抄）。
5. **异步清理页面需同时重写两项**（`PageViewModel.cs:22-24`、`MainViewModel.cs:23-37`）：需要离页前异步停设备/保存时，必须同时设置 `RequiresAsyncNavigation => true` 与重写 `PrepareToLeaveAsync()`，否则 `MainViewModel.DeferNavigation` 不会等待。
6. **`AxamlDesignResourceTests` 门禁**（`AxamlDesignResourceTests.cs:73-187`）：新页面写死任意 `FontSize="14"` 或 `#XXXXXX`（即使只用一次）都会导致测试直接失败，且新页面不允许再往 `ExistingColors` 白名单追加。

---

## 2. 令牌使用统计（`DesignSystem/DesignTokens.axaml`）

### 2.1 统计脚本与范围

使用 Python 脚本解析 `EGGtCSPlatform/DesignSystem/DesignTokens.axaml` 中全部 `x:Key`（共 **179** 个令牌），并在 `Views/**/*.axaml`（36 个文件）、`Controls/**/*.axaml`（82 个文件）与 `App.axaml`（1 个文件），合计 **119 个 `.axaml` 文件**中按 `{StaticResource Key}` / `{DynamicResource Key}` / `ResourceKey="Key"` 精确匹配计数；同时额外核查了 `DesignTokens.axaml` 内部自引用及全项目 `.cs` 文件字符串引用，避免误判。

<details>
<summary>统计脚本（Python 3）</summary>

```bash
python3 - <<'EOF'
import os, re, xml.etree.ElementTree as ET
from collections import defaultdict

ROOT = "/Volumes/Mac 1/EEG-tES/desktop/EGGtCSPlatform"
XAML_NS = "{http://schemas.microsoft.com/winfx/2006/xaml}"
tokens_path = os.path.join(ROOT, "DesignSystem/DesignTokens.axaml")
tokens_text = open(tokens_path, encoding="utf-8").read()
tokens_tree = ET.parse(tokens_path).getroot()

tokens = [e.attrib[XAML_NS + "Key"] for e in tokens_tree if XAML_NS + "Key" in e.attrib]
axaml_files = [os.path.join(ROOT, "App.axaml")]
for d in ("Views", "Controls"):
    for dp, dn, fn in os.walk(os.path.join(ROOT, d)):
        dn[:] = [x for x in dn if x not in ("bin", "obj")]
        axaml_files.extend(os.path.join(dp, f) for f in fn if f.endswith(".axaml"))

texts = {os.path.relpath(p, ROOT).replace("\\", "/"): open(p, encoding="utf-8").read() for p in axaml_files}
for k in tokens:
    pat = re.compile(r'(?:\b(?:StaticResource|DynamicResource)\s+' + re.escape(k) + r'(?=[\s},"\'])|ResourceKey="' + re.escape(k) + r'")')
    hits = [(rp, len(pat.findall(t))) for rp, t in texts.items() if pat.search(t)]
EOF
```

</details>

### 2.2 引用次数为 0 的令牌（共 33 个）

在 `Views/`、`Controls/`、`App.axaml` 中引用均为 0，且在 C# 代码中引用也均为 0。按性质可分为两类：

- **A. 真正零引用（含 `DesignTokens.axaml` 内部也为 0，直接候选废弃，共 6 个）**：
  - `ProductPrimaryLight2`（`DesignTokens.axaml:8`，`SolidColorBrush`）
  - `ProductPrimaryLight3`（`DesignTokens.axaml:10`，`SolidColorBrush`）
  - `ProductPrimaryDark2`（`DesignTokens.axaml:14`，`SolidColorBrush`）
  - `ProductPrimaryDark3`（`DesignTokens.axaml:16`，`SolidColorBrush`）
  - `ProductPointTop`（`DesignTokens.axaml:83`，`SolidColorBrush`；`ElectrodePoint.axaml` 只用了对应的 `Color` 版 `ProductColorPointTop`）
  - `ProductPointBottom`（`DesignTokens.axaml:85`，`SolidColorBrush`；同上，只用了 `ProductColorPointBottom`）
- **B. 仅在 `DesignTokens.axaml` 内部用于构造同名 `SolidColorBrush` 的底层 `<Color>` 令牌（外部引用为 0，共 27 个）**：
  - `ProductColorPrimarySurface` (`:17`), `ProductColorPrimaryBorderSubtle` (`:19`), `ProductColorPrimarySelection` (`:21`), `ProductColorTextMuted` (`:25`), `ProductColorSurface` (`:27`), `ProductColorSurfaceSubtle` (`:29`), `ProductColorBorder` (`:31`), `ProductColorStimulusTile` (`:34`), `ProductColorStimulusParameterBorder` (`:38`), `ProductColorStimulusOptionBorder` (`:40`), `ProductColorStimulusDisabledText` (`:44`), `ProductColorStimulusDisabledInput` (`:46`), `ProductColorFeedbackError` (`:52`), `ProductColorFeedbackErrorSurface` (`:54`), `ProductColorFeedbackSuccessSurface` (`:56`), `ProductColorSelected` (`:58`), `ProductColorAnode` (`:60`), `ProductColorAnodeSurface` (`:62`), `ProductColorRoleSelected` (`:64`), `ProductColorExcellent` (`:66`), `ProductColorGood` (`:68`), `ProductColorMedium` (`:70`), `ProductColorPoor` (`:72`, 内部被 `ProductPoor` 和 `ProductTrainingAttention` 引用 2 次), `ProductColorBad` (`:74`), `ProductColorDangerSurface` (`:76`), `ProductColorDisabled` (`:78`), `ProductColorTabSurface` (`:80`)。
  - 注：这类 `<Color>` 令牌本身用于支撑 `SolidColorBrush` 复用（并满足 `Color` 类型属性需要），并非死代码；相比之下，94–166 行新增的大量 `SolidColorBrush` 已直接内联 `Color="#..."` 而不拆 `<Color>` 键。

### 2.3 仅被单个页面（单个 `Views/` 文件）使用的页面专属令牌（共 30 个）

| 令牌名 | 类型 | 定义位置 | 唯一引用文件（次数） | 备注 |
| --- | --- | --- | --- | --- |
| `ProductTrainingAttention` | SolidColorBrush | `DesignTokens.axaml:88` | `Views/Pages/EnvelopeStimulationPageView.axaml` (1) | |
| `ProductTrainingAttentionSurface` | SolidColorBrush | `DesignTokens.axaml:89` | `Views/Pages/EnvelopeStimulationPageView.axaml` (1) | |
| `ProductTrainingPlaybackWidth` | Double | `DesignTokens.axaml:92` | `Views/Pages/EnvelopeStimulationPageView.axaml` (1) | 另在 `Services/FontScaleService.cs:199` 被动态缩放 |
| `ProductTrainingChartAxis` | SolidColorBrush | `DesignTokens.axaml:158` | `Views/Pages/EnvelopeStimulationPageView.axaml` (2) | |
| `ProductTrainingChartBorder` | SolidColorBrush | `DesignTokens.axaml:159` | `Views/Pages/EnvelopeStimulationPageView.axaml` (2) | |
| `ProductConnectionErrorText` | SolidColorBrush | `DesignTokens.axaml:98` | `Views/Pages/DeviceConnectionPageView.axaml` (2) | |
| `ProductConnectionLabel` | SolidColorBrush | `DesignTokens.axaml:99` | `Views/Pages/DeviceConnectionPageView.axaml` (4) | |
| `ProductDebugDivider` | SolidColorBrush | `DesignTokens.axaml:115` | `Views/CommunicationDebugWindow.axaml` (3) | |
| `ProductElectrodeInstructionText` | SolidColorBrush | `DesignTokens.axaml:119` | `Views/Pages/ElectrodeConfigurationPageView.axaml` (5) | |
| `ProductCardRadius` | CornerRadius | `DesignTokens.axaml:183` | `Views/Pages/ElectrodeConfigurationPageView.axaml` (1) | 通用命名但仅电极页用了 1 次 |
| `ProductPanelPadding` | Thickness | `DesignTokens.axaml:185` | `Views/Pages/ElectrodeConfigurationPageView.axaml` (1) | 通用命名但仅电极页用了 1 次 |
| `ProductElectrodePanelRadius` | CornerRadius | `DesignTokens.axaml:186` | `Views/Pages/ElectrodeConfigurationPageView.axaml` (1) | |
| `ProductColorFormHoverBorder` | Color | `DesignTokens.axaml:124` | `Views/LoginWindow.axaml` (1) | 另在 `DesignTokens.axaml:125` 构造 `ProductFormHoverBorder` |
| `ProductColorFormValueText` | Color | `DesignTokens.axaml:126` | `Views/LoginWindow.axaml` (1) | 另在 `DesignTokens.axaml:127` 构造 `ProductFormValueText` |
| `ProductColorSurfaceTranslucent` | Color | `DesignTokens.axaml:148` | `Views/LoginWindow.axaml` (2) | 另在 `DesignTokens.axaml:149` 构造 `ProductSurfaceTranslucent` |
| `ProductPictureFixationMarker` | SolidColorBrush | `DesignTokens.axaml:130` | `Views/Pages/PictureNamingPageView.axaml` (2) | |
| `ProductPictureIncorrectBorder` | SolidColorBrush | `DesignTokens.axaml:131` | `Views/Pages/PictureNamingPageView.axaml` (2) | |
| `ProductPictureRampShadow` | BoxShadows | `DesignTokens.axaml:175` | `Views/Pages/PictureNamingPageView.axaml` (1) | |
| `ProductRunDetailText` | SolidColorBrush | `DesignTokens.axaml:136` | `Views/Pages/ExperimentRunPageView.axaml` (3) | |
| `ProductRunInfoBorder` | SolidColorBrush | `DesignTokens.axaml:138` | `Views/Pages/ExperimentRunPageView.axaml` (2) | |
| `ProductRunInfoSurface` | SolidColorBrush | `DesignTokens.axaml:139` | `Views/Pages/ExperimentRunPageView.axaml` (2) | |
| `ProductRunSettingsText` | SolidColorBrush | `DesignTokens.axaml:140` | `Views/Pages/ExperimentRunPageView.axaml` (3) | |
| `ProductRunSummaryLabel` | SolidColorBrush | `DesignTokens.axaml:142` | `Views/Pages/ExperimentRunPageView.axaml` (4) | |
| `ProductWaveformGuide` | SolidColorBrush | `DesignTokens.axaml:165` | `Views/Pages/ExperimentRunPageView.axaml` (2) | |
| `ProductSimulationControlSurface` | SolidColorBrush | `DesignTokens.axaml:144` | `Views/SimulationGeneratorWindow.axaml` (1) | |
| `ProductSimulationTextMuted` | SolidColorBrush | `DesignTokens.axaml:145` | `Views/SimulationGeneratorWindow.axaml` (2) | |
| `ProductSingleStimulusErrorText` | SolidColorBrush | `DesignTokens.axaml:146` | `Views/SingleStimulusExperimentDialogView.axaml` (2) | |
| `ProductSingleStimulusFieldBorder` | SolidColorBrush | `DesignTokens.axaml:147` | `Views/SingleStimulusExperimentDialogView.axaml` (2) | |
| `ProductToleranceFieldLabel` | SolidColorBrush | `DesignTokens.axaml:156` | `Views/ToleranceSubjectDialogView.axaml` (2) | |
| `ProductToleranceWarning` | SolidColorBrush | `DesignTokens.axaml:157` | `Views/Pages/ToleranceTestPageView.axaml` (2) | |

（补充：另有 **26 个**令牌仅被单个 `Controls/` 文件引用，如 `ProductFeatureCardSurface`→`IndexFeatureCard.axaml`、`ProductRunStimulationActive`→`RunStatusIndicator.axaml`、`ProductPointFontSize`/`ProductPointMultilineFontSize`/`ProductPointLineHeight`→`ElectrodePoint.axaml`、`ProductExperimentConfirmationShadow`→`ExperimentConfigurationDialog.axaml` 等。）

### 2.4 被引用最多的前 20 个令牌（Views + Controls + App.axaml）

| 排名 | 令牌键 | 引用次数 | 涉及文件数 | 色值 / 值 |
| --- | --- | ---: | ---: | --- |
| 1 | `ProductPrimary` | 156 | 67 | `#3941B6` |
| 2 | `ProductText` | 106 | 42 | `#232B38` |
| 3 | `ProductSurface` | 94 | 33 | `#FFFFFF` |
| 4 | `ProductTextMuted` | 75 | 24 | `#6B7D99` |
| 5 | `ProductPrimaryPressed` | 66 | 34 | `#3037A5` |
| 6 | `ProductPrimaryHover` | 63 | 37 | `#4C54C7` |
| 7 | `ProductStimulusInputBorder` | 43 | 16 | `#E2E8F2` |
| 8 | `ProductControlDisabledText` | 38 | 28 | `#C0C4CC` |
| 9 | `ProductPrimarySurface` | 37 | 29 | `#EEF0FF` |
| 10 | `ProductTrainingChip` | 35 | 26 | `#F5F7FA` |
| 11 | `ProductExcellent` | 26 | 18 | `#38A169` |
| 12 | `ProductPrimarySelection` | 26 | 21 | `#CCD0F7` |
| 13 | `ProductSurfaceSubtle` | 20 | 11 | `#F8FAFC` |
| 14 | `ProductDisabled` | 18 | 10 | `#AEB9CC` |
| 15 | `ProductControlDanger` | 17 | 7 | `#F56C6C` |
| 16 | `ProductBad` | 16 | 5 | `#E91919` |
| 17 | `ProductControlDivider` | 16 | 15 | `#E4E7ED` |
| 18 | `ProductStimulusDisabledText` | 15 | 8 | `#ACB7C8` |
| 19 | `ProductControlBorder` | 14 | 11 | `#DCDFE6` |
| 20 | `ProductStimulusTile` | 14 | 6 | `#FAFBFC` |

> 现象提示：排名第 7 的 `ProductStimulusInputBorder`（16 个文件引用）与第 10 的 `ProductTrainingChip`（26 个文件引用）已被全项目泛用为“通用浅灰边框”和“通用浅灰底色”，远超其原命名作用域。

---

## 3. 白名单迁移进度（`AxamlDesignResourceTests.cs`）

对 `EGGtCSPlatform.Tests/AxamlDesignResourceTests.cs:23-71` 中的 `ExistingColors` 常量执行脚本解析，并与 `DesignSystem/DesignTokens.axaml`（含 `<Color>`、`<SolidColorBrush>` 以及 `<BoxShadows>` 内的全部 `#HEX`）及 `App.axaml` 色值做归一化（大写、`#RGB`→`#RRGGBB`、`#FFRRGGBB`→`#RRGGBB`）比对：

- **白名单文件数**：**46** 个（其中 `Controls/` 下 25 个、`Views/` 下 21 个）。
- **白名单条目总数**：**144** 条 `(文件, 色值)` 记录。
- **白名单去重后色值数**：**144** 个（每条色值在白名单内均只出现 1 次，跨文件重复数为 **0**）。
- **已在 `DesignTokens.axaml` 中存在完全同色令牌的数量**：**0** 个（含比对 `BoxShadows` 内部色值仍为 **0**；比对 `App.axaml` 旧色值也为 **0**）。

**结论与解读**：
`AxamlDesignResourceTests.cs:22` 的注释（`// 单次使用的原有色值。每行记录文件和允许保留的一次性字面值。`）与代码现状完全一致——凡是曾经重复出现或与 `DesignTokens.axaml` 完全同色的字面量**已经全部迁移完毕**。剩余 144 个色值全部是历史遗留的单点一次色，**无法做零设计决策的等值替换**；若后续继续清理，需要做设计归并（近似色合并到语义令牌，例如 `#232B39` → `ProductText` `#232B38`、`#D9E1EF` / `#DDE5EF` / `#E0E7F2` → `ProductStimulusInputBorder` `#E2E8F2` 等），而新页面则被测试严格禁止引入任何硬编码 `#HEX`。

---

## 4. 字号、间距、圆角、字重的真实分布

统计范围：`EGGtCSPlatform/Views/**/*.axaml` + `EGGtCSPlatform/Controls/**/*.axaml`（共 118 个 `.axaml` 文件），通过 Python XML AST 遍历所有直接属性与 `<Setter Property="..." Value="..."/>`。

### 4.1 字号（`FontSize*` 资源）分布

`App.axaml:385-410` 共定义 26 个运行时缩放字号资源（另 `DesignTokens.axaml:179-180` 定义 2 个电极点字号）：

| 资源键 | 基准字号 | 引用次数 | 涉及文件数 | 资源键 | 基准字号 | 引用次数 | 涉及文件数 |
| --- | ---: | ---: | ---: | --- | ---: | ---: | ---: |
| `FontSize9` | 9 | 3 | 3 | `FontSize20` | 20 | 8 | 7 |
| `FontSize10` | 10 | 9 | 8 | `FontSize22` | 22 | 5 | 2 |
| `FontSize10_5` | 10.5 | **0** | 0 | `FontSize24` | 24 | 4 | 4 |
| `FontSize11` | 11 | 32 | 19 | `FontSize25` | 25 | 2 | 2 |
| `FontSize11_5` | 11.5 | 6 | 2 | `FontSize26` | 26 | 2 | 1 |
| `FontSize12` | 12 | **100** | 33 | `FontSize28` | 28 | **0** | 0 |
| `FontSize13` | 13 | 43 | 23 | `FontSize32` | 32 | 1 | 1 |
| `FontSize14` | 14 | **129** | 51 | `FontSize34` | 34 | 1 | 1 |
| `FontSize15` | 15 | 4 | 4 | `FontSize40` | 40 | 1 | 1 |
| `FontSize16` | 16 | 32 | 18 | `FontSize43` | 43 | **0** | 0 |
| `FontSize17` | 17 | 6 | 6 | `FontSize49` | 49 | 2 | 1 |
| `FontSize18` | 18 | 24 | 12 | `FontSize52` | 52 | 2 | 1 |
| `FontSize19` | 19 | 1 | 1 | `FontSize54` | 54 | 2 | 1 |

- **其他 FontSize 写法**：`{TemplateBinding FontSize}` (7)、`ProductPointFontSize` (1, `Controls/ElectrodePoint.axaml:46`)、`ProductPointMultilineFontSize` (1, `Controls/ElectrodePoint.axaml:115`)、`{Binding FontSize, ElementName=PART_TextBox}` (1)、`ControlContentThemeFontSize` (1)；**硬编码数字字号为 0**（受 `AxamlDesignResourceTests.FontSizesUseDynamicResources` 强约束）。
- **高频主梯度**：`FontSize14`（129，正文/控件默认） > `FontSize12`（100，辅助/标签/校验） > `FontSize13`（43，次要文本） > `FontSize16`（32，区块标题/弹窗标题） = `FontSize11`（32，极小标注） > `FontSize18`（24，面板大标题）。`FontSize10_5`、`FontSize28`、`FontSize43` 当前 0 引用。

### 4.2 `Spacing` / `Margin` / `Padding` 最常用的 15 个值

- **合并统计（Spacing + Margin + Padding）Top 15**：
  1. `8` — 90 次（S=90, M=0, P=0）
  2. `0` — 69 次（S=1, M=15, P=53）
  3. `{TemplateBinding Padding}` — 43 次（M=10, P=33）
  4. `16,0` — 43 次（M=34, P=9）
  5. `10` — 38 次（S=30, M=2, P=6）
  6. `12` — 36 次（S=31, M=2, P=3）
  7. `5` — 32 次（S=31, M=1, P=0）
  8. `4` — 30 次（S=26, M=0, P=4）
  9. `6` — 29 次（S=25, M=0, P=4）
  10. `20` — 28 次（S=7, M=6, P=15）
  11. `8,0` — 25 次（M=8, P=17）
  12. `16` — 18 次（S=9, M=2, P=7）
  13. `24` — 17 次（S=3, M=4, P=10）
  14. `0,0,8,0` — 16 次（M=16）
  15. `0,0,12,0` — 15 次（M=15）

- **分项 Top 15**：
  - **Spacing**：`8`(90), `5`(31), `12`(31), `10`(30), `4`(26), `6`(25), `16`(9), `20`(7), `3`(6), `2`(5), `7`(3), `24`(3), `15`(2), `18`(2), `1`(1)。
  - **Margin**：`16,0`(34), `0,0,8,0`(16), `0`(15), `0,0,12,0`(15), `{TemplateBinding Padding}`(10), `0,0,0,8`(8), `24,0,24,24`(8，主页面外边距), `8,0`(8), `0,0,0,14`(8), `0,6,0,0`(6), `0,24,0,0`(6), `20`(6), `0,4,0,0`(5), `24`(4), `85,0,0,0`(4)。
  - **Padding**：`0`(53), `{TemplateBinding Padding}`(33), `8,0`(17), `20`(15), `6,0`(11), `24`(10，卡片/弹窗内边距), `16,0`(9), `12,0`(8), `16`(7), `10,0`(6), `16,12`(6), `18,0`(6), `10`(6), `16,20`(6，页面主卡片内边距), `12,8`(5)。
  - **特别注意**：`App.axaml:192-218` 定义的 `SpacingXs`…`PagePaddingLast` 资源引用次数**全为 0**，实际页面全部使用数字字面量（4px 基准为主，夹杂 5/6/10/14）。

### 4.3 `CornerRadius` 分布及控件归属

| 值 | 次数 | 主要使用控件与场景 |
| --- | ---: | --- |
| `6` | 85 | **输入框/按钮主流圆角**：`StimulusNumericInput`(21)、`Button`(12)、`ControlTheme(Button)`(11，含弹窗/运行页/历史页按钮)、`Border` 内嵌卡片(11)、`HistoryComboBox`/`speech-field`(如 `HistoryControlThemes.axaml:100`、`SpeechTrainingStyles.axaml:153,184`)、`SpeechEndDialogView` 外框(1) |
| `{TemplateBinding CornerRadius}` | 42 | 控件模板内部转发（`Border`(27)、`ButtonSpinner`(4)、`ContentPresenter`(4) 等） |
| `8` | 34 | **主卡片 & 弹窗主流圆角**：主页面白底卡片（`StartExperimentPageView.axaml:117`、`StimulusConfigurationPageView.axaml:108`、`ExperimentRunPageView.axaml:285`、`ToleranceTestPageView.axaml:17`、`SpeechTrainingStyles.axaml:21`）、绝大多数弹窗外框（`ConfirmDialogView`、`BatchExportDialogView`、`BatchExportResultDialogView`、`BatchDeleteResultDialogView`、`DeviceConnectionDialogView`、`SingleStimulusExperimentDialogView`、`SpeechCopyDialogView`、`ExperimentConfigurationDialog`） |
| `4` | 33 | **小容器/次级按钮/历史分组卡/基础控件**：默认 `Button.axaml:106`、日期选择器 `DateSelectionPicker`(2)、分组行 `Border.history-group` (`HistoryStyles.axaml:73`)、部分弹窗输入框（`ToleranceSubjectDialogView.axaml:25,30`）、信息浅底块 |
| `5` | 19 | 局部微调圆角：运行页紧凑按钮/下拉框、`SpeechTrainingStyles.axaml:36,84` 默认按钮与下拉框、`RunPageCursorCheckBoxTheme` |
| `12` | 18 | **大圆角卡片 & 状态胶囊标签**：`DeviceConnectionPageView` 主卡(`:23`)、`ToleranceSubjectDialogView` 弹窗(`:9`)、顶栏连接状态胶囊（`BasicView.axaml:127,158`）、提示标签（`PictureNamingPageView.axaml:90`、`EnvelopeStimulationPageView.axaml:41`、`SpeechExperimentResultsPageView.axaml:83`） |
| `16` | 11 | 胶囊/电极面板/头像：`ElectrodePoint` 标签（`HistoryControlThemes.axaml:41`）、头像圆（`BasicView.axaml:191`）、音量胶囊（`EnvelopeStimulationPageView.axaml:46`）、告警条（`ToleranceTestPageView.axaml:55`）；另 `ProductElectrodePanelRadius=16` (`DesignTokens.axaml:186`) 用于电极页右面板 |
| `2` | 12 | 分页按钮（`HistoryPagination.axaml:19,24,27`）、复选框（`RunPageResultCheckBoxTheme`）、拖动柄/进度小块 |
| `10` | 10 | 次级展示框（如 `DeviceConnectionPageView.axaml:69`、`PictureNamingPageView.axaml:58`） |
| `0` | 7 | `ExperimentInputStyles.axaml:8` 的 `TextBox.experiment-input`、分段开关中段 |
| 资源键 | 12 | `ControlCornerRadius`(4)、`ProductCalendarPopupRadius`=4(4)、`ProductControlRadius`=6(2)、`ProductCardRadius`=12(1)、`ProductElectrodePanelRadius`=16(1) |
| 胶囊/全圆 (`14`/`15`/`17`/`18`/`25`/`999`) | 12 | 返回按钮(`18`, `BasicView.axaml:241`)、页头徽章(`17`, `BasicView.axaml:290`)、电极点(`25`, `ElectrodePoint.axaml`)、参数状态徽章(`999`, `StimulusParameterEditor.axaml:56`) |
| 单边圆角 (`8,8,0,0` / `4,0,0,4` 等) | 16 | 卡片顶栏、分段按钮首尾、ComboBoxItem 首尾、指示条 |

### 4.4 `FontWeight` 分布

| `FontWeight` 值 | 出现次数 | 典型用途 |
| --- | ---: | --- |
| `Medium` | 69 | 最常用强调字重：区块标题、弹窗标题、页签文字、指标数值、按钮文字 |
| `SemiBold` | 45 | 二级/卡片标题（`.heading`）、大数字指标（`.value`）、强调按钮 |
| `Normal` | 25 | 显式复位正文/次要文本（`BasicView`、页面根节点） |
| `Bold` | 20 | 电极页/设备设置页大标题（`FontSize18`/`22`）、二次确认弹窗标题 |
| `Regular` | 2 | 零星使用（与 `Normal` 等价） |
| `{Binding ...}` | 1 | `ListBoxItem` 模板绑定 |

---

## 5. 字号缩放机制（`IFontScaleService` / `FontScaleService`）

### 5.1 工作原理

- **接口与实现**：`IFontScaleService` 与 `FontScaleService` 同在 `EGGtCSPlatform/Services/FontScaleService.cs:16-204`，在 `Bootstrapper.cs:131` 注册为单例。
- **四档预设与倍率**（`Services/DisplayOptions.cs:3`、`Services/FontScaleService.cs:118-126`）：
  - `Small` = `0.85`（85%）
  - `Standard` = `1.0`（100%，默认）
  - `Large` = `1.15`（115%）
  - `ExtraLarge` = `1.30`（130%）
- **启动初始化与运行时切换**：
  1. 启动时 `Bootstrapper.cs:93-101` 从 `appsettings.json` 的 `Display.FontSizePreset` 读取预设；
  2. `App.axaml.cs:162` 调用 `services.GetRequiredService<IFontScaleService>().Initialize()`；
  3. 用户在「设备连接与设置」页点击四档 `RadioButton`（`Views/Pages/DeviceConnectionPageView.axaml:204-235` → `DeviceConnectionPageViewModel.cs:172-193`）调用 `ApplyAsync(preset)`，在 UI 线程执行 `ApplyApplicationResources`，并原子写入 `appsettings.json`（写失败则回滚 `CurrentPreset` 与资源，`FontScaleService.cs:110-115`）。
- **资源改写逻辑**（`Services/FontScaleService.cs:28-56,191-203`）：
  - 遍历静态数组 `BaseFontSizes`（精确对应 `App.axaml:385-410` 中的全部 26 个字号：`9, 10, 10.5, 11, 11.5, 12, 13, 14, 15, 16, 17, 18, 19, 20, 22, 24, 25, 26, 28, 32, 34, 40, 43, 49, 52, 54`），写入 `Application.Current.Resources["FontSize{...}"] = Math.Round(baseSize * scale, 3)`。
  - **额外唯一会缩放的非字号资源**：`resources["ProductTrainingPlaybackWidth"] = Math.Round(146 * Math.Max(1, scale), 3)`（`FontScaleService.cs:199`，仅放大不缩小，用于包络训练页播放区按钮宽）。

### 5.2 哪些会跟着缩放，哪些不会

| 项目 | 是否随字号缩放 | 证据与说明 |
| --- | --- | --- |
| `{DynamicResource FontSizeNN}`（在 `BaseFontSizes` 26 档内） | **是** | `FontScaleService.cs:197-198` 直接覆盖 `Application.Current.Resources` 键值，触发 Avalonia `DynamicResource` 实时更新。 |
| `{StaticResource FontSizeNN}` | **否（运行期切换不更新）** | `StaticResource` 只在 XAML 加载瞬间取值一次；若启动前已 `Initialize()`，仅反映启动档位，切换预设时不响应。 |
| 新造的未加入 `BaseFontSizes` 的 `FontSizeXX` | **否** | `FontScaleService` **不是**反射扫描 `App.axaml`，而是硬编码遍历 `BaseFontSizes` 数组（`FontScaleService.cs:28-56`）。 |
| `ProductPointFontSize` / `ProductPointMultilineFontSize` / `ProductPointLineHeight` | **否** | 定义在 `DesignTokens.axaml:179-181`，未在 `ApplyApplicationResources` 中更新（刻意保持头模点位几何稳定）。 |
| 写死像素的 `Width` / `Height` / `Padding` / `Margin` | **否** | 除 `ProductTrainingPlaybackWidth` 外，所有容器宽高、行高均不随字号缩放。 |
| `LineHeight` | **取决于写法** | 写死数字的（如 `EnvelopeStimulationPageView.axaml:91,151` `LineHeight="22"`、`SpeechEndDialogView.axaml:11` `LineHeight="24"`）**不缩放**，130% 档下会挤行；绑定 `{DynamicResource FontSize18}` / `{DynamicResource FontSize20}` 的（如 `PictureNamingPageView.axaml:107,113`、`ToleranceTestPageView.axaml:56`）**会跟着缩放**。 |

### 5.3 对新页面开发的直接影响

1. **所有正文/控件字号必须使用 `{DynamicResource FontSizeNN}`**（不能用 `StaticResource`，也不能硬编码数字，单测会拦截）。
2. **禁止随意新造不在 26 档内的 `FontSizeXX` 键**，否则必须同步修改 `FontScaleService.BaseFontSizes` 并在 `App.axaml` 声明。
3. **按钮/标签/表格行/徽章应使用 `MinHeight`（或 `Auto` 行高）替代死 `Height` + `Padding`**，避免 130% `ExtraLarge` 档下文字上下被裁剪（尤其是 `Height="24"`、`Height="32"` 配合 `FontSize14`/`16` 的容器，以及 `BasicView.axaml` 与各页面 `Grid RowDefinitions` 中的固定像素行）。
4. **设置 `LineHeight` 时不要写死像素**，需绑 `{DynamicResource FontSizeNN}` 或留默认自动行高；长文案尽量允许 `TextWrapping="Wrap"` 或配 `TextTrimming="CharacterEllipsis"` + `ToolTip.Tip`。

---

## 6. 全局样式 Classes 清单

通过脚本扫描全部 `.axaml` 中的 `<Style Selector="...">`，共提取出 **87 个**独立样式 Class。**关键事实：`App.axaml` 的 `<Application.Styles>` 中除了 `FluentTheme` 和 `DataGrid` 外，没有任何自定义 `<StyleInclude>`（`App.axaml:430-438`）！** 全局生效的 Classes 全部定义在 `App.axaml` 合并的 `Controls/*.axaml` 的 `ControlTheme` 内部，因此**仅对对应 `TargetType` 控件全局生效**；而 `muted`、`soft`、`heading`、`card`、`metric`、`value`、`page-tab` 等**全部不是全局 Class**！

### 6.1 重点询问的常用 Classes 核对表

| Class | 是否全局可用 | 实际定义位置 | 作用范围（谁引入了它） | 冲突/差异提示 |
| --- | --- | --- | --- | --- |
| `.muted` | **否（局部）** | ① `Views/Pages/SpeechTrainingStyles.axaml:15`<br>② `Views/Pages/SpeechExperimentResultsPageView.axaml:13`（覆写色）<br>③ `Views/Pages/ToleranceTestPageView.axaml:13`（独立定义） | 仅 5 个页面有效：引入 `SpeechTrainingStyles.axaml` 的 4 页（`EnvelopeStimulation`、`PictureNaming`、`SpeechExperimentResults`、`SpeechTrainingResults`）+ `ToleranceTestPageView` 自身 | **3 处定义互不一致**：`SpeechTrainingStyles` 用 `ProductTextMuted`+`FontSize13`；`SpeechExperimentResults` 改用 `ProductTrainingTextMuted`；`ToleranceTest` 写死 `#7B8EAB` 且不改字号！ |
| `.soft` | **否（局部）** | `Views/Pages/SpeechTrainingStyles.axaml:25` | 仅引入 `SpeechTrainingStyles.axaml` 的 4 个言语/命名页面 | `Border.soft`: `ProductStimulusTile` 背景、`CornerRadius=6`、`Padding=14` |
| `.heading` | **否（局部）** | ① `Views/Pages/SpeechTrainingStyles.axaml:11`<br>② `Views/Pages/ToleranceTestPageView.axaml:9` | 仅上述 4 页 + `ToleranceTestPageView` 自身 | 字号不一致：`SpeechTrainingStyles` 为 `FontSize17` SemiBold；`ToleranceTest` 为 `FontSize16` SemiBold |
| `.card` | **否（局部）** | ① `Views/Pages/SpeechTrainingStyles.axaml:19`<br>② `Views/Pages/ToleranceTestPageView.axaml:3` | 仅上述 4 页 + `ToleranceTestPageView` 自身 | 视觉语义不同：`SpeechTrainingStyles` 为白底无边框阴影卡（`CornerRadius=8, Padding=24, ProductCardShadow`）；`ToleranceTest` 为描边无阴影内嵌卡（`#E1EAF8, CornerRadius=6, Padding=16`） |
| `.metric` | **否（局部）** | ① `Views/Pages/PictureNamingPageView.axaml:11-12`（`Border.metric` + `StackPanel.metric`）<br>② `Views/Pages/SpeechExperimentResultsPageView.axaml:14`（`Border.metric`） | 各自仅在定义它的单个页面内有效 | 两页各自重写，Padding/Margin/CornerRadius 均不同 |
| `.value` | **否（局部）** | ① `Views/Pages/PictureNamingPageView.axaml:33`<br>② `Views/Pages/SpeechExperimentResultsPageView.axaml:17` | 各自仅在定义它的单个页面内有效 | 均为 `FontSize18` SemiBold，后者多 `Margin="0,8,0,0"` |
| `.page-tab` | **否（局部）** | `Views/Pages/StartExperimentPageView.axaml:76,79,82` | 仅 `StartExperimentPageView` 内部有效 | 配合 `.active`、`.page-tab-indicator`、`.history-selected`、`.tolerance-selected`（均局部） |

### 6.2 真正全局可用的 Classes（经 `App.axaml` 合并的 `ControlTheme` 内部定义）

仅当控件使用对应的默认（或显式指定）`ControlTheme` 时生效：

| 控件 / 文件 | 全局 Classes | 说明 |
| --- | --- | --- |
| `Button` / `IconButton`（`Controls/Button.axaml`、`Controls/IconButton.axaml`） | `.small`, `.smaller`, `.alert`, `.danger`, `.success`, `.subtle`, `.outline`, `.transparent`, `.active`, `.icon-only`, `.icon-outline` | 注意：`Controls/Button.axaml` **没有 `.primary`**，主按钮用的是 `.active`（`Button.axaml:298`）！一旦页面引入了 `SpeechTrainingStyles.axaml`，该文件的全局 `Button` 样式会覆盖圆角/背景并新增 `.primary`/`.start`/`.danger`（见第 12 节）。 |
| `Label`（`Controls/Label.axaml`） | `.h1`, `.h2`, `.sub1`, `.sub2`, `.success`, `.info`, `.warning`, `.alert`, `.danger`, `.error`, `.icon`, `.icon-only`, `.icon-outline`, `.subtle-hover` | 定义于 `Label.axaml:48-107` |
| `TextBlock`（`Controls/TextBlock.axaml`） | `.sub1`, `.success`, `.info`, `.warning`, `.alert`, `.danger`, `.error`, `.icon-outline`, `.experimentRunAction` | 定义于 `TextBlock.axaml:18-41` |
| `TextBox`（`Controls/TextBox.axaml`） | `.clearButton`, `.revealPasswordButton` | 定义于 `TextBox.axaml:323,349` |
| `ComboBox`（`Controls/ComboBox.axaml`） | `.logical-channel` | 定义于 `ComboBox.axaml:222` |
| `ListBox`（`Controls/ListBox.axaml`） | `.draggable` | 定义于 `ListBox.axaml:70` |
| `Slider`（`Controls/StimulusSliderTheme.axaml`） | `.compact` | 仅在使用 `Theme="{StaticResource StimulusSliderTheme}"` 时有效（`:56-60`） |
| `ElectrodeRoleButtonTheme`（`Controls/ElectrodeThemes.axaml`） | `.red`, `.blue` | 仅在使用 `ElectrodeRoleButtonTheme` 时有效（`:79-111`） |
| `ExperimentConfigurationDialog`（`Controls/ExperimentConfigurationDialog.axaml`） | `.confirmation-section-title`, `.confirmation-card`, `.confirmation-icon-tile` | 定义于模板内部 `Grid.Styles`（`:89-105`），外部不可用 |

### 6.3 跨多页复用的局部样式表（需显式 `<StyleInclude>`）

1. **`Controls/HistoryStyles.axaml`**（被 `StartExperimentPageView.axaml:114`、`ToleranceHistoryView.axaml:20`、`HistoryPagination.axaml:9` 引入）：以 `Grid.history-page` 为作用域前缀，提供 `.history-action`, `.history-primary`, `.history-danger`, `.history-muted`, `.history-count`, `.history-error`, `.history-success`, `.history-search`, `.history-table-header`, `.history-group`, `.history-group-header`, `.history-child-row`, `.calendar-text`。
2. **`Views/Pages/SpeechTrainingStyles.axaml`**（被 `EnvelopeStimulationPageView.axaml:26`、`PictureNamingPageView.axaml:10`、`SpeechExperimentResultsPageView.axaml:12`、`SpeechTrainingResultsPageView.axaml` 引入）：提供 `.heading`, `.muted`, `.card`, `.soft`, `.primary`, `.start`, `.danger`, `.speech-action`, `.speech-field`, `.speech-score`, `.scoreDisabled`, `.scoreEnabled`（且含裸 `TextBlock`、`Button`、`ComboBox`、`NumericUpDown` 选择器，会全局改变引入页的默认控件外观）。
3. **`Controls/ExperimentInputStyles.axaml`**（被 `StartExperimentPageView.axaml:112`、`ToleranceSubjectDialogView.axaml:3` 引入）：仅提供 `TextBox.experiment-input`（`Height=32, CornerRadius=0, ProductFormBorder`）。

---

## 7. 状态表现的现有写法与不一致点

| 状态 | 典型写法 1（文件:行号） | 典型写法 2（文件:行号） | 所用令牌 / 颜色 | 现有不一致之处 |
| --- | --- | --- | --- | --- |
| **加载中 / 忙碌** | **禁用交互 + 状态文案**：`ToleranceHistoryView.axaml:60,108` 将列表 `ScrollViewer` 设 `IsEnabled="{Binding !IsLoading}"`，分页栏传 `IsBusy="{Binding IsLoading}"`；`StartExperimentPageView.axaml:1018` 同理。<br>`ConfirmDialogView.axaml:200-223` 在 `Busy=true` 时隐藏操作按钮，原地切换为右对齐 `TextBlock`（`ProgressText="处理中..."`）。 | **专用进度/波纹控件**：<br>- `Controls/ImpedanceStatusList.axaml:57-63` 检测中用自定义 `controls:RadarWaveIndicator`；<br>- `PictureNamingPageView.axaml:108`、`SimulationGeneratorWindow.axaml:520`、`ApplicationUpdateWindow.axaml:87` 用 `ProgressBar`；<br>- `Controls/ElectrodeHead3D.cs:70` 直接 `new TextBlock { Text = "正在加载 3D 头模…", Foreground = Brush.Parse("#4148C5") }`。 | `ProductTextMetadata` (`ConfirmDialogView.axaml:220`)、`ProductPrimary` + `ProductStimulusInputBorder` (`PictureNamingPageView.axaml:108`)、`#4148C5`（C# 硬编码，`ElectrodeHead3D.cs:70`） | **无统一的加载中组件（无标准 Spinner/Skeleton）**：有的只禁控件并改文字，有的藏按钮换文案，有的用 `ProgressBar`，有的用自定义 `RadarWaveIndicator`，`ElectrodeHead3D.cs` 甚至在 C# 硬编码颜色。 |
| **空数据** | **插画 + 主副标题居中**：`Controls/ImpedanceStatusList.axaml:102-121`（`impedance-empty.png` + `FontSize14 ProductText` 标题 + `FontSize12 ProductTextMuted` 说明）；`Views/Pages/ToleranceTestPageView.axaml:80-86`（`tolerance-records-empty.png` + `.heading` + `.muted`）。 | **单行灰字**：`Views/Pages/DeviceConnectionPageView.axaml:160-167`（`FontSize13`, `ProductDeviceOptionText` "暂无已连接设备"）；`Views/Pages/SpeechExperimentResultsPageView.axaml:73,125`（`Classes="muted"` "尚无训练记录"）；`SpeechTrainingResultsPageView.axaml:333-334`。 | `ProductText` + `ProductTextMuted` / `ProductDeviceOptionText` / `ProductTrainingTextMuted` / `#7B8EAB` | 有的带插画双行引导，有的仅一行居中或左对齐灰字；空态次要文字令牌不统一（用了 4 种灰）。 |
| **校验错误** | **红底提示条 / 红底徽章**：<br>- `Controls/ImpedanceStatusList.axaml:124-139`：`Border`（`ProductDangerSurface` `#FFF1F0`、`CornerRadius="6"`）+ `TextBlock`（`FontSize12`, `ProductBad` `#E91919`）；<br>- `Controls/StimulusParameterEditor.axaml:51-85,143-148`：`^:error` 态将胶囊切为 `ProductFeedbackErrorSurface` (`#FDE8E8`) + `ProductFeedbackError` (`#E91919`)。 | **纯红字行内提示**：<br>- `StartExperimentPageView.axaml:707-711`（`Classes="history-error"` → `ProductFeedbackError`）；<br>- `ToleranceSubjectDialogView.axaml:32`（`ProductInlineErrorText` `#D64545`）；<br>- `SingleStimulusExperimentDialogView.axaml:121-128`（`ProductSingleStimulusErrorText` `#EE525C`）；<br>- `PhysicalChannelMappingPageView.axaml:69-76`（浅灰底 `ProductSurfaceSubtle` + `ProductTextSecondary` 灰字，非红字！）。 | `ProductBad`/`ProductFeedbackError` (`#E91919`)、`ProductInlineErrorText` (`#D64545`)、`ProductSingleStimulusErrorText` (`#EE525C`)、`ProductDangerSurface` (`#FFF1F0`)、`ProductFeedbackErrorSurface` (`#FDE8E8`) | **错误红令牌高度碎片化**（至少 5 种红色令牌 + 白名单硬编码）；部分使用 Avalonia `DataValidationErrors`（`TextBox.axaml:172`、`SpeechTrainingStyles.axaml:190`），但业务页面基本全靠手写 `IsVisible`+`TextBlock` 绑定 `ValidationText`/`ErrorText`，未统一。 |
| **禁用** | **显式语义禁用色（`Opacity=1`）**：<br>- `Controls/Button.axaml:148-152,313-317`：普通按钮文字 `ProductControlDisabledText`+边框 `ProductControlDisabledBorder`；`.active` 按钮底色 `ProductDisabled`；<br>- `SpeechTrainingStyles.axaml:145-151,162-167,228-245`：`Opacity="1"`，按钮切 `ProductStimulusDisabledText` 底白字，输入框切 `ProductStimulusBorder` 底保持深字。 | **直接降透明度**：<br>- `ConfirmDialogView.axaml:49-51`、`ElectrodeThemes.axaml:43-45`、`TrainingResultThemes.axaml:24`、`ExperimentRunPageView.axaml:190-192,249-251`：`Opacity="0.5"` 或 `0.55`；<br>- `HistoryStyles.axaml:37-39`、`SpeechTrainingStyles.axaml:70-72`：`Opacity="0.45"`；<br>- `PictureNamingPageView.axaml:32`：硬编码 `#ADB9CB` + `Opacity="1"`。 | `ProductDisabled` (`#AEB9CC`)、`ProductControlDisabledText` (`#C0C4CC`)、`ProductStimulusDisabledText` (`#ACB7C8`)、`ProductStimulusBorder` (`#ECF2F8`) | **两套完全不同的禁用策略并存**：一套是 `Opacity=0.45~0.55`，另一套刻意设 `Opacity=1` 改用灰色实底（言语训练视觉测试专门断言了禁用色与 `Opacity=1`，见 `VisualTests/README.md:127`）。 |
| **操作失败（错误提示）** | **行内错误文案 / 顶部告警条**：<br>- `DeviceConnectionPageView.axaml:190-196`（`ProductConnectionErrorText` `#C53B3B`）；<br>- `SpeechExperimentResultsPageView.axaml:52`（硬编码 `#DB493C`）；<br>- `ElectrodeConfigurationPageView.axaml:67-74`、`ExperimentRunPageView.axaml:280-283`（`ProductDeviceWarningSurface` `#FFE7E3` 顶部提示条）。 | **模态错误弹窗**：<br>- `Services/ExperimentRunErrorDialogService.cs:18-28` 与 `Bootstrapper.cs:560-572` 均通过 `DialogService.ShowDialog` 弹出 `ConfirmDialogViewModel(DialogKind.Error)`；<br>- `ConfirmDialogView.axaml:186-192` 内操作失败时保持弹窗打开并在 `StatusText` 显示 `ProductFeedbackError` 红字（如恢复出厂失败，`DeviceConnectionPageViewModelTests.cs:136-150`）；<br>- 致命/启动配置错误弹出独立 `ErrorWindow`（`App.axaml.cs:284,393`）。 | `ProductFeedbackError`、`ProductConnectionErrorText`、`ProductSingleStimulusErrorText`、`ProductDeviceWarningSurface`、`#DB493C` | 没有全局 Toast/Snackbar 机制；局部失败在页面内各放各的 `TextBlock`（颜色不统一），严重错误才弹 `ConfirmDialogViewModel(DialogKind.Error)`。 |

---

## 8. 弹窗模式

### 8.1 协作架构（`DialogService` + `IDialogProvider` + `DialogViewModel` + `DialogAdornerHost` + `ViewLocator`）

1. **宿主挂载**（`Views/Pages/MainView.axaml:31`、`Views/Pages/MainView.axaml.cs:20-53`）：
   - `MainView` 构造时创建 `DialogAdornerHost`，把它的 `DataContext` 绑定到 `MainView.DataContext`（即 `MainViewModel`），并通过 `AdornerLayer.SetAdorner(DialogAdornedRoot, dialogs)` 挂到根 `Grid` 的装饰层上。
   - 同时在根 `Grid` 设置 `dialogs:NativeContentModalState.IsBlocked="{Binding !!DialogStack.Count}"`（`MainView.axaml:31`、`Dialog/NativeContentModalState.cs:7-15`），用于弹窗打开时隐藏 3D WebView 原生子窗口防止穿透。
   - `MainView.axaml.cs:25-53` 在 `TopLevel.KeyBindings` 注册全局 `Esc` 快捷键，触发栈顶弹窗的 `OverlayDismissCommand`。
2. **数据栈与接口**（`Interfaces/IDialogProvider.cs:5-8`、`ViewModels/Pages/MainViewModel.cs:13,109-110`）：
   - `MainViewModel` 实现 `IDialogProvider`，持有 `ObservableCollection<DialogViewModel> DialogStack`，支持多层弹窗堆叠。
3. **打开与关闭时序**（`Dialog/DialogService.cs:16-53`、`ViewModels/DialogViewModel.cs:6-45`）：
   - 调用 `DialogService.ShowDialog(dialogProvider, dialogViewModel)`：
     1. 在 UI 线程（`Normal`）把 `dialogViewModel` 加入 `host.DialogStack`；
     2. 在 UI 线程（`Background`）调用 `dialogViewModel.Show()`（将 `IsDialogOpen = true`，触发入场动画）；
     3. `await dialogViewModel.WaitAsync()` 等待 `TaskCompletionSource<bool>`；
     4. 弹窗内部调用 `Close()` 后，`finally` 保证 `IsDialogOpen = false`，延迟 `DialogExitDuration = 200ms` 放完退场动画，再从 `DialogStack` 移除。
   - 设计期降级分支走 `DialogInjector`（`Dialog/DialogService.cs:55-73`、`Dialog/DialogInjector.cs`）。
4. **视图解析与动画**（`Dialog/DialogAdornerHost.axaml:35-96`、`ViewLocator.cs:16-40`、`App.axaml:10-12`）：
   - `DialogAdornerHost` 用 `ItemsControl` 渲染 `DialogStack`；每项包含全屏遮罩按钮 `Button#DialogOverlay`（绑定 `OverlayDismissCommand`）和居中的 `ContentControl#DialogContent`（`Content="{Binding}"`）。
   - `App.axaml` 注册了全局 `<local:ViewLocator />`，自动将 `EGGtCSPlatform.ViewModels.XxxDialogViewModel` 解析为 `EGGtCSPlatform.Views.XxxDialogView`。
   - 入场/退场动画由 `Grid.open` 控制（`DialogAdornerHost.axaml:49-80`）：遮罩 `Opacity 0 → 0.6`（0.1s），内容 `Opacity 0 → 1` + `translate(0, 10px) scale(0.96) → scale(1)`（0.1s CubicEaseOut）。

### 8.2 新增一个弹窗的步骤与文件

1. **新建 ViewModel**：`EGGtCSPlatform/ViewModels/XxxDialogViewModel.cs`，继承 `DialogViewModel`（若需禁点遮罩/Esc 关闭，重写 `AllowOverlayDismiss => false`，`DialogViewModel.cs:29`；关闭前逻辑可重写 `OnOverlayDismiss()`）。
2. **新建 View**：`EGGtCSPlatform/Views/XxxDialogView.axaml` + `.axaml.cs`，`x:DataType="vm:XxxDialogViewModel"`，命名与命名空间必须与 ViewModel 严格对称（无需在 `ViewLocator` 手动登记，也不强制在 `Bootstrapper` 注册——除非通过 DI 解析，现有 `Bootstrapper.cs:610` 仅注册了 `ConfirmDialogViewModel`）。
3. **调用方弹出**：注入 `DialogService` 与 `IDialogProvider`，直接 `await _dialogService.ShowDialog(_dialogProvider, dialogVm)`，结束后从 `dialogVm` 读取结果属性（如 `Confirmed`）。
4. **若为通用提示/确认/风险/错误**：直接复用 `ConfirmDialogViewModel(DialogKind.*)`（支持 `SecondaryConfirmation`/`Success`/`Error`/`Risk`、`OnConfirm` 异步回调及失败保活），无需新建弹窗。

### 8.3 弹窗尺寸、遮罩、圆角、阴影所用令牌（现状与分歧）

| 视觉维度 | 现状实现 | 文件与行号证据 |
| --- | --- | --- |
| **遮罩** | 统一由 `DialogAdornerHost` 提供：`Background="{DynamicResource DialogOverlay}"`（`App.axaml:234,289` `#000000`），打开态 `Opacity="0.6"` | `Dialog/DialogAdornerHost.axaml:18,74-76` |
| **尺寸** | 按内容复杂度分化（无统一尺寸档位令牌）：<br>- 紧凑/单刺激：`415 × MinHeight 328`（`SingleStimulusExperimentDialogView`）、`440` 宽（`SpeechCopyDialogView`）<br>- 标准确认/表单：`480 × 176` 外加 `Margin="20"`（`ConfirmDialogView`）、`480` 宽（`SpeechEndDialogView`）、`480 × 350`（`BatchExportDialogView`）、`520 × 328`（`DeviceConnectionDialogView`）<br>- 较宽结果/表单：`560 × 430`（`BatchExportResult`/`BatchDeleteResult`）、`599` 或 `800` 宽（`ExperimentConfigurationDialog`）、`640`（`MaxWidth=760`，`ToleranceSubjectDialogView`） | 见各 `Views/*DialogView.axaml` 与 `Controls/ExperimentConfigurationDialog.axaml:17,76` |
| **圆角** | **8px 为主流**（8 个弹窗：`Confirm`、`BatchExport`、`BatchExportResult`、`BatchDeleteResult`、`DeviceConnection`、`SingleStimulus`、`SpeechCopy`、`ExperimentConfiguration`）；例外：`SpeechEndDialogView.axaml:4` 为 `6`，`ToleranceSubjectDialogView.axaml:9` 为 `12`。 | 见上列文件 |
| **阴影** | **分歧明显**：<br>- 4 个弹窗使用 `BoxShadow="{DynamicResource ProductDialogShadow}"`（`0 8 20 0 #1A000000`，外层需留 `Margin="20"` 防裁切）：`ConfirmDialogView`、`BatchExportDialogView`、`BatchExportResultDialogView`、`BatchDeleteResultDialogView`；<br>- 1 个使用 `ProductExperimentConfirmationShadow`（`0 18 52 0 #550B1533`，外层 `Margin="32"`）：`ExperimentConfigurationDialog`；<br>- **5 个弹窗完全未设 `BoxShadow`**：`DeviceConnectionDialogView`、`SingleStimulusExperimentDialogView`、`SpeechCopyDialogView`、`SpeechEndDialogView`、`ToleranceSubjectDialogView`。 | `DesignTokens.axaml:171,173`；各 `*DialogView.axaml` |
| **内边距与底色** | 底色均为 `White`（或 `ProductSurface`）；内边距绝大多数为 `Padding="24"`（例外：`ToleranceSubjectDialogView.axaml:9` 为 `32`）。 | 各 `*DialogView.axaml` |

---

## 9. 页面的通用骨架

### 9.1 公共外壳与页头渲染机制（`MainView` → `BasicView`）

- 首页 `IndexView` 直接挂在 `MainView`（无公共页头，`MainViewModel.cs:91,315`）。
- 所有功能页统一由 `BasicView`（`Views/BasicView.axaml:37-349`）承载，三行网格 `RowDefinitions="64,68,*"`，背景为浅蓝紫渐变（`#EDF0F9` → `#F5F5FA`，`BasicView.axaml:38-43`）：
  1. **Row 0（`64px` 顶部白底 Banner，`BasicView.axaml:45-215`）**：左为 Logo 返回首页按钮（受 `CurrentPage.CanGoBack` 控制禁用），右为电池电量、设备连接状态胶囊、操作员头像。
  2. **Row 1（`68px` 页头栏，`BasicView.axaml:217-322`，`Margin="24,0"`）**：
     - **返回 + 页面标题**（`BasicView.axaml:232-270`）：半透明胶囊按钮，显示 `返回/{CurrentPage.PageTitle}`，点击执行 `GoBackCommand`，启用态绑定 `CurrentPage.CanGoBack`。
     - **页头徽章 `HeaderBadges`**（`BasicView.axaml:272-303`）：紧跟返回按钮右侧的 `ItemsControl`，绑定 `CurrentPage.HeaderBadges`，渲染为 `Height="34" CornerRadius="17"` 半透明胶囊（`ProductSurfaceTranslucent` + 白边框 + `FontSize13` `ProductTextMetadata`）。
     - **页头右侧自定义动作 `HeaderAction`**（`BasicView.axaml:306-321`）：位于 `Grid.Column="2"` 的 `ContentControl`，绑定 `CurrentPage.HeaderAction`。目前全项目**仅有 `ExperimentRunPageViewModel`** 重写了 `HeaderAction`（`ExperimentRunPageViewModel.cs:468` 返回 `this`），并在 `BasicView.axaml:312-320` 硬编码了 `DataTemplate` 渲染 `<controls:RunModeSelector />`。**若新页面要用 `HeaderAction`，需在 `BasicView.axaml:312` 增加对应 `DataTemplate`（或让 `ViewLocator` 可解析该对象类型）。**
  3. **Row 1 + Row 2（`PageContentHost`，`BasicView.axaml:324-348`）**：
     - `TransitioningContentControl` 跨 `Row="1"` 与 `Row="2"`，固定带 `Margin="0,24,0,0"`；
     - 内部 `ContentTemplate` 的 `Border` 通过 `PageContentMarginConverter`（`ValueConverters/PageContentMarginConverter.cs:11-14`）再加一层 `Margin`：
       - **默认页面**：`Margin="0,44,0,0"`（与外层 `24` 相加正好等于 `68px` 页头高度，内容紧贴页头下方开始）；
       - **3 个通顶双栏页面**（`ElectrodeConfigurationPageViewModel`、`EnvelopeStimulationPageViewModel`、`PictureNamingPageViewModel`）：`Margin="0"`，允许右侧面板向上顶到距顶栏 `24px` 处（与页头同高），左侧内容区则在页面内部自行加 `Margin="0,44,0,0"`。

### 9.2 四个主要页面根布局对比

| 页面 | `BasicView` 附加顶距 | 根 `UserControl` 属性 | 根容器结构与外边距 | 共同点与独特点 |
| --- | --- | --- | --- | --- |
| `StartExperimentPageView` (`Views/Pages/StartExperimentPageView.axaml:1-18,117-118`) | `44px` | `FontFamily=AlibabaPuHuiTi`, `Foreground=ProductText`, `d:1440×768` | 单张白底大卡片 `<Border Margin="24,0,24,24" Background="White" BoxShadow="ProductFormPanelShadow" CornerRadius="8">` → `<Grid RowDefinitions="56,*">`（顶部自建 Tab 栏 + 内容区） | **典型单卡页**；外边距 `24,0,24,24`（左右下均为 24），内含 3 个子 Tab（新建实验 / 历史记录 / 耐受度记录）。 |
| `StimulusConfigurationPageView` (`Views/Pages/StimulusConfigurationPageView.axaml:1-18,53-109`) | `44px` | `FontFamily=AlibabaPuHuiTi`, `Foreground=ProductText`, `d:1440×768` | `<Grid ColumnDefinitions="224,*">`：左列 `Margin="24,0,0,0"` 垂直导航列表 + 滑块指示条；右列 `TransitioningContentControl` → `ScrollViewer` → 白底卡 `<Border Margin="16,0,24,24" Padding="16,20,16,24" CornerRadius="8" BoxShadow="ProductCardShadow">` | **左侧导航 + 右侧滚动白卡**；左右外边距合起来仍是左 24 / 右 24 / 下 24，列间距 16。 |
| `ElectrodeConfigurationPageView` (`Views/Pages/ElectrodeConfigurationPageView.axaml:1-22,136-143`) | **`0`（白名单豁免）** | `FontFamily=AlibabaPuHuiTi`, `Foreground=ProductText`, `d:1440×768` | `<Grid>`（底层铺背景 SVG `Margin="0,44,0,0"`）→ `<Grid Margin="24,0,24,24" ColumnDefinitions="*,5,400">`：左列头模区自带 `Margin="0,44,0,0"`；中列可拖拽 `GridSplitter`；右列 `400px` 面板卡通顶（`CornerRadius=ProductElectrodePanelRadius(16)`, `Padding=ProductPanelPadding(16,20)`, `BoxShadow=ProductCardShadow`） | **通顶右侧面板 + 可拖拽分割线**；右侧卡片圆角用 `16` 而非其它页的 `8`。 |
| `ExperimentRunPageView` (`Views/Pages/ExperimentRunPageView.axaml:1-13,279-286`) | `44px` | **未在根节点声明 `FontFamily` 与 `Foreground`**，`d:1440×768` | `<DockPanel>`（顶部可选历史告警条 `Margin="24,0,24,8"`）→ `<Grid Margin="24,0,24,24" ColumnDefinitions="*,16,400">`：左列波形白卡（`CornerRadius=8, BoxShadow=ProductCardShadow`）+ 右列 `400px` 阶段/操作面板 | 唯一使用 `HeaderAction` 的页面；左右两列等高，均从页头下方 `44px` 开始；外边距仍为 `24,0,24,24`、列间距 `16`。 |

**总结**：
- **共同点**：没有额外的公共页面基类控件（全部是 `UserControl` 由 `BasicView` 托管）；绝大多数页面遵循**左右下 `Margin="24,0,24,24"`、栏间距 `16px`、主白卡 `CornerRadius="8"` + `ProductCardShadow`/`ProductFormPanelShadow`**。
- **差异点**：① `ExperimentRunPageView`、`DeviceConnectionPageView`、`PhysicalChannelMappingPageView` 漏设根节点 `FontFamily`/`Foreground`；② `DeviceConnectionPageView` 独自采用 `ProductSettingsBackground` 全屏底色 + 居中 `720px` 宽 `CornerRadius="12"` 卡片，偏离了 `BasicView` 渐变底 + 24px 满宽布局；③ `PhysicalChannelMappingPageView` 用了 `Margin="24"`（顶部多 24px）。

---

## 10. 页面后台代码（`.axaml.cs`）现状与划线建议

全项目 `Views/**/*.axaml.cs` 共 34 个文件，总计仅 **905 行**（绝大多数页面只有 8–13 行 `InitializeComponent()` 样板）。

### 10.1 最大的 7 个 View 后台代码审查

| 文件 | 行数 | 实际放了什么逻辑 | 合理性判定 |
| --- | ---: | --- | --- |
| `Views/CommunicationDebugWindow.axaml.cs` | 96 | ① 查找视觉树内 `ScrollViewer` 追踪用户是否滚动到底部（`_followLatest`）并自动滚动最新条目；② 点击复制按钮调用 `TopLevel.Clipboard`。 | **合理**（纯视觉树/滚动/系统剪贴板交互；仅剪贴板可按需抽象服务）。 |
| `Views/Pages/EnvelopeStimulationPageView.axaml.cs` | 94 | ① 监听 `ModeSelector.ContainerPrepared` + 订阅 VM `PropertyChanged` 动态启用/禁用 `ComboBoxItem`（`:14-48`）；② 滚轮事件转发 `model.ZoomVoice`/`ZoomStimulus`（`:56-70`）；③ `SizeChanged` 响应式重排 `AudioHeader` 网格（`:72-83`）；④ **`OnDetachedFromVisualTree` 调用 `model.OnNavigatedFrom()`（`:90-91`）**。 | ①②③ **基本合理**（① 也可改用 Item 模型属性 + `ItemContainerTheme` 绑定 `IsEnabled` 更纯净）；④ **应由导航框架统一管理**，但当前作为脱离视觉树兜底。 |
| `Views/Pages/ToleranceTestPageView.axaml.cs` | 82 | ① `Attached`/`Detached` 注册窗口级隧道键盘事件实现方向键去重调流与聚焦（`:20-69`）；② **`OnAttachedToVisualTree` 调用 `model.Resume()`（`:27-28`）**。 | ① **合理**（窗口级键盘去重/焦点属于 View 交互职责）；② 勉强可接受（因 `PageViewModel` 暂无 `OnNavigatedTo()` 生命周期钩子）。 |
| `Views/Pages/ElectrodeConfigurationPageView.axaml.cs` | 82 | ① 管理原生 3D WebView 控件 `ElectrodeHead3D` 的创建、重置与离页前同步销毁；② **沿视觉树向上扒取 `BasicViewModel` 和 `MainViewModel` 订阅 `PropertyChanging`（`:33-60`）**以在页面滑出动画前同步隐藏原生窗口。 | **因原生窗口句柄叠层限制而迫不得已**（属平台/视觉层职责，但直接反射视觉树耦合宿主 VM 较脆弱，规范中应仅限原生宿主控件特例）。 |
| `Views/LoginWindow.axaml.cs` | 64 | `OnWindowResized` 维持登录窗 `1440:900` 固定宽高比。 | **合理**（纯窗口几何行为）。 |
| `Views/Pages/PictureNamingPageView.axaml.cs` | 63 | ① 向 VM 注入 `WaitForPicturePresentationAsync` 回调，借助 Avalonia `ElementComposition` + `Compositor.RequestCompositionBatchCommitAsync()` 获取真实帧呈现时间戳（`:22-40`）；② 导出结果弹 `SaveFilePickerAsync` 写文件并回写 `vm.ResultMessage`（`:42-55`）；③ 复制设置调用 `Clipboard` 并回写 `vm.ResultMessage`（`:57-62`）。 | ① **非常合理且优雅**（通过委托反转依赖，VM 仍可纯单元测试）；②③ **应下沉到服务/VM**（`DialogService` 已封装文件选择，且 `vm.ResultMessage` 业务逻辑和文案拼接不应散落在 code-behind）。 |
| `Views/Pages/MainView.axaml.cs` | 54 | 挂载 `DialogAdornerHost` 到 `AdornerLayer`、绑定 `DataContext`、注册 `TopLevel` `Esc` 关闭弹窗快捷键。 | **合理**（纯基础设施壳层）。 |
| `Views/Pages/DeviceConnectionPageView.axaml.cs` | 51 | 订阅 `Connection.PropertyChanged` 并在 UI 线程触发 `RefreshDevices()`（`:30-50`）。 | **应移入 ViewModel**！这是典型的业务事件订阅，放在 View code-behind 会导致脱离 View 的 VM 单元测试测不到自动刷新，且易漏解绑。 |

### 10.2 规范划线建议

- **允许放在 `.axaml.cs` 的（仅限必须接触视觉树/渲染管线/窗口句柄的薄胶水）**：
  1. `InitializeComponent()`；
  2. 视觉树/渲染/窗口几何交互：焦点管理、`ScrollViewer` 滚动位置、响应宽度的布局切换、滚轮/隧道键盘事件转调 VM Command、`Compositor` 帧渲染回调（通过委托注入给 VM，参考 `PictureNamingPageView.axaml.cs:22-40`）、原生控件句柄生命周期；
  3. 必须在 `OnDetachedFromVisualTree` / `OnDataContextChanged` 中成对取消所有事件订阅与委托引用，防止内存泄漏。
- **禁止放在 `.axaml.cs` 的（必须放 ViewModel 或注入服务）**：
  1. 任何业务状态计算、文案拼装、验证规则、直接给 VM 状态属性赋业务提示（如 `vm.ResultMessage = ...`）；
  2. 订阅业务服务或 VM 属性变更来触发业务刷新（如 `DeviceConnectionPageView.axaml.cs` 的 `Connection.PropertyChanged`）；
  3. 文件读写、序列化、剪贴板/文件框业务编排（应统一经 `DialogService` 或专用 `I*Service` 注入到 VM，由 `[RelayCommand]` 驱动）。

---

## 11. 视觉测试与单元测试写法

### 11.1 `EGGtCSPlatform.VisualTests` 页面级视觉测试

- **本质**：不是 xUnit 工程，而是一个**独立的 Avalonia 桌面可执行程序**（`EGGtCSPlatform.VisualTests/EGGtCSPlatform.VisualTests.csproj`），直接继承正式应用的 `App`（共享全部 `App.axaml` 样式、资源与 `ViewLocator`），复用正式 `MainView` / `BasicView` / 页面 `View` / `ViewModel`，仅替换设备、时钟、持久化等外部依赖为内存或临时 SQLite 模拟实现。
- **典型页面级测试写法**（以 `EGGtCSPlatform.VisualTests/PictureNamingVisualApp.cs:21-262` 为例）：
  1. 继承 `App`，重写 `OnFrameworkInitializationCompleted()`；
  2. 设置 `desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown`，构造真实 `Window`（常为 `1440×900` 或 `1440×768`，另有 `1024×640` / `1000×650` 窄窗口检查）、`MainView`、`MainViewModel` 与定制 `PageFactory`；
  3. 在 `Run(...).WaitAsync(VisualTestOptions.Current.Timeout)` 中用代码模拟完整用户流程：通过 `GetVisualDescendants()` 查找控件、借助 `ButtonAutomationPeer` + `IInvokeProvider.Invoke()` 触发点击（`:243-247`），断言状态/可见性/布局边界（`Check(...)`）；
  4. 通过 `RenderTargetBitmap` 将 `root` 离屏渲染保存为 `.png`（`:248-255`）；
  5. 在 `Program.cs:14-58` 的 `BuildAvaloniaApp(string scenario)` 中注册 `--scenario=<name>` 映射分支。
- **运行方式**（见 `EGGtCSPlatform.VisualTests/README.md` 与 `Program.cs:78-104`）：
  - 命令格式：`dotnet run --project desktop/EGGtCSPlatform.VisualTests -- --scenario=<场景名> [--output-directory=<目录>] [--timeout-seconds=<秒>]`（或环境变量 `EGGTCS_VISUAL_SCENARIO`）。
  - 注意本机限制（如提示所述，若需在仓库内运行编译/测试，需通过包装脚本，当前审计只读未执行）。
- **输出位置**：
  - 默认输出到仓库根目录下 `TestArtifacts/`（`Program.cs:80-83`），可通过 `--output-directory=...` 覆盖。
  - 产物包含各状态 `.png` 截图；成功写入 `passed.txt`（或 `<Scenario>.passed.txt`）；失败写入 `error.txt`（或 `ExperimentRunPage.visual.error.txt`）。
- **通过标准**：
  - **进程退出码 `0` + 生成 `passed.txt` 且无 `error.txt`**，场景内所有布局尺寸/交互/状态/像素（部分场景如 `EnvelopeVisualApp` 会直接采样像素）硬断言全部通过，且未超时（默认 15s，复杂场景 30–120s）；截图供人工或对比复核（无自动像素 Diff 基线对比）。

### 11.2 `EGGtCSPlatform.Tests` 页面 ViewModel 单元测试惯用写法

结合 `MainViewModelNavigationTests.cs`、`PictureNamingTests.cs`、`StartExperimentPageViewModelTests.cs`、`DeviceConnectionPageViewModelTests.cs`、`FontScaleServiceTests.cs` 归纳：

1. **测试框架与风格**：xUnit（`[Fact]` / `[Theory]` + `[InlineData]`），测试类声明为 `public sealed class XxxTests`，位于 `EGGtCSPlatform.Tests` 根目录。
2. **手写轻量 Stub / Fake（不引入 Moq/NSubstitute）**：每个测试类内部定义 `private sealed class` 实现 `INavigationRouter`（如 `RecordingRouter` / `NullRouter`）、`IDialogProvider`、`IExperimentPersistenceService`、`IFontScaleService` 等，用属性记录路由参数或调用次数，避免重量级 Mock 框架。
3. **无 UI 线程依赖直接测 ViewModel**：直接 `using var model = new XxxPageViewModel(...)` 构造 VM，`Execute` / `await ExecuteAsync(null)` 调用 CommunityToolkit.Mvvm 生成的 `Command`，直接断言属性、集合、`CanExecute`、异常与释放幂等性（如 `StartExperimentPageViewModelTests.cs:79-86` 双次 `Dispose()`）。
4. **测试数据隔离**：涉及配置/数据库/文件时自建临时目录（如 `Directory.CreateTempSubdirectory` 或 `TemporaryDirectory : IDisposable`，见 `PictureNamingTests.cs:269`、`FontScaleServiceTests.cs:89-103`），并在 `finally`/`Dispose` 中清理；对话框测试可通过 `new DialogService(() => null)` 配合 `StubDialogProvider` 在纯内存完成。
5. **静态架构/设计规范守卫测试**：`AxamlDesignResourceTests.cs` 直接用 `XDocument.Load` 扫描全项目 `.axaml`，强制校验动态字号、色值资源化、Fluent Accent 覆盖、亮蓝语义隔离、禁止浅色控件混用旧深色令牌、禁止 `ControlTheme` 多重 `/template/` 选择器。

---

## 12. 废弃或冲突的东西（两套并存盘点与新页面选型建议）

| 领域 | 并存的旧/冲突做法 | 推荐的新页面做法 | 源码依据 |
| --- | --- | --- | --- |
| **颜色与间距令牌体系** | **`App.axaml:191-370` 旧深色令牌体系**（`PrimaryBackground` `#14172D`、`CardBackground` `#181b2e`、各种 `*Gradient`、`SpacingXs~Lg`、`CornerSm~Pill`、`PagePadding*`）。其中间距/圆角/PagePadding 资源已 **0 引用**；旧深色画刷仅残留在 `ErrorView`、未引用的 4 个旧控件及 4 个控件的 `<Design.PreviewWith>` 中。 | **一律使用 `DesignSystem/DesignTokens.axaml` 的 `Product*` 浅色语义令牌**（`ProductPrimary`、`ProductText`、`ProductTextMuted`、`ProductSurface`、`ProductSurfaceSubtle`、`ProductStimulusInputBorder`、`ProductExcellent`/`ProductFeedbackError` 等）。 | `App.axaml:7` 已固定 `RequestedThemeVariant="Light"`；`AxamlDesignResourceTests.cs:117-187,319-378` 强制禁止硬编码色值且禁止浅色共用控件使用旧深色令牌。 |
| **按钮样式（严重碎片化）** | 全项目竟并存 **25+ 个 `Button` ControlTheme 与样式**：<br>① 全局 `Controls/Button.axaml`（`CornerRadius=4`, 主按钮靠 `.active`，含 ElementPlus 风格 `.alert`/`.danger`/`.success`）；<br>② `Controls/HistoryControlThemes.axaml:8` 的 `ExperimentButtonTheme`（透明骨架按钮，靠外部 `Classes="history-action history-primary"` 或内联属性设样式）；<br>③ `Controls/StimulusFlatButtonTheme.axaml`（无边框平铺按钮）；<br>④ `Views/Pages/SpeechTrainingStyles.axaml:30-72,90-151`（裸 `Button` + `.primary`/`.start`/`.danger` + `.speech-action`）；<br>⑤ 运行页 6 个 `RunPage*ButtonTheme`、电极页 2 个 `Electrode*ButtonTheme`、弹窗各自重复抄写的 `DialogPrimaryButtonTheme` / `BatchExportPrimaryButtonTheme` / `ConnectionDialogPrimaryButtonTheme`。 | **新页面需在规范中收敛**：<br>- 普通新页面默认用 `Controls/Button.axaml` 或明确抽出一套全局 `ProductPrimaryButton` / `ProductSecondaryButton` / `ProductDangerButton`（`Height=32`, `CornerRadius=6`, `ProductPrimary`/`ProductSurface`+`ProductStimulusInputBorder`）；<br>- **避免**在非言语训练页引入 `SpeechTrainingStyles.axaml`（它的裸 `Button` 选择器会污染全局按钮）；<br>- **禁止**再在每个弹窗内部复制粘贴一遍 `DialogPrimaryButtonTheme`。 | 统计见上文第 4.3、6 节；`ConfirmDialogView.axaml:17`、`BatchExportDialogView.axaml:15`、`DeviceConnectionDialogView.axaml:40` 存在三份几乎相同的弹窗按钮主题拷贝。 |
| **输入框样式（5 套并存）** | ① 全局 `Controls/TextBox.axaml`（`BorderThickness=2`, `CornerRadius=ControlCornerRadius`, `ProductControlBorder`）；<br>② `Controls/FormInput.axaml`（`Height=60`, `CornerRadius=8`，仅登录页专用）；<br>③ `Controls/ExperimentInputStyles.axaml` 的 `.experiment-input`（`Height=32`, `CornerRadius=0`）；<br>④ `Controls/HistoryStyles.axaml:52` 的 `.history-search`（`Height=32`, `CornerRadius=6`, `ProductStimulusInputBorder`）；<br>⑤ 数值输入并存 `Controls/NumericUpDown.axaml`、`Controls/StimulusNumericInput.axaml`、`Controls/ExperimentDurationInput.axaml`、`SpeechTrainingStyles.axaml:183` 的 `NumericUpDown.speech-field`。 | - 文本表单输入：推荐统一对齐 1px 边框 + `CornerRadius="6"` + `ProductStimulusInputBorder` + 聚焦 `ProductPrimary`（或直接用全局 `TextBox` 并将 `ExperimentInputStyles` 的 `CornerRadius=0` 视为历史特例）；**不要**在业务页复用登录页专用的 `FormInput`（高 60px）。<br>- 带范围/步长/单位的数值输入：优先复用 `StimulusNumericInput`（支持步长对齐校验，见 `VisualTests/README.md:9-11`）；时长输入复用 `ExperimentDurationInput`。 | `Controls/FormInput.axaml` 仅被 `LoginWindow.axaml` 引用；`AxamlDesignResourceTests.cs:381-403` 专门保护了全局 `TextBox` 的 `ProductPrimary` 聚焦边框。 |
| **弹窗机制** | ① **主流程覆盖层弹窗**：`DialogService` + `DialogAdornerHost` + `DialogViewModel`（占全部业务弹窗 10/10）；<br>② **独立 OS 窗口**：`ErrorWindow`、`SingleInstanceWindow`、`ApplicationUpdateWindow`、`CommunicationDebugWindow`、`SimulationGeneratorWindow`；<br>③ **仅设计期降级**：`Dialog/DialogInjector.cs`。 | **所有业务模态弹窗一律使用 `DialogService` + `DialogViewModel`**；独立 `Window` 仅限启动前/崩溃/独立工具窗口；新代码无需直接调用 `DialogInjector`。 | `DialogAdornerHost` 支持 `NativeContentModalState` 自动避让 3D WebView，且有 `dialog-adorner` / `head3d-dialog` 视觉验收保障（`VisualTests/README.md:21-23,105`）。 |
| **局部公共 Class 命名冲突** | `.card`、`.heading`、`.muted`、`.primary`、`.danger`、`.active` 在不同样式表或页面内各自定义了不同视觉值（见第 6.1 节）。 | 新页面写私有样式时，要么显式带页面前缀（如 `.xxx-card`），要么先将通用 `.card`/`.heading`/`.muted` 提升并统一到全局样式后再复用；切勿假设 `.muted`/`.card` 在新页面开箱即用。 | 见第 6 节脚本统计与 `SpeechTrainingStyles.axaml` vs `ToleranceTestPageView.axaml` 对比。 |
| **彻底废弃/未使用的旧控件** | `Controls/HeaderBanner.axaml`、`Controls/SummaryCard.axaml`、`Controls/FilterButton.axaml`、`Controls/SortColumnHeader.axaml`、`Controls/SortMenuItem.axaml` —— 全项目外部引用均为 **0**，且内部仍使用旧深色令牌（`CardBackground`、`PrimaryHoverForeground` 等）。 | **禁止新页面引用**，可列入清理清单。 | 外部引用扫描脚本结果全为 0（均未合并进 `App.axaml`）。 |
| **言语结果页双实现并存** | 同一个 `ApplicationPageNames.SpeechTrainingResults` 枚举值在 `Bootstrapper.cs:583-600` 分发到两套页面：<br>- `SpeechExperimentResultsRouteData` → `SpeechExperimentResultsPageView`（新版多轮实验结果与对比分析）；<br>- `SpeechTrainingResultsRouteData` → `SpeechTrainingResultsPageView`（旧版单次训练结果，现仅作为 `SpeechExperimentResultsPageViewModel._detail` 复用或遗留路由）。 | 新页面若需做实验结果详情，参照新版 `SpeechExperimentResultsPageView`（含 `TrainingResultThemes.axaml`）模式，并做到**一枚举值对应一页面**，不要再复用同一枚举按 `routeData` 类型分叉两个 View。 | `Bootstrapper.cs:583-600`、`MainViewModel.cs:135-139`、`SpeechExperimentResultsPageViewModel.cs:155`。 |
| **字体图标双体系** | `App.axaml:376-382` 定义了 `Phosphor` / `PhosphorFill` / `Icon-FontFamily`，另有 6 个 `StreamGeometry`（`ClockIcon`…`SortIcon`）在 `Views`/`Controls` 中 **0 引用**；而所有新页面实际全面使用 `{SvgImage /Assets/Images/...}` 或内联 `<Path Data="..."/>`。 | 新页面图标优先使用 `{SvgImage /Assets/Images/...}`（SVG 资产），单色需随状态变色的小图标用 `<Path Data="..." Fill="{TemplateBinding Foreground}"/>`。 | `App.axaml:416-427` 的 6 个 `StreamGeometry` 引用全为 0；`Icon-FontFamily` 仅 2 处引用。 |

using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Media.TextFormatting;
using Avalonia.Threading;
using Avalonia.VisualTree;
using EGGtCSPlatform.Controls;
using EGGtCSPlatform.Services;
using EGGtCSPlatform.ViewModels;
using EGGtCSPlatform.ViewModels.Pages;
using EGGtCSPlatform.Views;

namespace EGGtCSPlatform.VisualTests;

public sealed class VisualTestApp : App
{
    private enum CaptureStage
    {
        WaitingForAutomaticSetup,
        SettlingAutomaticSetup,
        WaitingForTimingSetup,
        SettlingTimingSetup,
        SettlingExpandedMonitor,
        SettlingExpandedMonitorScrolled,
        WaitingForAcquisition,
        SettlingAcquisition,
        SettlingAmplitudeAxis,
        WaitingForManualStimulus,
        WaitingForStimulation,
        SettlingStimulation,
        WaitingForFinalAcquisition,
        WaitingForCompletion,
        SettlingCompletion,
        WaitingForResults,
        SettlingResults,
        SettlingResultDetails,
        Finished,
    }

    private ExperimentRunPageViewModel? _pageViewModel;
    private VisualExperimentRunService? _runService;
    private DispatcherTimer? _captureTimer;
    private DateTimeOffset _startedAt;
    private DateTimeOffset _settleStartedAt;
    private CaptureStage _captureStage;
    private int _axisCaptureIndex;
    private double _footerBottomBeforeScroll;

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            return;

        ResetArtifacts();
        desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        _pageViewModel = ExperimentRunVisualScenario.CreateViewModel(out _runService);
        var content = new BasicView
        {
            DataContext = new BasicViewModel(
                new VisualTestNavigationRouter(),
                _pageViewModel,
                CreateConnectedContext()
            ),
        };
        var window = new Window
        {
            Title = "时序与运行 - 自动截图验收",
            Width = VisualTestOptions.Current.Scenario.Contains("minimum") ? 1200 : 1440,
            Height = VisualTestOptions.Current.Scenario.Contains("minimum") ? 760 : 900,
            MinWidth = 1200,
            MinHeight = 760,
            WindowDecorations = WindowDecorations.None,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Content = content,
        };

        desktop.MainWindow = window;
        window.Closed += (_, _) => _pageViewModel?.Dispose();
        window.Opened += (_, _) => StartScenarioAndCapture(desktop, window, content);
    }

    private static DeviceSelectionContext CreateConnectedContext()
    {
        var context = new DeviceSelectionContext();
        context.SetConnectedDevice("simulator-default", "EGG/tCS Simulator", batteryPercent: 80);
        return context;
    }

    private void StartScenarioAndCapture(
        IClassicDesktopStyleApplicationLifetime desktop,
        Window window,
        Control content
    )
    {
        _startedAt = DateTimeOffset.UtcNow;
        _pageViewModel!.SelectModeCommand.Execute(ExperimentRunMode.Automatic);
        _captureStage = CaptureStage.WaitingForAutomaticSetup;

        _captureTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _captureTimer.Tick += (_, _) =>
        {
            try
            {
                AdvanceScenario(desktop, window, content);
            }
            catch (Exception exception)
            {
                _captureTimer.Stop();
                FailAndShutdown(desktop, exception.ToString());
            }
        };
        _captureTimer.Start();
    }

    private void AdvanceScenario(
        IClassicDesktopStyleApplicationLifetime desktop,
        Window window,
        Control content
    )
    {
        if (DateTimeOffset.UtcNow - _startedAt >= VisualTestOptions.Current.Timeout)
            throw new TimeoutException($"视觉验收场景在 {_captureStage} 阶段等待超时。");

        var viewModel = _pageViewModel!;
        switch (_captureStage)
        {
            case CaptureStage.WaitingForAutomaticSetup
                when viewModel.IsTimingSetup
                    && viewModel.IsAutomaticMode
                    && viewModel.IsCycleCountVisible
                    && viewModel.FooterPrimaryText == "开始自动运行"
                    && content.Bounds.Width >= 1200
                    && content.Bounds.Height >= 700:
                _settleStartedAt = DateTimeOffset.UtcNow;
                _captureStage = CaptureStage.SettlingAutomaticSetup;
                break;
            case CaptureStage.SettlingAutomaticSetup
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                ValidateHeaderLayout(content, viewModel);
                Capture(content, VisualTestOptions.Current.AutomaticSetupOutputPath);
                viewModel.SelectModeCommand.Execute(ExperimentRunMode.Manual);
                _captureStage = CaptureStage.WaitingForTimingSetup;
                break;
            case CaptureStage.WaitingForTimingSetup
                when viewModel.IsTimingSetup
                    && viewModel.FooterPrimaryText == "开始采集"
                    && content.Bounds.Width >= 1200
                    && content.Bounds.Height >= 700:
                _settleStartedAt = DateTimeOffset.UtcNow;
                _captureStage = CaptureStage.SettlingTimingSetup;
                break;
            case CaptureStage.SettlingTimingSetup
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                ValidateMonitorSections(content, impedanceExpanded: false);
                ValidateMonitorTelemetry(content, expectedVisible: false);
                ValidateMonitorButtons(content, expectedCount: 2);
                ValidateStatusIndicator(content, ExperimentRunStage.Standby);
                ValidateCollapsedTimingAreaVisible(content);
                _footerBottomBeforeScroll = ValidateFooterPinned(content);
                Capture(content, VisualTestOptions.Current.TimingSetupOutputPath);
                ToggleImpedanceSection(content);
                _settleStartedAt = DateTimeOffset.UtcNow;
                _captureStage = CaptureStage.SettlingExpandedMonitor;
                break;
            case CaptureStage.SettlingExpandedMonitor
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                ValidateMonitorSections(content, impedanceExpanded: true);
                ValidateFooterPinned(content, _footerBottomBeforeScroll);
                Capture(
                    content,
                    Path.Combine(
                        Path.GetDirectoryName(VisualTestOptions.Current.TimingSetupOutputPath)!,
                        "ExperimentRunPage.monitor-expanded.png"
                    )
                );
                ScrollDetailsToEnd(content, "RunMonitorScroll");
                _settleStartedAt = DateTimeOffset.UtcNow;
                _captureStage = CaptureStage.SettlingExpandedMonitorScrolled;
                break;
            case CaptureStage.SettlingExpandedMonitorScrolled
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                ValidateMonitorSections(content, impedanceExpanded: true);
                ValidateMonitorScrolledWithFixedFooter(content, _footerBottomBeforeScroll);
                Capture(
                    content,
                    Path.Combine(
                        Path.GetDirectoryName(VisualTestOptions.Current.TimingSetupOutputPath)!,
                        "ExperimentRunPage.monitor-expanded-scrolled.png"
                    )
                );
                ToggleImpedanceSection(content);
                FindMonitorControl<ScrollViewer>(content, "RunMonitorScroll").Offset = default;
                _captureStage = CaptureStage.WaitingForAcquisition;
                _ = viewModel.ExecuteFooterPrimaryCommand.ExecuteAsync(null);
                break;
            case CaptureStage.WaitingForAcquisition
                when viewModel.CurrentStage == ExperimentRunStage.Acquisition
                    && viewModel.HasWaveformData
                    && content.Bounds.Width >= 1200
                    && content.Bounds.Height >= 700:
                var activeChannel = viewModel.WaveformChannels[
                    Math.Min(1, viewModel.WaveformChannels.Count - 1)
                ];
                var timeSeconds = 1.37d;
                viewModel.IsFollowingLatest = false;
                viewModel.TimelineViewStart = 1.2d;
                viewModel.TimelineViewEnd = 1.55d;
                viewModel.WaveformHover.Update(activeChannel.ChannelId, timeSeconds);
                _settleStartedAt = DateTimeOffset.UtcNow;
                _captureStage = CaptureStage.SettlingAcquisition;
                break;
            case CaptureStage.SettlingAcquisition
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                ValidateMonitorSections(content, impedanceExpanded: false);
                ValidateMonitorTelemetry(content, expectedVisible: true);
                ValidateMonitorButtons(content, expectedCount: 1);
                ValidateStatusIndicator(content, ExperimentRunStage.Acquisition);
                Capture(content, VisualTestOptions.Current.AcquisitionOutputPath);
                if (
                    VisualTestOptions.Current.Scenario.Contains(
                        "waveform-axis",
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                {
                    _axisCaptureIndex = 0;
                    ConfigureAxisCapture(viewModel);
                    _settleStartedAt = DateTimeOffset.UtcNow;
                    _captureStage = CaptureStage.SettlingAmplitudeAxis;
                    break;
                }
                _captureStage = CaptureStage.WaitingForManualStimulus;
                _runService!.ContinueAfterAcquisition();
                break;
            case CaptureStage.SettlingAmplitudeAxis
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                ValidateAmplitudeAxisLayout(content);
                Capture(
                    content,
                    Path.Combine(
                        Path.GetDirectoryName(VisualTestOptions.Current.AcquisitionOutputPath)!,
                        $"ExperimentRunPage.axis-{_axisCaptureIndex}-{viewModel.DisplayRangeMicrovolts}.png"
                    )
                );
                if (++_axisCaptureIndex < viewModel.DisplayRangeOptions.Count + 3)
                {
                    ConfigureAxisCapture(viewModel);
                    _settleStartedAt = DateTimeOffset.UtcNow;
                    break;
                }
                viewModel.IsAllChannelsViewOpen = false;
                viewModel.SelectedLeadLayoutOption = viewModel.LeadLayoutOptions[0];
                viewModel.DisplayRangeMicrovolts = 200m;
                _captureStage = CaptureStage.WaitingForManualStimulus;
                _runService!.ContinueAfterAcquisition();
                break;
            case CaptureStage.WaitingForManualStimulus when viewModel.IsManualStimulusReady:
                _captureStage = CaptureStage.WaitingForStimulation;
                _ = viewModel.ExecuteFooterPrimaryCommand.ExecuteAsync(null);
                break;
            case CaptureStage.WaitingForStimulation when viewModel.IsStimulating:
                viewModel.IsFollowingLatest = false;
                viewModel.TimelineViewStart = 68d;
                viewModel.TimelineViewEnd = 73d;
                viewModel.WaveformHover.Clear();
                _settleStartedAt = DateTimeOffset.UtcNow;
                _captureStage = CaptureStage.SettlingStimulation;
                break;
            case CaptureStage.SettlingStimulation
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                ValidateMonitorSections(content, impedanceExpanded: false);
                ValidateStatusIndicator(content, ExperimentRunStage.Stimulation);
                Capture(content, VisualTestOptions.Current.StimulationOutputPath);
                _captureStage = CaptureStage.WaitingForFinalAcquisition;
                _runService!.ContinueAfterStimulation();
                break;
            case CaptureStage.WaitingForFinalAcquisition
                when viewModel.IsManualFinalAcquisitionReady:
                viewModel.IsFollowingLatest = true;
                _captureStage = CaptureStage.WaitingForCompletion;
                _ = viewModel.ExecuteFooterPrimaryCommand.ExecuteAsync(null);
                break;
            case CaptureStage.WaitingForCompletion when viewModel.IsCompleted:
                _settleStartedAt = DateTimeOffset.UtcNow;
                _captureStage = CaptureStage.SettlingCompletion;
                break;
            case CaptureStage.SettlingCompletion
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                ValidateMonitorSections(content, impedanceExpanded: false);
                ValidateStatusIndicator(content, ExperimentRunStage.Completed);
                Capture(content, VisualTestOptions.Current.CompletedOutputPath);
                _captureStage = CaptureStage.WaitingForResults;
                _ = viewModel.ExecuteFooterPrimaryCommand.ExecuteAsync(null);
                break;
            case CaptureStage.WaitingForResults when viewModel.IsResults:
                _settleStartedAt = DateTimeOffset.UtcNow;
                _captureStage = CaptureStage.SettlingResults;
                break;
            case CaptureStage.SettlingResults
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                Capture(content, VisualTestOptions.Current.ResultsOutputPath);
                ScrollDetailsToEnd(content, "ResultDetailsScroll");
                _settleStartedAt = DateTimeOffset.UtcNow;
                _captureStage = CaptureStage.SettlingResultDetails;
                break;
            case CaptureStage.SettlingResultDetails
                when DateTimeOffset.UtcNow - _settleStartedAt >= TimeSpan.FromMilliseconds(300):
                Capture(
                    content,
                    Path.Combine(
                        Path.GetDirectoryName(VisualTestOptions.Current.ResultsOutputPath)!,
                        "ExperimentRunPage.result-details.png"
                    )
                );
                _captureStage = CaptureStage.Finished;
                _captureTimer!.Stop();
                Environment.ExitCode = 0;
                _pageViewModel?.Dispose();
                window.Close();
                desktop.Shutdown(0);
                break;
        }
    }

    private static void ToggleImpedanceSection(Control content)
    {
        var toggle = FindMonitorControl<Button>(content, "ImpedanceSectionToggle");
        ((IInvokeProvider)new ButtonAutomationPeer(toggle)).Invoke();
    }

    private static void ValidateMonitorSections(Control content, bool impedanceExpanded)
    {
        var action = impedanceExpanded ? "收起" : "展开";
        if (
            !content.TryFindResource("ProductPrimary", out var resource)
            || resource is not ISolidColorBrush primary
        )
            throw new InvalidOperationException("运行监控缺少主题主色。");
        var toggle = FindMonitorControl<Button>(content, "ImpedanceSectionToggle");
        if (
            toggle.Content is not TextBlock label
            || label.Text != action
            || !label.IsEffectivelyVisible
            || label.Foreground is not ISolidColorBrush foreground
            || foreground.Color != primary.Color
        )
            throw new InvalidOperationException($"阻抗状态的{action}链接未正确显示或未使用主题主色。");

        var impedanceCard = FindMonitorControl<Border>(content, "ImpedanceSectionCard");
        if (
            impedanceCard.Background is null
            || impedanceCard.CornerRadius.TopLeft <= 0
            || impedanceCard.Padding.Left <= 0
        )
            throw new InvalidOperationException("阻抗状态缺少卡片容器样式。");

        if (
            FindMonitorControl<Panel>(content, "ImpedanceSectionDetails").IsEffectivelyVisible
            != impedanceExpanded
        )
            throw new InvalidOperationException($"阻抗状态未正确{(impedanceExpanded ? "展开" : "收起")}。");

        var stimulusSection = FindMonitorControl<StackPanel>(content, "StimulusSection");
        var stimulusDetails = FindMonitorControl<Grid>(content, "StimulusSectionDetails");
        if (
            !stimulusSection.Children.Contains(stimulusDetails)
            || stimulusSection.Background is not null
            || stimulusDetails.Background is not null
            || stimulusSection.GetVisualDescendants().OfType<Button>().Any()
        )
            throw new InvalidOperationException("刺激参数配置应直接显示文字与分隔线。");
        var visibleParameterLabels = stimulusDetails.Children.OfType<TextBlock>()
            .Where(text => text.IsEffectivelyVisible)
            .Select(text => text.Text)
            .ToArray();
        if (!visibleParameterLabels.Contains("配置参数：") || !visibleParameterLabels.Contains("波形参数："))
            throw new InvalidOperationException("刺激参数配置的两行内容未持续显示。");

        if (impedanceExpanded)
        {
            const char omega = '\u03A9';
            var acquisitionValue = FindMonitorControl<TextBlock>(content, "ImpedanceAcquisitionValue");
            var omegaRun = acquisitionValue.TextLayout.TextLines
                .SelectMany(line => line.TextRuns)
                .OfType<ShapedTextRun>()
                .FirstOrDefault(run => run.Text.Span.Contains(omega));
            var glyphRun = omegaRun?.GlyphRun;
            if (
                acquisitionValue.Text?.Contains(" kΩ", StringComparison.Ordinal) != true
                || glyphRun is null
                || !glyphRun.GlyphTypeface.FamilyName.StartsWith("Alibaba PuHuiTi 3.0", StringComparison.Ordinal)
                || !glyphRun.GlyphTypeface.CharacterToGlyphMap.TryGetGlyph(omega, out var omegaGlyph)
                || !glyphRun.GlyphInfos.Any(glyph => glyph.GlyphIndex == omegaGlyph)
            )
                throw new InvalidOperationException(
                    $"采集阻抗的 kΩ 未使用内置字体排版。文本：{acquisitionValue.Text}，实际字体：{glyphRun?.GlyphTypeface.FamilyName ?? "未排版"}。"
                );
        }
    }

    private static void ValidateMonitorButtons(Control content, int expectedCount)
    {
        var footer = FindMonitorControl<Grid>(content, "RunMonitorFooter");
        var buttons = footer.GetVisualDescendants().OfType<Button>()
            .Where(button => button.IsEffectivelyVisible)
            .ToArray();
        var expectedWidth = expectedCount == 1 ? footer.Bounds.Width : (footer.Bounds.Width - 16) / 2;
        if (buttons.Length != expectedCount)
            throw new InvalidOperationException($"运行监控应显示 {expectedCount} 个操作按钮。");
        foreach (var button in buttons)
        {
            if (
                Math.Abs(button.Bounds.Width - expectedWidth) > 0.5d
                || button.Bounds.Height != 32
                || button.CornerRadius != new CornerRadius(6)
            )
                throw new InvalidOperationException(
                    $"运行监控操作按钮尺寸异常。实际：{button.Bounds.Size}，圆角 {button.CornerRadius}。"
                );
        }
    }

    private static void ValidateStatusIndicator(Control content, ExperimentRunStage state)
    {
        var indicator = content.GetVisualDescendants().OfType<RunStatusIndicator>().Single();
        var artwork = FindMonitorControl<Image>(indicator, "PART_StandbyArtwork");
        var ringSurface = indicator.GetVisualDescendants().OfType<RunStatusRingSurface>().Single();
        var statusIcon = FindMonitorControl<TextBlock>(indicator, "PART_StatusIcon");
        var statusText = FindMonitorControl<TextBlock>(indicator, "PART_StatusText");
        var standby = state == ExperimentRunStage.Standby;
        var size = new Size(120, 120);
        if (
            indicator.State != state
            || indicator.Bounds.Size != size
            || artwork.IsEffectivelyVisible != standby
            || ringSurface.IsEffectivelyVisible == standby
            || statusIcon.IsEffectivelyVisible == standby
            || !statusText.IsEffectivelyVisible
            || (standby && (artwork.Source?.Size != size || artwork.Bounds.Size != size))
        )
            throw new InvalidOperationException($"运行状态圆环在 {state} 的素材、尺寸或文字显示异常。");
    }

    private static void ValidateCollapsedTimingAreaVisible(Control content)
    {
        var scroll = FindMonitorControl<ScrollViewer>(content, "RunMonitorScroll");
        var stagesList = FindMonitorControl<ItemsControl>(content, "TimingStagesList");
        var stagesOrigin =
            stagesList.TranslatePoint(default, scroll)
            ?? throw new InvalidOperationException("无法定位时序控制列表。");
        var visibleHeight =
            Math.Min(stagesOrigin.Y + stagesList.Bounds.Height, scroll.Viewport.Height)
            - stagesOrigin.Y;
        if (visibleHeight < 170d)
            throw new InvalidOperationException(
                $"默认收起状态下时序控制表格可视高度不足：visible={visibleHeight:0.#}, viewport={scroll.Viewport.Height:0.#}。"
            );
        if (
            content.Bounds.Height >= 850d
            && stagesOrigin.Y + stagesList.Bounds.Height > scroll.Viewport.Height + 1d
        )
            throw new InvalidOperationException(
                $"默认收起状态下 1440×900 窗口时序控制表格未完整显示：bottom={stagesOrigin.Y + stagesList.Bounds.Height:0.#}, viewport={scroll.Viewport.Height:0.#}。"
            );
    }

    private static double ValidateFooterPinned(Control content, double? expectedBottom = null)
    {
        var footer = FindMonitorControl<Grid>(content, "RunMonitorFooter");
        var origin =
            footer.TranslatePoint(default, content)
            ?? throw new InvalidOperationException("无法定位底部操作按钮区。");
        var bottom = origin.Y + footer.Bounds.Height;
        if (!footer.IsEffectivelyVisible || footer.Bounds.Height < 32d || bottom > content.Bounds.Height + 0.5d)
            throw new InvalidOperationException("底部操作按钮区未正常固定可见。");
        if (expectedBottom.HasValue && Math.Abs(bottom - expectedBottom.Value) > 0.5d)
            throw new InvalidOperationException(
                $"底部操作按钮位置发生偏移：expected={expectedBottom.Value:0.#}, actual={bottom:0.#}。"
            );
        return bottom;
    }

    private static void ValidateMonitorScrolledWithFixedFooter(Control content, double expectedBottom)
    {
        ValidateFooterPinned(content, expectedBottom);
        var scroll = FindMonitorControl<ScrollViewer>(content, "RunMonitorScroll");
        if (scroll.Extent.Height > scroll.Viewport.Height + 1d && scroll.Offset.Y <= 0.5d)
            throw new InvalidOperationException("展开后右侧栏未能正常向下滚动。");
        var stagesList = FindMonitorControl<ItemsControl>(content, "TimingStagesList");
        var stagesOrigin =
            stagesList.TranslatePoint(default, scroll)
            ?? throw new InvalidOperationException("滚动后无法定位时序控制列表。");
        if (stagesOrigin.Y + stagesList.Bounds.Height > scroll.Viewport.Height + 1d)
            throw new InvalidOperationException("滚动到底部后时序控制表格末尾仍不可见。");
    }

    private static void ValidateMonitorTelemetry(Control content, bool expectedVisible)
    {
        var lag = FindMonitorControl<TextBlock>(content, "WaveformDisplayLag");
        var statistics = FindMonitorControl<TextBlock>(content, "PacketStatisticsMonitor");
        if (lag.IsEffectivelyVisible != expectedVisible || statistics.IsEffectivelyVisible != expectedVisible)
            throw new InvalidOperationException("运行监控遥测的可见状态不正确。");
        if (
            expectedVisible
            && (lag.Text?.StartsWith("波形显示滞后 ", StringComparison.Ordinal) != true
                || statistics.Text?.StartsWith("接收 198 / 丢包 2", StringComparison.Ordinal) != true)
        )
            throw new InvalidOperationException("运行监控未显示延迟或丢包遥测。");
    }

    private static T FindMonitorControl<T>(Control content, string name)
        where T : Control =>
        content.GetVisualDescendants().OfType<T>().Single(control => control.Name == name);

    private void ConfigureAxisCapture(ExperimentRunPageViewModel viewModel)
    {
        var rangeCount = viewModel.DisplayRangeOptions.Count;
        viewModel.DisplayRangeMicrovolts =
            _axisCaptureIndex < rangeCount
                ? viewModel.DisplayRangeOptions[_axisCaptureIndex]
                : 2000m;
        if (_axisCaptureIndex >= rangeCount)
            viewModel.SelectedLeadLayoutOption = viewModel.LeadLayoutOptions[
                Math.Min(2, _axisCaptureIndex - rangeCount + 1)
            ];
        viewModel.IsAllChannelsViewOpen = _axisCaptureIndex == rangeCount + 2;
    }

    private void ValidateAmplitudeAxisLayout(Control content)
    {
        var channels = content
            .GetVisualDescendants()
            .OfType<EGGtCSPlatform.Controls.EegWaveformChannel>()
            .Where(channel => channel.IsEffectivelyVisible && channel.Bounds.Width > 0d)
            .ToArray();
        if (channels.Length == 0)
            throw new InvalidOperationException("没有可见波形通道用于刻度验收。");
        foreach (var channel in channels)
        {
            var descendants = channel.GetVisualDescendants().OfType<Control>().ToArray();
            var axis = descendants.Single(control =>
                control.GetType().Name == "WaveformAmplitudeAxis"
            );
            var plot = descendants.Single(control => control.Name == "PART_WaveformSurface");
            var axisOrigin = axis.TranslatePoint(default, channel)!.Value;
            var plotOrigin = plot.TranslatePoint(default, channel)!.Value;
            if (
                Math.Abs(plotOrigin.X - 86d) > 0.01d
                || Math.Abs(axisOrigin.X + axis.Bounds.Width - plotOrigin.X) > 0.01d
                || Math.Abs(axisOrigin.Y - plotOrigin.Y) > 0.01d
                || Math.Abs(axis.Bounds.Height - plot.Bounds.Height) > 0.01d
                || Math.Abs(plotOrigin.Y - 8d) > 0.01d
                || Math.Abs(channel.Bounds.Height - plotOrigin.Y - plot.Bounds.Height - 8d) > 0.01d
            )
                throw new InvalidOperationException("刻度区域未与原有绘图区边界对齐。");

            var expectedUnit = channel.ChannelId == _pageViewModel!.WaveformChannels[0].ChannelId;
            if (
                channel.ShowAmplitudeUnit != expectedUnit
                || !Equals(axis.GetType().GetProperty("ShowUnit")!.GetValue(axis), expectedUnit)
            )
                throw new InvalidOperationException("单位必须仅显示在第一个波形通道。");
        }
    }

    private static void Capture(Control content, string outputPath)
    {
        var width = Math.Max(1, (int)Math.Ceiling(content.Bounds.Width));
        var height = Math.Max(1, (int)Math.Ceiling(content.Bounds.Height));
        using var bitmap = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        bitmap.Render(content);
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        using var stream = File.Create(outputPath);
        bitmap.Save(stream, PngBitmapEncoderOptions.Default);
    }

    private static void ScrollDetailsToEnd(Control content, string name)
    {
        var scroll = content
            .GetVisualDescendants()
            .OfType<ScrollViewer>()
            .Single(x => x.Name == name);
        scroll.Offset = new Vector(0, scroll.Extent.Height);
    }

    private static void ValidateHeaderLayout(Control content, ExperimentRunPageViewModel viewModel)
    {
        var headerPanel = content
            .GetVisualDescendants()
            .OfType<StackPanel>()
            .Single(x => x.Name == "HeaderNavigationAndStatusPanel");
        var statusItems = content
            .GetVisualDescendants()
            .OfType<ItemsControl>()
            .Single(x => x.Name == "HeaderStatusItems");
        var headerAction = content
            .GetVisualDescendants()
            .OfType<ContentControl>()
            .Single(x => x.Name == "HeaderAction");

        if (!headerPanel.GetVisualChildren().Contains(statusItems))
            throw new InvalidOperationException(
                "返回按钮和顶部信息状态组未处于同一个 StackPanel。"
            );
        var badgeTexts = viewModel.HeaderBadges.Select(x => x.DisplayText).ToArray();
        if (
            badgeTexts.Length != 3
            || badgeTexts[0] != $"患者ID：{viewModel.RouteData.SubjectId}"
            || badgeTexts[1] != $"实验ID：{viewModel.RouteData.ExperimentId}"
            || badgeTexts[2] != "采集-刺激模式"
        )
            throw new InvalidOperationException("顶部实验信息徽章的顺序或文案不正确。");

        var panelOrigin =
            headerPanel.TranslatePoint(default, content)
            ?? throw new InvalidOperationException("无法定位顶部信息状态组。");
        var actionOrigin =
            headerAction.TranslatePoint(default, content)
            ?? throw new InvalidOperationException("无法定位顶部运行模式选择器。");
        if (panelOrigin.X + headerPanel.Bounds.Width > actionOrigin.X + 0.5d)
            throw new InvalidOperationException("顶部实验信息徽章与运行模式选择器发生重叠。");

        var modeText = statusItems
            .GetVisualDescendants()
            .OfType<TextBlock>()
            .Single(x => x.Text == "采集-刺激模式");
        if (modeText.Bounds.Width + 0.5d < modeText.DesiredSize.Width)
            throw new InvalidOperationException("顶部实验模式徽章被截断。");
    }

    private void FailAndShutdown(IClassicDesktopStyleApplicationLifetime desktop, string message)
    {
        WriteFailure(message);
        Environment.ExitCode = 1;
        _pageViewModel?.Dispose();
        desktop.MainWindow?.Close();
        desktop.Shutdown(Environment.ExitCode);
    }

    private static void WriteFailure(string message)
    {
        var errorPath = VisualTestOptions.Current.ErrorPath;
        var directory = Path.GetDirectoryName(errorPath)!;
        Directory.CreateDirectory(directory);
        File.WriteAllText(errorPath, message);
    }

    private static void ResetArtifacts()
    {
        foreach (
            var path in new[]
            {
                VisualTestOptions.Current.AutomaticSetupOutputPath,
                VisualTestOptions.Current.TimingSetupOutputPath,
                VisualTestOptions.Current.AcquisitionOutputPath,
                VisualTestOptions.Current.StimulationOutputPath,
                VisualTestOptions.Current.CompletedOutputPath,
                VisualTestOptions.Current.ResultsOutputPath,
                VisualTestOptions.Current.ErrorPath,
            }
        )
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}

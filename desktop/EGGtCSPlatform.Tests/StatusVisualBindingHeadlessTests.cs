using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using EGGtCSPlatform.Controls;
using EGGtCSPlatform.DeviceRuntime;
using EGGtCSPlatform.DeviceSdk;
using EGGtCSPlatform.Dialog;
using EGGtCSPlatform.Interfaces;
using EGGtCSPlatform.MainApp;
using EGGtCSPlatform.Services;
using EGGtCSPlatform.ViewModels;
using EGGtCSPlatform.ViewModels.Pages;
using EGGtCSPlatform.Views.Pages;
using Xunit;

namespace EGGtCSPlatform.Tests;

[Collection("HeadlessUi")]
public sealed class StatusVisualBindingHeadlessTests
{
    private static void OnUi(Action body) =>
        HeadlessStyleApp.SharedSession.Value.Dispatch(body, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

    private static Color ColorOf(IBrush? brush)
    {
        var solid = Assert.IsAssignableFrom<ISolidColorBrush>(brush);
        return solid.Color;
    }

    private static void FlushUi(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public void MultiTargetAllocationEditorSwitchesBadgeBetweenSuccessAndErrorColors()
    {
        OnUi(() =>
        {
            var capability = StimulusCapabilityProfile.FromOptions(
                new StimulationChannelOptions
                {
                    PhysicalChannelCount = 8,
                    FixedActivePhysicalChannelIds = [1, 2],
                    HdSelectableChannelCount = 4,
                    MultiTargetEnabled = true,
                }
            );
            var model = new StimulusConfigurationPageViewModel(
                new StimulusConfigurationRouteData("EXP-MT", "SUB-MT"),
                new StubNavigationRouter(),
                new DialogService(() => null),
                new StubDialogProvider(),
                capability
            );
            var multiTargetOption = model.CurrentConfiguration.ArrayOptions.Single(option =>
                option.Value is StimulusArrayMode.MultiTarget
            );
            model.CurrentConfiguration.SelectedArrayOption = multiTargetOption;

            var view = new StimulusConfigurationPageView { DataContext = model };
            var window = new Window { Width = 1440, Height = 900, Content = view };
            window.Show();
            try
            {
                FlushUi(window);
                var target = Assert.Single(model.CurrentConfiguration.Targets);
                var editor = view
                    .GetVisualDescendants()
                    .OfType<StimulationChannelAllocationEditor>()
                    .Single(item => item.IsVisible);
                editor.ApplyTemplate();
                FlushUi(window);

                var badge = editor
                    .GetVisualDescendants()
                    .OfType<Border>()
                    .Single(item => item.Name == "AllocationStatusBadge");
                var statusText = editor
                    .GetVisualDescendants()
                    .OfType<TextBlock>()
                    .Single(item => item.Name == "AllocationStatusText");
                var errorIcon = badge.GetVisualDescendants().OfType<Image>().Single();

                // 1. Valid allocation -> success surface (#EBF6EF) & text (#38A169), error icon hidden
                Assert.False(target.HasAllocationError);
                Assert.False(editor.HasError);
                Assert.Equal(Color.Parse("#EBF6EF"), ColorOf(badge.Background));
                Assert.Equal(Color.Parse("#38A169"), ColorOf(statusText.Foreground));
                Assert.False(errorIcon.IsVisible);

                // 2. Unbalanced selectable channel current -> error surface (#FDE8E8) & text (#E91919)
                var selectable = target.EnabledSelectableChannels.First();
                selectable.Current += target.CurrentIncrement;
                FlushUi(window);

                Assert.True(target.HasAllocationError);
                Assert.True(editor.HasError);
                Assert.Equal(Color.Parse("#FDE8E8"), ColorOf(badge.Background));
                Assert.Equal(Color.Parse("#E91919"), ColorOf(statusText.Foreground));
                Assert.True(errorIcon.IsVisible);

                // 3. Peak current below minimum distributable total -> remains error colors
                target.PeakCurrent = target.MinimumCurrent;
                FlushUi(window);

                Assert.False(target.CanDistributeSelectableCurrents);
                Assert.True(target.HasAllocationError);
                Assert.True(editor.HasError);
                Assert.Equal(Color.Parse("#FDE8E8"), ColorOf(badge.Background));
                Assert.Equal(Color.Parse("#E91919"), ColorOf(statusText.Foreground));
                Assert.True(errorIcon.IsVisible);

                // 4. Restoring valid peak current redistributes and switches back to success colors
                target.PeakCurrent = 0.50;
                FlushUi(window);

                Assert.False(target.HasAllocationError);
                Assert.False(editor.HasError);
                Assert.Equal(Color.Parse("#EBF6EF"), ColorOf(badge.Background));
                Assert.Equal(Color.Parse("#38A169"), ColorOf(statusText.Foreground));
                Assert.False(errorIcon.IsVisible);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void PhysicalChannelMappingSaveButtonSwitchesToDisabledAppearanceOnDuplicateChannels()
    {
        OnUi(() =>
        {
            var service = new InMemoryMappingService();
            var model = new PhysicalChannelMappingPageViewModel(service);
            var view = new PhysicalChannelMappingPageView { DataContext = model };
            var window = new Window { Width = 1440, Height = 900, Content = view };
            window.Show();
            try
            {
                FlushUi(window);
                var button = view
                    .GetVisualDescendants()
                    .OfType<Button>()
                    .Single(item => item.Name == "SaveMappingButton");
                button.Transitions = null;
                FlushUi(window);

                // Enabled state -> ProductPrimary (#3941B6) background & border, ProductSurface (#FFFFFF) text
                Assert.True(button.IsEffectivelyEnabled);
                Assert.Equal(Color.Parse("#3941B6"), ColorOf(button.Background));
                Assert.Equal(Color.Parse("#3941B6"), ColorOf(button.BorderBrush));
                Assert.Equal(Color.Parse("#FFFFFF"), ColorOf(button.Foreground));

                // Duplicate physical channel -> SaveCommand.CanExecute == false -> disabled styling
                var option1 = model.ChannelOptions.Single(option => option.Value == 1);
                model.Mappings[0].SelectedOption = option1;
                model.Mappings[1].SelectedOption = option1;
                FlushUi(window);

                Assert.False(model.SaveCommand.CanExecute(null));
                Assert.False(button.IsEffectivelyEnabled);
                Assert.Contains(":disabled", button.Classes);
                Assert.Equal(Color.Parse("#AEB9CC"), ColorOf(button.Background));
                Assert.Equal(Color.Parse("#AEB9CC"), ColorOf(button.BorderBrush));
                Assert.Equal(Color.Parse("#FFFFFF"), ColorOf(button.Foreground));

                var innerText = button.GetVisualDescendants().OfType<TextBlock>().Single();
                Assert.Equal(Color.Parse("#FFFFFF"), ColorOf(innerText.Foreground));

                // Resolve duplicate -> returns to ProductPrimary (#3941B6)
                model.Mappings[1].SelectedOption = model.ChannelOptions.Single(option =>
                    option.Value == 2
                );
                FlushUi(window);

                Assert.True(button.IsEffectivelyEnabled);
                Assert.Equal(Color.Parse("#3941B6"), ColorOf(button.Background));
                Assert.Equal(Color.Parse("#3941B6"), ColorOf(button.BorderBrush));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void PhysicalChannelMappingStatusTextUsesSemanticColorsForInvalidLoadFailureAndSuccess()
    {
        OnUi(() =>
        {
            // 1. Invalid configuration on load -> ProductFeedbackError (#E91919)
            var invalidService = new InMemoryMappingService
            {
                LoadValidationErrors = ["电极位置 F3 的物理通道必须为 1～32"],
            };
            var model = new PhysicalChannelMappingPageViewModel(invalidService);
            var view = new PhysicalChannelMappingPageView { DataContext = model };
            var window = new Window { Width = 1440, Height = 900, Content = view };
            window.Show();
            try
            {
                FlushUi(window);
                var statusText = view
                    .GetVisualDescendants()
                    .OfType<TextBlock>()
                    .Single(item => item.Name == "StatusTextBlock");

                Assert.True(model.HasStatusError);
                Assert.False(model.IsSaved);
                Assert.Contains("非法项", statusText.Text, StringComparison.Ordinal);
                Assert.Equal(Color.Parse("#E91919"), ColorOf(statusText.Foreground));

                // 2. Save failure -> ProductFeedbackError (#E91919)
                invalidService.SaveException = new UnauthorizedAccessException("配置文件只读");
                model.SaveCommand.Execute(null);
                FlushUi(window);

                Assert.True(model.HasStatusError);
                Assert.False(model.IsSaved);
                Assert.Contains("保存失败", statusText.Text, StringComparison.Ordinal);
                Assert.Equal(Color.Parse("#E91919"), ColorOf(statusText.Foreground));

                // 3. Save success -> ProductExcellent (#38A169)
                invalidService.SaveException = null;
                model.SaveCommand.Execute(null);
                FlushUi(window);

                Assert.False(model.HasStatusError);
                Assert.True(model.IsSaved);
                Assert.Equal("EEG采集物理通道映射已保存", statusText.Text);
                Assert.Equal(Color.Parse("#38A169"), ColorOf(statusText.Foreground));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public async Task DeviceConnectionBadgeSwitchesFromSuccessToNeutralColorsWhenDisconnected()
    {
        await using var runtime = new DeviceRuntimeBuilder().UseSimulation().Build();
        var device = await runtime.ConnectVerifiedAsync(
            new(
                new(new("sim"), "Simulation", null, null),
                new("simulator", "local", 0),
                "simulator"
            )
        );
        var model = new DeviceConnectionPageViewModel(
            new StubNavigationRouter(),
            runtime.Devices,
            new DeviceSelectionContext(),
            new DeviceConnectionNetworkContext(),
            new DialogService(() => null),
            new StubDialogProvider()
        );

        await HeadlessStyleApp.SharedSession.Value.Dispatch(
            async () =>
            {
                var view = new DeviceConnectionPageView { DataContext = model };
                var window = new Window { Width = 1280, Height = 800, Content = view };
                window.Show();
                try
                {
                    FlushUi(window);

                    // Connected state -> green success badge
                    var connectedBadge = view
                        .GetVisualDescendants()
                        .OfType<Border>()
                        .Single(item => item.Name == "ConnectionStateBadge");
                    var connectedDot = connectedBadge
                        .GetVisualDescendants()
                        .OfType<Ellipse>()
                        .Single(item => item.Name == "ConnectionStateDot");
                    var connectedText = connectedBadge
                        .GetVisualDescendants()
                        .OfType<TextBlock>()
                        .Single(item => item.Name == "ConnectionStateText");

                    Assert.Equal("已连接", connectedText.Text);
                    Assert.Equal(Color.Parse("#E7F7EF"), ColorOf(connectedBadge.Background));
                    Assert.Equal(Color.Parse("#C7ECD9"), ColorOf(connectedBadge.BorderBrush));
                    Assert.Equal(Color.Parse("#2EAD70"), ColorOf(connectedDot.Fill));
                    Assert.Equal(Color.Parse("#258A5B"), ColorOf(connectedText.Foreground));

                    // Disconnect device and refresh
                    await runtime.Devices.DisconnectAsync(device.Identity.DeviceId);
                    model.RefreshDevices();
                    FlushUi(window);

                    var disconnectedBadge = view
                        .GetVisualDescendants()
                        .OfType<Border>()
                        .Single(item => item.Name == "ConnectionStateBadge");
                    var disconnectedDot = disconnectedBadge
                        .GetVisualDescendants()
                        .OfType<Ellipse>()
                        .Single(item => item.Name == "ConnectionStateDot");
                    var disconnectedText = disconnectedBadge
                        .GetVisualDescendants()
                        .OfType<TextBlock>()
                        .Single(item => item.Name == "ConnectionStateText");

                    Assert.Equal("未连接", disconnectedText.Text);
                    Assert.Equal(Color.Parse("#F5F7FA"), ColorOf(disconnectedBadge.Background));
                    Assert.Equal(Color.Parse("#DCE5F1"), ColorOf(disconnectedBadge.BorderBrush));
                    Assert.Equal(Color.Parse("#6B7D99"), ColorOf(disconnectedDot.Fill));
                    Assert.Equal(Color.Parse("#6B7D99"), ColorOf(disconnectedText.Foreground));
                }
                finally
                {
                    window.Close();
                }
            },
            CancellationToken.None
        );
    }

    [Fact]
    public void TrnsSingleCurrentEditorSpansFullRowWidthAndHidesToleranceHintInDualAndHdModes()
    {
        OnUi(() =>
        {
            var capability = StimulusCapabilityProfile.FromOptions(
                new StimulationChannelOptions
                {
                    PhysicalChannelCount = 8,
                    FixedActivePhysicalChannelIds = [5],
                    HdSelectableChannelCount = 4,
                }
            );
            var model = new StimulusConfigurationPageViewModel(
                new StimulusConfigurationRouteData("EXP-TRNS", "SUB-TRNS"),
                new StubNavigationRouter(),
                new DialogService(() => null),
                new StubDialogProvider(),
                capability,
                applicationOptions: new ApplicationBehaviorOptions
                {
                    NavigationAnimationsEnabled = false,
                }
            );

            var view = new StimulusConfigurationPageView { DataContext = model };
            var window = new Window { Width = 1440, Height = 900, Content = view };
            window.Show();
            try
            {
                FlushUi(window);

                // Baseline tDCS DualChannel: two editors split the row evenly
                var tdcsEditors = view
                    .GetVisualDescendants()
                    .OfType<StimulusParameterEditor>()
                    .Where(editor => editor.IsVisible)
                    .ToArray();
                Assert.Equal(2, tdcsEditors.Length);
                var tdcsRow = Assert.IsType<Grid>(tdcsEditors[0].Parent);
                Assert.InRange(
                    Math.Abs(tdcsEditors[0].Bounds.Width - (tdcsRow.Bounds.Width - 16d) / 2d),
                    0d,
                    1.5d
                );
                Assert.Equal(string.Empty, tdcsEditors[0].InfoText);
                var tdcsInfoPanel = tdcsEditors[0]
                    .GetVisualDescendants()
                    .OfType<StackPanel>()
                    .Single(panel => panel.Name == "ParameterInfoPanel");
                Assert.False(tdcsInfoPanel.IsVisible);

                // Switch to tRNS DualChannel: single current editor fills the entire row width
                model.Modes.Single(m => m.Kind == StimulusKind.TRns).SelectCommand.Execute(null);
                FlushUi(window);

                var trnsDualEditor = Assert.Single(
                    view.GetVisualDescendants()
                        .OfType<StimulusParameterEditor>()
                        .Where(editor => editor.IsVisible)
                );
                var trnsDualRow = Assert.IsType<Grid>(trnsDualEditor.Parent);
                Assert.True(trnsDualRow.Bounds.Width > 500d);
                Assert.InRange(
                    Math.Abs(trnsDualEditor.Bounds.Width - trnsDualRow.Bounds.Width),
                    0d,
                    1.5d
                );
                Assert.Equal(string.Empty, trnsDualEditor.InfoText);
                var trnsDualInfoPanel = trnsDualEditor
                    .GetVisualDescendants()
                    .OfType<StackPanel>()
                    .Single(panel => panel.Name == "ParameterInfoPanel");
                Assert.False(trnsDualInfoPanel.IsVisible);

                // Switch to tRNS HD: current editor still spans full row width alongside HD editor below
                model.CurrentConfiguration.SelectedArrayOption =
                    model.CurrentConfiguration.ArrayOptions.Single(option =>
                        option.Value is StimulusArrayMode.Hd
                    );
                FlushUi(window);

                var trnsHdEditor = Assert.Single(
                    view.GetVisualDescendants()
                        .OfType<StimulusParameterEditor>()
                        .Where(editor => editor.IsVisible)
                );
                var trnsHdRow = Assert.IsType<Grid>(trnsHdEditor.Parent);
                Assert.InRange(
                    Math.Abs(trnsHdEditor.Bounds.Width - trnsHdRow.Bounds.Width),
                    0d,
                    1.5d
                );
                Assert.Equal(string.Empty, trnsHdEditor.InfoText);
                Assert.Single(
                    view.GetVisualDescendants()
                        .OfType<StimulationChannelAllocationEditor>()
                        .Where(editor => editor.IsVisible)
                );
            }
            finally
            {
                window.Close();
            }
        });
    }

    private sealed class InMemoryMappingService : IEegPhysicalChannelMappingService
    {
        public IReadOnlyList<string> LoadValidationErrors { get; set; } = [];
        public Exception? SaveException { get; set; }

        public EegPhysicalChannelMappingSnapshot Load() => new(32, [], LoadValidationErrors);

        public void Save(
            int physicalChannelCount,
            IReadOnlyList<EegPhysicalChannelMapping> mappings
        )
        {
            if (SaveException is not null)
                throw SaveException;
        }

        public string StoragePath => "in-memory-appsettings.json";
    }

    private sealed class StubDialogProvider : IDialogProvider
    {
        public ObservableCollection<DialogViewModel> DialogStack { get; } = [];
    }

    private sealed class StubNavigationRouter : INavigationRouter
    {
        public void Navigate(ApplicationPageNames route) { }

        public void Navigate(StartExperimentRouteData routeData) { }

        public void Navigate(StimulusConfigurationRouteData routeData) { }

        public void Navigate(ElectrodeConfigurationRouteData routeData) { }

        public void Navigate(ExperimentRunRouteData routeData) { }

        public void Navigate(ExperimentRerunRouteData routeData) { }

        public void GoBack() { }

        public void GoHome() { }
    }
}

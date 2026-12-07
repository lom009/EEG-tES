using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using EGGtCSPlatform.Controls;
using EGGtCSPlatform.Services;
using EGGtCSPlatform.ViewModels.Pages;
using Xunit;

namespace EGGtCSPlatform.Tests;

[Collection("HeadlessUi")]
public sealed class HdChannelAllocationHeadlessTests
{
    private sealed class HeadlessHostApp : App
    {
        public static Lazy<HeadlessUnitTestSession> SharedSession { get; } = new(() =>
            HeadlessUnitTestSession.StartNew(typeof(HeadlessHostApp))
        );

        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder
                .Configure<HeadlessHostApp>()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = true });

        public override void OnFrameworkInitializationCompleted() { }
    }

    private static void OnUi(Action body) =>
        HeadlessHostApp.SharedSession.Value.Dispatch(body, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

    private static void FlushUi(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static Color ColorOf(IBrush? brush)
    {
        var solid = Assert.IsAssignableFrom<ISolidColorBrush>(brush);
        return solid.Color;
    }

    private static void ClickButton(Button button)
    {
        if (!button.IsEffectivelyEnabled)
            return;
        var onClick = typeof(Button).GetMethod(
            "OnClick",
            BindingFlags.Instance | BindingFlags.NonPublic
        )!;
        onClick.Invoke(button, null);
    }

    private static StimulationChannelAllocationEditor CreateBoundEditor(
        object dataContext,
        string itemsPath,
        string selectFixedPath,
        string? hasErrorPath,
        string statusTextPath
    )
    {
        var editor = new StimulationChannelAllocationEditor { DataContext = dataContext };
        editor.Bind(
            StimulationChannelAllocationEditor.ItemsSourceProperty,
            new Binding(itemsPath)
        );
        editor.Bind(
            StimulationChannelAllocationEditor.SelectFixedCommandProperty,
            new Binding(selectFixedPath)
        );
        if (hasErrorPath is not null)
            editor.Bind(
                StimulationChannelAllocationEditor.HasErrorProperty,
                new Binding(hasErrorPath)
            );
        editor.Bind(
            StimulationChannelAllocationEditor.StatusTextProperty,
            new Binding(statusTextPath)
        );
        return editor;
    }

    private static (
        StimulusModeConfigurationViewModel Config,
        Window Window,
        StimulationChannelAllocationEditor Editor
    ) OpenHdEditor(int[] fixedChannelIds, StimulusKind kind = StimulusKind.TAcs)
    {
        var capability = StimulusCapabilityProfile.FromOptions(
            new StimulationChannelOptions
            {
                PhysicalChannelCount = 8,
                FixedActivePhysicalChannelIds = fixedChannelIds,
                HdSelectableChannelCount = 4,
            }
        );
        var config = new StimulusModeConfigurationViewModel(kind, capability);
        config.SelectedArrayOption = config.ArrayOptions.Single(option =>
            option.Value is StimulusArrayMode.Hd
        );

        var editor = CreateBoundEditor(
            config,
            nameof(StimulusModeConfigurationViewModel.PhysicalChannels),
            nameof(StimulusModeConfigurationViewModel.SelectFixedChannelCommand),
            nameof(StimulusModeConfigurationViewModel.HasAllocationError),
            nameof(StimulusModeConfigurationViewModel.AllocationStatusText)
        );
        var window = new Window { Width = 1200, Height = 300, Content = editor };
        window.Show();
        FlushUi(window);
        editor.ApplyTemplate();
        FlushUi(window);
        return (config, window, editor);
    }

    private static StimulationChannelAllocationItem FindItem(
        StimulationChannelAllocationEditor editor,
        int channelId
    ) =>
        editor
            .GetVisualDescendants()
            .OfType<StimulationChannelAllocationItem>()
            .Single(item => item.Label == $"CH{channelId}");

    private static ToggleButton FindToggle(StimulationChannelAllocationItem item) =>
        item.GetVisualDescendants().OfType<ToggleButton>().Single(btn => btn is not RadioButton);

    private static RadioButton FindFixedRadio(StimulationChannelAllocationItem item) =>
        item.GetVisualDescendants().OfType<RadioButton>().Single();

    private static StimulusNumericInput FindNumericInput(StimulationChannelAllocationItem item) =>
        item.GetVisualDescendants().OfType<StimulusNumericInput>().Single();

    [Fact]
    public void ClickingFifthSelectableChannelDoesNotDesyncToggleOrOverwriteCustomCurrents()
    {
        OnUi(() =>
        {
            var (config, window, editor) = OpenHdEditor([5]);
            try
            {
                var ch1 = config.PhysicalChannels.Single(c => c.PhysicalChannelId == 1);
                var ch2 = config.PhysicalChannels.Single(c => c.PhysicalChannelId == 2);
                var ch3 = config.PhysicalChannels.Single(c => c.PhysicalChannelId == 3);
                var ch4 = config.PhysicalChannels.Single(c => c.PhysicalChannelId == 4);
                var ch7 = config.PhysicalChannels.Single(c => c.PhysicalChannelId == 7);
                var ch8 = config.PhysicalChannels.Single(c => c.PhysicalChannelId == 8);

                ch3.Enabled = false;
                ch7.Enabled = true;
                FlushUi(window);

                ch1.Current = 0.80d;
                ch2.Current = 0.40d;
                ch4.Current = 0.40d;
                ch7.Current = 0.40d;
                FlushUi(window);
                Assert.True(config.IsAllocationValid);

                var ch3Item = FindItem(editor, 3);
                var ch7Item = FindItem(editor, 7);
                var ch8Item = FindItem(editor, 8);
                var ch3Toggle = FindToggle(ch3Item);
                var ch7Toggle = FindToggle(ch7Item);
                var ch8Toggle = FindToggle(ch8Item);
                var ch8Input = FindNumericInput(ch8Item);

                Assert.False(ch8Toggle.IsEffectivelyEnabled);
                Assert.False(ch3Toggle.IsEffectivelyEnabled);
                Assert.True(ch7Toggle.IsEffectivelyEnabled);

                var changeCount = 0;
                config.ConfigurationChanged += (_, _) => changeCount++;

                ClickButton(ch8Toggle);
                ClickButton(ch3Toggle);
                ch8.Enabled = true;
                FlushUi(window);

                Assert.Equal(0, changeCount);
                Assert.False(ch8.Enabled);
                Assert.False(ch8Item.IsChannelEnabled);
                Assert.False(ch8Toggle.IsChecked);
                Assert.False(ch8Input.IsEnabled);

                Assert.False(ch3.Enabled);
                Assert.False(ch3Item.IsChannelEnabled);
                Assert.False(ch3Toggle.IsChecked);

                Assert.Equal(0.80d, ch1.Current, 6);
                Assert.Equal(0.40d, ch2.Current, 6);
                Assert.Equal(0.40d, ch4.Current, 6);
                Assert.Equal(0.40d, ch7.Current, 6);

                ClickButton(ch7Toggle);
                FlushUi(window);
                Assert.Equal(3, config.EnabledSelectableChannelCount);
                Assert.True(ch3Toggle.IsEffectivelyEnabled);
                Assert.True(ch8Toggle.IsEffectivelyEnabled);
                Assert.Equal(
                    3,
                    editor
                        .GetVisualDescendants()
                        .OfType<StimulationChannelAllocationItem>()
                        .Where(item => item.CanToggle)
                        .Count(item => FindToggle(item).IsChecked == true)
                );

                ClickButton(ch3Toggle);
                FlushUi(window);
                Assert.True(ch3.Enabled);
                Assert.True(ch3Toggle.IsChecked);
                Assert.True(FindNumericInput(ch3Item).IsEnabled);
                Assert.Equal(4, config.EnabledSelectableChannelCount);
                Assert.False(ch8Toggle.IsEffectivelyEnabled);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void FixedChannelRadioButtonBindsCommandRendersActiveAndSwitchesBetweenCandidates()
    {
        OnUi(() =>
        {
            var (config, window, editor) = OpenHdEditor([1, 5]);
            try
            {
                var ch1 = config.PhysicalChannels.Single(c => c.PhysicalChannelId == 1);
                var ch5 = config.PhysicalChannels.Single(c => c.PhysicalChannelId == 5);
                var ch1Item = FindItem(editor, 1);
                var ch5Item = FindItem(editor, 5);
                var ch1Radio = FindFixedRadio(ch1Item);
                var ch5Radio = FindFixedRadio(ch5Item);

                Assert.NotNull(ch1Item.SelectFixedCommand);
                Assert.NotNull(ch1Radio.Command);
                Assert.NotNull(ch5Radio.Command);
                Assert.True(ch1Radio.IsEffectivelyEnabled);
                Assert.True(ch5Radio.IsEffectivelyEnabled);
                Assert.True(ch1Radio.IsChecked);
                Assert.False(ch5Radio.IsChecked);
                Assert.DoesNotContain(":disabled", ch1Radio.Classes);

                var activeSelectableTrack = FindToggle(FindItem(editor, 2))
                    .GetVisualDescendants()
                    .OfType<Border>()
                    .Single(border => border.Name == "PillTrack");
                var activeTrackColor = ColorOf(activeSelectableTrack.Background);
                Assert.NotEqual(Color.Parse("#AEB9CC"), activeTrackColor);

                var ch1Track = ch1Radio
                    .GetVisualDescendants()
                    .OfType<Border>()
                    .Single(border => border.Name == "PillTrack");
                var ch5Track = ch5Radio
                    .GetVisualDescendants()
                    .OfType<Border>()
                    .Single(border => border.Name == "PillTrack");
                Assert.Equal(activeTrackColor, ColorOf(ch1Track.Background));

                ClickButton(ch5Radio);
                FlushUi(window);

                Assert.False(ch1.IsSelectedFixed);
                Assert.True(ch5.IsSelectedFixed);
                Assert.False(ch1Radio.IsChecked);
                Assert.True(ch5Radio.IsChecked);
                Assert.Equal(activeTrackColor, ColorOf(ch5Track.Background));
                Assert.Equal(config.Current, ch5.Current, 6);
                Assert.Equal(4, config.EnabledSelectableChannelCount);

                ClickButton(ch1Radio);
                FlushUi(window);

                Assert.True(ch1.IsSelectedFixed);
                Assert.False(ch5.IsSelectedFixed);
                Assert.True(ch1Radio.IsChecked);
                Assert.False(ch5Radio.IsChecked);
                Assert.Equal(activeTrackColor, ColorOf(ch1Track.Background));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void SingleFixedChannelRadioButtonStaysActiveAndIdempotent()
    {
        OnUi(() =>
        {
            var (config, window, editor) = OpenHdEditor([5]);
            try
            {
                var ch5Item = FindItem(editor, 5);
                var ch5Radio = FindFixedRadio(ch5Item);
                var ch5Track = ch5Radio
                    .GetVisualDescendants()
                    .OfType<Border>()
                    .Single(border => border.Name == "PillTrack");

                var activeSelectableTrack = FindToggle(FindItem(editor, 1))
                    .GetVisualDescendants()
                    .OfType<Border>()
                    .Single(border => border.Name == "PillTrack");
                var activeTrackColor = ColorOf(activeSelectableTrack.Background);
                Assert.NotEqual(Color.Parse("#AEB9CC"), activeTrackColor);

                Assert.NotNull(ch5Item.SelectFixedCommand);
                Assert.NotNull(ch5Radio.Command);
                Assert.True(ch5Radio.IsEffectivelyEnabled);
                Assert.True(ch5Radio.IsChecked);
                Assert.DoesNotContain(":disabled", ch5Radio.Classes);
                Assert.Equal(activeTrackColor, ColorOf(ch5Track.Background));

                var changeCount = 0;
                config.ConfigurationChanged += (_, _) => changeCount++;
                ClickButton(ch5Radio);
                FlushUi(window);

                Assert.Equal(0, changeCount);
                Assert.True(ch5Radio.IsChecked);
                Assert.Equal(5, config.Targets.Single().SelectedFixedPhysicalChannelId);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void MultiTargetEditorsSwitchFixedChannelsIndependently()
    {
        OnUi(() =>
        {
            var capability = StimulusCapabilityProfile.FromOptions(
                new StimulationChannelOptions
                {
                    PhysicalChannelCount = 12,
                    FixedActivePhysicalChannelIds = [1, 8],
                    HdSelectableChannelCount = 4,
                    MultiTargetEnabled = true,
                }
            );
            var config = new StimulusModeConfigurationViewModel(StimulusKind.TAcs, capability);
            config.SelectedArrayOption = config.ArrayOptions.Single(option =>
                option.Value is StimulusArrayMode.MultiTarget
            );
            config.AddTargetCommand.Execute(null);

            var panel = new StackPanel { Spacing = 12 };
            var editors = config
                .Targets.Select(target =>
                    CreateBoundEditor(
                        target,
                        nameof(StimulusTargetConfigurationViewModel.Channels),
                        nameof(StimulusTargetConfigurationViewModel.SelectFixedChannelCommand),
                        null,
                        nameof(StimulusTargetConfigurationViewModel.BalanceText)
                    )
                )
                .ToArray();
            foreach (var targetEditor in editors)
                panel.Children.Add(targetEditor);

            var window = new Window { Width = 1200, Height = 600, Content = panel };
            window.Show();
            try
            {
                FlushUi(window);
                foreach (var targetEditor in editors)
                    targetEditor.ApplyTemplate();
                FlushUi(window);

                var secondTargetCh8Radio = FindFixedRadio(FindItem(editors[1], 8));
                ClickButton(secondTargetCh8Radio);
                FlushUi(window);

                Assert.Equal(1, config.Targets[0].SelectedFixedPhysicalChannelId);
                Assert.Equal(8, config.Targets[1].SelectedFixedPhysicalChannelId);
                Assert.True(FindFixedRadio(FindItem(editors[0], 1)).IsChecked);
                Assert.True(FindFixedRadio(FindItem(editors[1], 8)).IsChecked);
            }
            finally
            {
                window.Close();
            }
        });
    }
}

using System;
using System.Linq;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using EGGtCSPlatform.Controls;
using Xunit;

namespace EGGtCSPlatform.Tests;

// Real application styles, but no database, device or window services.
public sealed class HeadlessStyleApp : App
{
    public static Lazy<HeadlessUnitTestSession> SharedSession { get; } = new(() =>
        HeadlessUnitTestSession.StartNew(typeof(HeadlessStyleApp))
    );

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder
            .Configure<HeadlessStyleApp>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = true });

    public override void OnFrameworkInitializationCompleted() { }
}

[Collection("HeadlessUi")]
public sealed class DateSelectionPickerPopupTests
{
    private static void OnUi(Action<DateSelectionPicker, CalendarDatePicker, Popup> body) =>
        HeadlessStyleApp.SharedSession.Value.Dispatch(
            () =>
            {
                var field = new DateSelectionPicker { Width = 240 };
                var window = new Window { Content = field };
                window.Show();
                try
                {
                    Dispatcher.UIThread.RunJobs();
                    var picker = field.GetVisualDescendants().OfType<CalendarDatePicker>().Single();
                    picker.ApplyTemplate();
                    var popup = picker
                        .GetVisualDescendants()
                        .OfType<Popup>()
                        .Single(item => item.Name == "PART_Popup");
                    body(field, picker, popup);
                }
                finally
                {
                    window.Close();
                }
            },
            CancellationToken.None
        ).GetAwaiter().GetResult();

    [Fact]
    public void StockCalendarIsReplacedByTwoMonthPopup()
    {
        OnUi((_, _, popup) => Assert.IsType<CalendarPopup>(popup.Child));
    }

    [Fact]
    public void PopupKeepsSixPixelGapAndHighlightsToday()
    {
        OnUi(
            (_, picker, popup) =>
            {
                Assert.Equal(6d, popup.VerticalOffset);
                Assert.True(picker.IsTodayHighlighted);
            }
        );
    }

    [Fact]
    public void PickingADateInThePickerUpdatesTheFieldValue()
    {
        OnUi(
            (field, picker, _) =>
            {
                Assert.Null(field.SelectedDate);
                picker.SelectedDate = new DateTime(2026, 3, 15);
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(new DateTime(2026, 3, 15), field.SelectedDate);
            }
        );
    }

    [Fact]
    public void FieldValueShowsInThePickerAndTheTextBoxStaysReadOnly()
    {
        OnUi(
            (field, picker, _) =>
            {
                field.SelectedDate = new DateTime(2025, 12, 1);
                Assert.Equal(new DateTime(2025, 12, 1), picker.SelectedDate);
                var text = picker
                    .GetVisualDescendants()
                    .OfType<TextBox>()
                    .Single(item => item.Name == "PART_TextBox");
                Assert.True(text.IsReadOnly);
            }
        );
    }
}

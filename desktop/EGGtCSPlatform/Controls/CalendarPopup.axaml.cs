using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace EGGtCSPlatform.Controls;

public sealed partial class CalendarPopup : UserControl
{
    private readonly CalendarDatePicker _picker;
    private readonly Calendar _primaryMonth;
    private bool _synchronizingMonths;

    internal CalendarPopup(CalendarDatePicker picker, Calendar primaryMonth)
    {
        InitializeComponent();
        _picker = picker;
        _primaryMonth = primaryMonth;
        PrimaryMonthHost.Content = _primaryMonth;
        FollowingMonth.SelectionMode = CalendarSelectionMode.SingleDate;

        _primaryMonth.DisplayDateChanged += OnPrimaryMonthChanged;
        FollowingMonth.DisplayDateChanged += OnFollowingMonthChanged;
        FollowingMonth.KeyDown += OnFollowingMonthKeyDown;
        FollowingMonth.AddHandler(PointerReleasedEvent, OnFollowingMonthPointerReleased, RoutingStrategies.Tunnel);
        AddHandler(Button.ClickEvent, OnYearNavigation);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _synchronizingMonths = true;
        FollowingMonth.DisplayMode = CalendarMode.Month;
        FollowingMonth.SelectedDate = null;
        FollowingMonth.DisplayDateStart = _picker.DisplayDateStart;
        FollowingMonth.DisplayDateEnd = _picker.DisplayDateEnd;
        FollowingMonth.FirstDayOfWeek = _picker.FirstDayOfWeek;
        FollowingMonth.IsTodayHighlighted = _picker.IsTodayHighlighted;
        FollowingMonth.BlackoutDates.Clear();
        foreach (var range in _primaryMonth.BlackoutDates)
            FollowingMonth.BlackoutDates.Add(range);
        FollowingMonth.SelectedDate = _picker.SelectedDate;
        _synchronizingMonths = false;
        ShowMonths(_primaryMonth.DisplayDate);
    }

    private void OnPrimaryMonthChanged(object? sender, CalendarDateChangedEventArgs e)
        => ShowMonths(_primaryMonth.DisplayDate);

    private void OnFollowingMonthChanged(object? sender, CalendarDateChangedEventArgs e)
        => ShowMonths(ShiftMonths(FollowingMonth.DisplayDate, -1));

    private void ShowMonths(DateTime leftMonth)
    {
        if (_synchronizingMonths)
            return;

        var firstMonth = MonthStart(_picker.DisplayDateStart ?? DateTime.MinValue);
        var lastMonth = MonthStart(_picker.DisplayDateEnd ?? DateTime.MaxValue);
        var hasFollowingMonth = lastMonth > firstMonth;
        var lastLeftMonth = hasFollowingMonth ? lastMonth.AddMonths(-1) : lastMonth;
        var anchor = MonthStart(leftMonth);
        anchor = anchor < firstMonth ? firstMonth : anchor > lastLeftMonth ? lastLeftMonth : anchor;

        _synchronizingMonths = true;
        if (MonthStart(_primaryMonth.DisplayDate) != anchor)
        {
            // A display range can begin after the first day of its first month.
            _primaryMonth.SetCurrentValue(
                Calendar.DisplayDateProperty,
                _picker.DisplayDateStart is { } start && anchor < start ? start : anchor
            );
        }
        FollowingMonth.IsVisible = hasFollowingMonth;
        if (hasFollowingMonth && MonthStart(FollowingMonth.DisplayDate) != anchor.AddMonths(1))
            FollowingMonth.DisplayDate = anchor.AddMonths(1);
        _synchronizingMonths = false;
    }

    private void OnYearNavigation(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not Button button || button.FindAncestorOfType<Calendar>() is not { } calendar)
            return;

        switch (button.Name)
        {
            case "PreviousYear":
                calendar.SetCurrentValue(Calendar.DisplayDateProperty, ShiftMonths(calendar.DisplayDate, -12));
                break;
            case "NextYear":
                calendar.SetCurrentValue(Calendar.DisplayDateProperty, ShiftMonths(calendar.DisplayDate, 12));
                break;
        }
    }

    private void OnFollowingMonthPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (
            e.InitialPressMouseButton == MouseButton.Left
            && e.Source is Visual visual
            && visual.FindAncestorOfType<CalendarDayButton>(includeSelf: true) is
                { IsEnabled: true, DataContext: DateTime date }
            && !_primaryMonth.BlackoutDates.Contains(date)
        )
        {
            SelectDate(date);
            e.Handled = true;
        }
    }

    private void OnFollowingMonthKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            ClosePicker();
            e.Handled = true;
        }
        else if (FollowingMonth.DisplayMode == CalendarMode.Month && e.Key is Key.Enter or Key.Space)
        {
            var focusedDate = (e.Source as Visual)
                ?.FindAncestorOfType<CalendarDayButton>(includeSelf: true)?.DataContext as DateTime?;
            var date = focusedDate ?? FollowingMonth.DisplayDate;
            if (_primaryMonth.BlackoutDates.Contains(date))
                return;

            SelectDate(date);
            e.Handled = true;
        }
    }

    private void SelectDate(DateTime date)
    {
        // The native picker parses its field on focus loss and updates that field asynchronously.
        ClosePicker();
        _picker.SetCurrentValue(CalendarDatePicker.SelectedDateProperty, date);
    }

    private void ClosePicker()
    {
        _picker.Focus();
        _picker.SetCurrentValue(CalendarDatePicker.IsDropDownOpenProperty, false);
    }

    private static DateTime MonthStart(DateTime date) => new(date.Year, date.Month, 1);

    private static DateTime ShiftMonths(DateTime date, int months)
    {
        var index = (date.Year - 1) * 12 + date.Month - 1;
        var shifted = Math.Clamp(index + months, 0, DateTime.MaxValue.Year * 12 - 1);
        return new DateTime(shifted / 12 + 1, shifted % 12 + 1, 1);
    }
}

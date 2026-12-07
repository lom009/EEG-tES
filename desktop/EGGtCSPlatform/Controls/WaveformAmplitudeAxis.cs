using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using EGGtCSPlatform.Services;
using EGGtCSPlatform.ViewModels.Pages;

namespace EGGtCSPlatform.Controls;

internal sealed class WaveformAmplitudeAxis : Control
{
    public static readonly StyledProperty<double> MaximumAmplitudeProperty =
        AvaloniaProperty.Register<WaveformAmplitudeAxis, double>(nameof(MaximumAmplitude), 200d);

    public static readonly StyledProperty<bool> ShowUnitProperty = AvaloniaProperty.Register<
        WaveformAmplitudeAxis,
        bool
    >(nameof(ShowUnit));

    public static readonly StyledProperty<double> FontSizeProperty = AvaloniaProperty.Register<
        WaveformAmplitudeAxis,
        double
    >(nameof(FontSize), 11d);

    public static readonly StyledProperty<FontFamily?> FontFamilyProperty =
        AvaloniaProperty.Register<WaveformAmplitudeAxis, FontFamily?>(nameof(FontFamily));

    public static readonly StyledProperty<IBrush?> ForegroundProperty = AvaloniaProperty.Register<
        WaveformAmplitudeAxis,
        IBrush?
    >(nameof(Foreground));

    static WaveformAmplitudeAxis()
    {
        AffectsRender<WaveformAmplitudeAxis>(
            MaximumAmplitudeProperty,
            ShowUnitProperty,
            FontSizeProperty,
            FontFamilyProperty,
            ForegroundProperty
        );
    }

    public double MaximumAmplitude
    {
        get => GetValue(MaximumAmplitudeProperty);
        set => SetValue(MaximumAmplitudeProperty, value);
    }

    public bool ShowUnit
    {
        get => GetValue(ShowUnitProperty);
        set => SetValue(ShowUnitProperty, value);
    }

    public double FontSize
    {
        get => GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    public FontFamily? FontFamily
    {
        get => GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Bounds.Width <= 0d || Bounds.Height <= 0d)
            return;

        var foreground = ResolveForeground();
        var tickPen = new Pen(foreground, 1d)
        {
            LineCap = PenLineCap.Flat,
            LineJoin = PenLineJoin.Miter,
        };
        var fontSize = ResolveFontSize();
        var typeface = new Typeface(ResolveFontFamily());

        // Join the boundary ticks and axis in one path so both corners use a true miter join.
        var axis = new StreamGeometry();
        using (var geometry = axis.Open())
        {
            geometry.BeginFigure(new Point(Bounds.Width + 4d, 0d), false);
            geometry.LineTo(new Point(Bounds.Width, 0d));
            geometry.LineTo(new Point(Bounds.Width, Bounds.Height));
            geometry.LineTo(new Point(Bounds.Width + 4d, Bounds.Height));
            geometry.EndFigure(false);
        }
        context.DrawGeometry(null, tickPen, axis);

        for (var index = 0; index <= WaveformAmplitudeScale.IntervalCount; index++)
        {
            var y = Bounds.Height * index / WaveformAmplitudeScale.IntervalCount;
            var text = CreateText(
                WaveformAmplitudeScale.FormatTick(
                    WaveformAmplitudeScale.GetTickValue(MaximumAmplitude, index)
                ),
                typeface,
                fontSize,
                foreground
            );
            if (index > 0 && index < WaveformAmplitudeScale.IntervalCount)
                context.DrawLine(
                    tickPen,
                    new Point(Bounds.Width, y),
                    new Point(Bounds.Width + 4d, y)
                );
            context.DrawText(text, new Point(Bounds.Width - 6d - text.Width, y - text.Height / 2d));
        }

        if (!ShowUnit)
            return;

        var unit = CreateText("μV", typeface, fontSize, foreground);
        var centre = new Point(0d, unit.Width / 2d);
        using (context.PushTransform(Matrix.CreateRotation(-Math.PI / 2d, centre)))
            context.DrawText(
                unit,
                new Point(centre.X - unit.Width / 2d, centre.Y - unit.Height / 2d)
            );
    }

    private double ResolveFontSize()
    {
        if (IsSet(FontSizeProperty) && double.IsFinite(FontSize) && FontSize > 0d)
            return FontSize;
        if (
            this.TryFindResource("FontSize11", ActualThemeVariant, out var localResource)
            && localResource is double localSize
            && double.IsFinite(localSize)
            && localSize > 0d
        )
            return localSize;
        if (
            Application.Current?.TryFindResource("FontSize11", out var appResource) == true
            && appResource is double appSize
            && double.IsFinite(appSize)
            && appSize > 0d
        )
            return appSize;
        return 11d;
    }

    private FontFamily ResolveFontFamily()
    {
        if (FontFamily is not null)
            return FontFamily;
        if (
            this.TryFindResource("AlibabaPuHuiTi", ActualThemeVariant, out var localResource)
            && localResource is FontFamily localFont
        )
            return localFont;
        if (
            Application.Current?.TryFindResource("AlibabaPuHuiTi", out var appResource) == true
            && appResource is FontFamily appFont
        )
            return appFont;
        return FontFamily.Default;
    }

    private IBrush ResolveForeground()
    {
        if (Foreground is not null)
            return Foreground;
        if (
            this.TryFindResource("ProductTextSlate", ActualThemeVariant, out var localResource)
            && localResource is IBrush localBrush
        )
            return localBrush;
        if (
            Application.Current?.TryFindResource("ProductTextSlate", out var appResource)
                == true
            && appResource is IBrush appBrush
        )
            return appBrush;
        return Brushes.DarkSlateGray;
    }

    private static FormattedText CreateText(
        string text,
        Typeface typeface,
        double fontSize,
        IBrush foreground
    ) =>
        new(
            text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            typeface,
            fontSize,
            foreground
        );
}

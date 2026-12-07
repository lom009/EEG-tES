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

public sealed class RunStatusRingSurface : Control
{
    public static readonly StyledProperty<ExperimentRunStage> StateProperty =
        AvaloniaProperty.Register<RunStatusRingSurface, ExperimentRunStage>(nameof(State));

    public static readonly StyledProperty<double> ProgressProperty = AvaloniaProperty.Register<
        RunStatusRingSurface,
        double
    >(nameof(Progress));

    public ExperimentRunStage State
    {
        get => GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    public double Progress
    {
        get => GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var size = Math.Min(Bounds.Width, Bounds.Height);
        if (size <= 4d)
            return;

        var center = new Point(Bounds.Width / 2d, Bounds.Height / 2d);
        var radius = size / 2d - 3d;
        var (accent, track, fill, innerDash) = GetPalette(State);
        context.DrawEllipse(
            new SolidColorBrush(fill),
            new Pen(new SolidColorBrush(track), 2d),
            center,
            radius,
            radius
        );
        context.DrawEllipse(
            null,
            new Pen(
                new SolidColorBrush(innerDash),
                1d,
                dashStyle: new DashStyle([1d, 3d], 0d)
            ),
            center,
            radius - 9d,
            radius - 9d
        );

        if (
            State
            is not (
                ExperimentRunStage.Acquisition
                or ExperimentRunStage.Blanking
                or ExperimentRunStage.Stimulation
                or ExperimentRunStage.Recovery
                or ExperimentRunStage.Completed
            )
        )
            return;

        var progress =
            State == ExperimentRunStage.Completed ? 1d : Math.Clamp(Progress, 0.025d, 1d);
        var sweep = progress * Math.PI * 2d;
        var startAngle = -Math.PI / 2d;
        var endAngle = startAngle + sweep;
        var arcRadius = radius - 1d;
        var start = new Point(
            center.X + Math.Cos(startAngle) * arcRadius,
            center.Y + Math.Sin(startAngle) * arcRadius
        );
        var end = new Point(
            center.X + Math.Cos(endAngle) * arcRadius,
            center.Y + Math.Sin(endAngle) * arcRadius
        );
        if (progress >= 0.999d)
        {
            context.DrawEllipse(
                null,
                new Pen(new SolidColorBrush(accent), 3d),
                center,
                arcRadius,
                arcRadius
            );
        }
        else
        {
            var geometry = new StreamGeometry();
            using (var geometryContext = geometry.Open())
            {
                geometryContext.BeginFigure(start, false);
                geometryContext.ArcTo(
                    end,
                    new Size(arcRadius, arcRadius),
                    0d,
                    progress > 0.5d,
                    SweepDirection.Clockwise
                );
            }
            context.DrawGeometry(null, new Pen(new SolidColorBrush(accent), 3d), geometry);
            context.DrawEllipse(new SolidColorBrush(accent), null, end, 4d, 4d);
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StateProperty || change.Property == ProgressProperty)
            InvalidateVisual();
    }

    private (Color Accent, Color Track, Color Fill, Color InnerDash) GetPalette(
        ExperimentRunStage state
    )
    {
        var border = ResolveColor("ProductColorBorder", "ProductBorder", Colors.LightGray);
        return state switch
        {
            ExperimentRunStage.Stopped => BuildStatusPalette(
                ResolveColor("ProductColorFeedbackError", "ProductFeedbackError", Colors.Crimson),
                ResolveColor(
                    "ProductColorFeedbackErrorSurface",
                    "ProductFeedbackErrorSurface",
                    Colors.MistyRose
                ),
                border
            ),
            _ => BuildStatusPalette(
                ResolveColor("ProductColorExcellent", "ProductExcellent", Colors.SeaGreen),
                ResolveColor(
                    "ProductColorFeedbackSuccessSurface",
                    "ProductFeedbackSuccessSurface",
                    Colors.Honeydew
                ),
                border
            ),
        };
    }

    private static (Color Accent, Color Track, Color Fill, Color InnerDash) BuildStatusPalette(
        Color accent,
        Color fill,
        Color innerDash
    ) => (accent, Color.FromArgb(0x55, accent.R, accent.G, accent.B), fill, innerDash);

    private Color ResolveColor(string colorKey, string brushKey, Color fallback)
    {
        if (TryExtractColor(this, colorKey, out var localColor))
            return localColor;
        if (TryExtractColor(this, brushKey, out var localBrushColor))
            return localBrushColor;
        if (Application.Current is not null)
        {
            if (TryExtractColor(Application.Current, colorKey, out var appColor))
                return appColor;
            if (TryExtractColor(Application.Current, brushKey, out var appBrushColor))
                return appBrushColor;
        }
        return fallback;
    }

    private bool TryExtractColor(IResourceHost host, string key, out Color color)
    {
        if (host.TryFindResource(key, ActualThemeVariant, out var value))
        {
            if (value is Color c)
            {
                color = c;
                return true;
            }
            if (value is ISolidColorBrush brush)
            {
                color = brush.Color;
                return true;
            }
        }
        color = default;
        return false;
    }
}

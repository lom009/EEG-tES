using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Surfaces;
using Avalonia.Rendering;
using Avalonia.Rendering.Composition;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using EGGtCSPlatform.Controls;
using EGGtCSPlatform.MainApp;
using EGGtCSPlatform.Services;
using EGGtCSPlatform.ViewModels;
using EGGtCSPlatform.ViewModels.Pages;
using EGGtCSPlatform.Views;
using Xunit;

namespace EGGtCSPlatform.Tests;

[CollectionDefinition("AvaloniaLocatorTests", DisableParallelization = true)]
public sealed class AvaloniaLocatorTestCollection { }

[Collection("AvaloniaLocatorTests")]
public sealed class StimulusWaveformControlTests
{
    [Fact]
    public void TdcsUsesSixtySecondTimelineWithTenSecondTicks()
    {
        var descriptor = CreateTdcs(StimulusDirection.Positive, rampSeconds: 7d);

        var scale = StimulusWaveformControl.GetAxisScale(descriptor);
        var timeWindowMilliseconds = StimulusWaveformControl.GetTimeWindowMilliseconds(descriptor);
        var tickValues = Enumerable
            .Range(0, scale.TimeTickCount + 1)
            .Select(index => timeWindowMilliseconds / 1000d * index / scale.TimeTickCount)
            .ToArray();

        Assert.Equal(60_000d, timeWindowMilliseconds);
        Assert.Equal([0d, 10d, 20d, 30d, 40d, 50d, 60d], tickValues);
    }

    [Fact]
    public void TdcsSevenSecondRampUsesActualElapsedSeconds()
    {
        var descriptor = CreateTdcs(StimulusDirection.Positive, rampSeconds: 7d);

        Assert.Equal(0d, ValueAt(descriptor, 0d), 6);
        Assert.Equal(1d, ValueAt(descriptor, 3.5d), 6);
        Assert.Equal(2d, ValueAt(descriptor, 7d), 6);
        Assert.Equal(2d, ValueAt(descriptor, 53d), 6);
        Assert.Equal(1d, ValueAt(descriptor, 56.5d), 6);
        Assert.Equal(0d, ValueAt(descriptor, 60d), 6);
    }

    [Fact]
    public void NegativeTdcsMirrorsPositiveRampWithoutPositiveAxis()
    {
        var positive = CreateTdcs(StimulusDirection.Positive, rampSeconds: 7d);
        var negative = CreateTdcs(StimulusDirection.Negative, rampSeconds: 7d);
        var positiveScale = StimulusWaveformControl.GetAxisScale(positive);
        var negativeScale = StimulusWaveformControl.GetAxisScale(negative);

        Assert.Equal(new StimulusWaveformAxisScale(0d, 2.5d, 0.5d, 6), positiveScale);
        Assert.Equal(new StimulusWaveformAxisScale(-2.5d, 0d, 0.5d, 6), negativeScale);
        foreach (var elapsed in new[] { 0d, 3.5d, 7d, 30d, 53d, 56.5d, 60d })
            Assert.Equal(-ValueAt(positive, elapsed), ValueAt(negative, elapsed), 6);
    }

    [Fact]
    public void ZeroSecondTdcsRampIsInstantaneousAtTimelineBoundaries()
    {
        var descriptor = CreateTdcs(StimulusDirection.Positive, rampSeconds: 0d);

        Assert.Equal(0d, ValueAt(descriptor, 0d), 6);
        Assert.Equal(2d, ValueAt(descriptor, 0.001d), 6);
        Assert.Equal(2d, ValueAt(descriptor, 59.999d), 6);
        Assert.Equal(0d, ValueAt(descriptor, 60d), 6);
    }

    [Fact]
    public void ThirtySecondTdcsRampFormsTriangleAcrossEntireWindow()
    {
        var descriptor = CreateTdcs(StimulusDirection.Positive, rampSeconds: 30d);

        Assert.Equal(0d, ValueAt(descriptor, 0d), 6);
        Assert.Equal(1d, ValueAt(descriptor, 15d), 6);
        Assert.Equal(2d, ValueAt(descriptor, 30d), 6);
        Assert.Equal(1d, ValueAt(descriptor, 45d), 6);
        Assert.Equal(0d, ValueAt(descriptor, 60d), 6);
    }

    [Fact]
    public void ShamDirectUsesOneHundredFiftySecondTimeline()
    {
        var descriptor = CreateShamDirect(StimulusDirection.Positive, rampSeconds: 13d);
        var scale = StimulusWaveformControl.GetAxisScale(descriptor);
        var timeWindowMilliseconds = StimulusWaveformControl.GetTimeWindowMilliseconds(descriptor);
        var tickValues = Enumerable
            .Range(0, scale.TimeTickCount + 1)
            .Select(index => timeWindowMilliseconds / 1000d * index / scale.TimeTickCount)
            .ToArray();

        Assert.Equal(150_000d, timeWindowMilliseconds);
        Assert.Equal([0d, 15d, 30d, 45d, 60d, 75d, 90d, 105d, 120d, 135d, 150d], tickValues);
    }

    [Fact]
    public void ShamDirectThirteenSecondRampUsesActualElapsedSecondsAtBothEnds()
    {
        var descriptor = CreateShamDirect(StimulusDirection.Positive, rampSeconds: 13d);

        Assert.Equal(0d, ShamValueAt(descriptor, 0d), 6);
        Assert.Equal(1d, ShamValueAt(descriptor, 6.5d), 6);
        Assert.Equal(2d, ShamValueAt(descriptor, 13d), 6);
        Assert.Equal(1d, ShamValueAt(descriptor, 19.5d), 6);
        Assert.Equal(0d, ShamValueAt(descriptor, 26d), 6);
        Assert.Equal(0d, ShamValueAt(descriptor, 124d), 6);
        Assert.Equal(1d, ShamValueAt(descriptor, 130.5d), 6);
        Assert.Equal(2d, ShamValueAt(descriptor, 137d), 6);
        Assert.Equal(1d, ShamValueAt(descriptor, 143.5d), 6);
        Assert.Equal(0d, ShamValueAt(descriptor, 150d), 6);
    }

    [Fact]
    public void NegativeShamDirectMirrorsPositiveWithoutPositiveAxis()
    {
        var positive = CreateShamDirect(StimulusDirection.Positive, rampSeconds: 13d);
        var negative = CreateShamDirect(StimulusDirection.Negative, rampSeconds: 13d);

        Assert.Equal(
            new StimulusWaveformAxisScale(0d, 2.5d, 0.5d, 10),
            StimulusWaveformControl.GetAxisScale(positive)
        );
        Assert.Equal(
            new StimulusWaveformAxisScale(-2.5d, 0d, 0.5d, 10),
            StimulusWaveformControl.GetAxisScale(negative)
        );
        foreach (
            var elapsed in new[]
            {
                0d,
                6.5d,
                13d,
                19.5d,
                26d,
                75d,
                124d,
                130.5d,
                137d,
                143.5d,
                150d,
            }
        )
            Assert.Equal(-ShamValueAt(positive, elapsed), ShamValueAt(negative, elapsed), 6);
    }

    [Fact]
    public void ShamAlternatingUsesOneHundredSecondTimelineInSeconds()
    {
        var descriptor = CreateShamAlternating(frequency: 0.1d);
        var scale = StimulusWaveformControl.GetAxisScale(descriptor);
        var timeWindowMilliseconds = StimulusWaveformControl.GetTimeWindowMilliseconds(descriptor);
        var tickValues = Enumerable
            .Range(0, scale.TimeTickCount + 1)
            .Select(index => timeWindowMilliseconds / 1000d * index / scale.TimeTickCount)
            .ToArray();

        Assert.Equal(100_000d, timeWindowMilliseconds);
        Assert.False(StimulusWaveformControl.UsesMillisecondTimeAxis(descriptor));
        Assert.Equal([0d, 10d, 20d, 30d, 40d, 50d, 60d, 70d, 80d, 90d, 100d], tickValues);
    }

    [Fact]
    public void ShamAlternatingUsesReferenceShapeAroundSilentInterval()
    {
        var descriptor = CreateShamAlternating(frequency: 0.1d);

        Assert.Equal(2d, ShamAlternatingValueAt(descriptor, 2.5d), 6);
        Assert.Equal(-2d, ShamAlternatingValueAt(descriptor, 7.5d), 6);
        Assert.Equal(0d, ShamAlternatingValueAt(descriptor, 10d), 6);
        Assert.Equal(0d, ShamAlternatingValueAt(descriptor, 50d), 6);
        Assert.Equal(0d, ShamAlternatingValueAt(descriptor, 89.999d), 6);
        Assert.Equal(0d, ShamAlternatingValueAt(descriptor, 90d), 6);
        Assert.Equal(2d, ShamAlternatingValueAt(descriptor, 92.5d), 6);
        Assert.Equal(-2d, ShamAlternatingValueAt(descriptor, 97.5d), 6);
        Assert.Equal(0d, ShamAlternatingValueAt(descriptor, 100d), 6);
    }

    [Theory]
    [InlineData(0.1d, 100_000d, false)]
    [InlineData(40d, 250d, true)]
    [InlineData(100d, 100d, true)]
    public void ShamAlternatingFrequencyScalesTimelineAndUnit(
        double frequency,
        double expectedMilliseconds,
        bool expectedMillisecondsAxis
    )
    {
        var descriptor = CreateShamAlternating(frequency);

        Assert.Equal(
            expectedMilliseconds,
            StimulusWaveformControl.GetTimeWindowMilliseconds(descriptor),
            6
        );
        Assert.Equal(
            expectedMillisecondsAxis,
            StimulusWaveformControl.UsesMillisecondTimeAxis(descriptor)
        );
    }

    [Fact]
    public void ShamAlternatingNormalizedShapeDoesNotChangeWithFrequency()
    {
        var reference = CreateShamAlternating(frequency: 0.1d);
        var fortyHertz = CreateShamAlternating(frequency: 40d);
        var oneHundredHertz = CreateShamAlternating(frequency: 100d);

        foreach (
            var normalizedTime in new[] { 0d, 0.025d, 0.099d, 0.1d, 0.5d, 0.899d, 0.9d, 0.925d, 1d }
        )
        {
            var expected = ShamAlternatingValueAtNormalizedTime(reference, normalizedTime);
            Assert.Equal(
                expected,
                ShamAlternatingValueAtNormalizedTime(fortyHertz, normalizedTime),
                6
            );
            Assert.Equal(
                expected,
                ShamAlternatingValueAtNormalizedTime(oneHundredHertz, normalizedTime),
                6
            );
        }
    }

    [Fact]
    public void ShamAlternatingUsesBipolarHalfMilliampAxis()
    {
        var descriptor = CreateShamAlternating(frequency: 0.1d);

        Assert.Equal(
            new StimulusWaveformAxisScale(-2.5d, 2.5d, 0.5d, 10),
            StimulusWaveformControl.GetAxisScale(descriptor)
        );
    }

    [Fact]
    public void ShamAlternatingSamplingRemainsFixedAsFrequencyChanges()
    {
        Assert.Equal(
            28,
            StimulusWaveformControl.GetShamAlternatingSamplesPerActiveSegment(
                CreateShamAlternating(frequency: 0.1d)
            )
        );
        Assert.Equal(
            28,
            StimulusWaveformControl.GetShamAlternatingSamplesPerActiveSegment(
                CreateShamAlternating(frequency: 40d)
            )
        );
        Assert.Equal(
            28,
            StimulusWaveformControl.GetShamAlternatingSamplesPerActiveSegment(
                CreateShamAlternating(frequency: 100d)
            )
        );
    }

    [Fact]
    public void OtherModePreviewWindowsAndScalesRemainUnchanged()
    {
        var tacs = CreateDescriptor(StimulusKind.TAcs, StimulusDirection.Positive, frequency: 40d);
        var trns = CreateDescriptor(
            StimulusKind.TRns,
            StimulusDirection.Bidirectional,
            frequency: 40d
        );
        var tpcs = CreateDescriptor(StimulusKind.TPcs, StimulusDirection.Positive, frequency: 40d);
        var shamAlternating = CreateDescriptor(
            StimulusKind.Sham,
            StimulusDirection.Bidirectional,
            frequency: 40d,
            shamMode: ShamWaveformMode.Alternating
        );

        Assert.Equal(1_000d, StimulusWaveformControl.GetTimeWindowMilliseconds(tacs));
        Assert.Equal(10_000d, StimulusWaveformControl.GetTimeWindowMilliseconds(trns));
        Assert.Equal(100d, StimulusWaveformControl.GetTimeWindowMilliseconds(tpcs));
        Assert.Equal(250d, StimulusWaveformControl.GetTimeWindowMilliseconds(shamAlternating));
        Assert.Equal(
            new StimulusWaveformAxisScale(0d, 2.2d, 0.55d, 10),
            StimulusWaveformControl.GetAxisScale(tacs)
        );
        Assert.Equal(
            new StimulusWaveformAxisScale(-2.2d, 2.2d, 1.1d, 10),
            StimulusWaveformControl.GetAxisScale(trns)
        );
    }

    [Fact]
    public void AnimationIsOptInAndDisabledByDefault()
    {
        var waveform = new StimulusWaveformControl();
        var card = new StimulusOverviewCard();

        Assert.False(waveform.IsAnimated);
        Assert.False(card.IsAnimated);
    }

    [Fact]
    public void TriangleWaveOscillatesSmoothlyBetweenZeroAndOne()
    {
        Assert.Equal(0d, StimulusWaveformControl.ComputeTriangleWave(0d, 4d), 6);
        Assert.Equal(0.5d, StimulusWaveformControl.ComputeTriangleWave(1d, 4d), 6);
        Assert.Equal(1d, StimulusWaveformControl.ComputeTriangleWave(2d, 4d), 6);
        Assert.Equal(0.5d, StimulusWaveformControl.ComputeTriangleWave(3d, 4d), 6);
        Assert.Equal(0d, StimulusWaveformControl.ComputeTriangleWave(4d, 4d), 6);
        Assert.Equal(0.5d, StimulusWaveformControl.ComputeTriangleWave(5d, 4d), 6);
    }

    [Theory]
    [InlineData(StimulusDirection.Positive, 2d, 7d, 60d)]
    [InlineData(StimulusDirection.Negative, 1.5d, 7d, 60d)]
    [InlineData(StimulusDirection.Positive, 1d, 0d, 60d)]
    [InlineData(StimulusDirection.Negative, 2d, 30d, 60d)]
    [InlineData(StimulusDirection.Positive, 1.8d, 10d, 30d)]
    [InlineData(StimulusDirection.Negative, 1.2d, 45d, 90d)]
    public void AnimatedTdcsMarkerTravelsWithinPlateauAtSignedAmplitude(
        StimulusDirection direction,
        double current,
        double rampSeconds,
        double durationSeconds
    )
    {
        var descriptor = CreateDescriptor(
            StimulusKind.TDcs,
            direction,
            rampSeconds: rampSeconds,
            current: current
        );
        AssertDirectCurrentPlateauMarker(descriptor, durationSeconds);
    }

    [Theory]
    [InlineData(StimulusDirection.Positive, 2d, 13d, 150d)]
    [InlineData(StimulusDirection.Negative, 1.5d, 13d, 150d)]
    [InlineData(StimulusDirection.Positive, 1d, 0d, 150d)]
    [InlineData(StimulusDirection.Negative, 2d, 75d, 150d)]
    [InlineData(StimulusDirection.Positive, 1.6d, 10d, 90d)]
    [InlineData(StimulusDirection.Negative, 1.2d, 45d, 90d)]
    [InlineData(StimulusDirection.Positive, 1.8d, 0d, 200d)]
    public void AnimatedShamDirectMarkerFollowsRenderedCurve(
        StimulusDirection direction,
        double current,
        double rampSeconds,
        double durationSeconds
    )
    {
        var descriptor = CreateDescriptor(
            StimulusKind.Sham,
            direction,
            rampSeconds: rampSeconds,
            shamMode: ShamWaveformMode.Direct,
            current: current
        );
        var plot = new Rect(5d, 4d, 120d, 30d);
        var scale = StimulusWaveformControl.GetAxisScale(descriptor);
        foreach (var progress in new[] { 0d, 1d / 16d, 2d / 16d, 0.5d, 14d / 16d, 15d / 16d, 1d })
        {
            var elapsedSeconds = durationSeconds * progress;
            var currentAtMarker = StimulusWaveformControl.GetShamDirectCurrent(
                descriptor, elapsedSeconds, durationSeconds, current
            );
            var expectedX = plot.Left + plot.Width * elapsedSeconds / durationSeconds;
            var expectedY = plot.Bottom
                - (Math.Clamp(currentAtMarker, scale.Minimum, scale.Maximum) - scale.Minimum)
                    / (scale.Maximum - scale.Minimum) * plot.Height;

            foreach (var animationSeconds in new[] { 2d * progress, 4d - 2d * progress })
            {
                var marker = StimulusWaveformControl.GetAnimatedDirectCurrentMarkerPoint(
                    plot, descriptor, scale.Minimum, scale.Maximum, durationSeconds, animationSeconds
                );
                Assert.Equal(expectedY, marker.Y);
                Assert.Equal(expectedX, marker.X);
            }
        }
    }

    [Fact]
    public void AnimatedShamDirectMarkerMatchesHandVerifiedMidRampPoint()
    {
        var descriptor = CreateDescriptor(
            StimulusKind.Sham,
            StimulusDirection.Positive,
            rampSeconds: 20d,
            shamMode: ShamWaveformMode.Direct,
            current: 2d
        );
        var plot = new Rect(5d, 4d, 120d, 30d);

        // Hand calculation for duration=160s, ramp=20s, current=2mA (Positive), animationElapsed=0.125s:
        // 1. Triangle wave over 4s period: cycle = 0.125 / 4 = 0.03125, progress = 2 * 0.03125 = 0.0625.
        // 2. Sampled time: sampleSeconds = 160 * 0.0625 = 10s.
        // 3. Sham-direct rising ramp (10s <= clamp(20, 0, 160/4) = 20s): envelope = 10 / 20 = 0.5, current = +2 * 0.5 = 1.0mA.
        // 4. Positive axis scale [0, 2.5] on plot (left=5, top=4, width=120, height=30, bottom=34):
        //    X = 5 + 120 * (10 / 160) = 5 + 7.5 = 12.5
        //    Y = 34 - ((1.0 - 0.0) / (2.5 - 0.0)) * 30 = 34 - 12 = 22.0
        var marker = StimulusWaveformControl.GetAnimatedDirectCurrentMarkerPoint(
            plot,
            descriptor,
            yMin: 0d,
            yMax: 2.5d,
            durationSeconds: 160d,
            animationElapsedSeconds: 0.125d
        );

        Assert.Equal(12.5d, marker.X, 6);
        Assert.Equal(22d, marker.Y, 6);
    }

    private static void AssertDirectCurrentPlateauMarker(
        WaveformDescriptor descriptor,
        double durationSeconds
    )
    {
        var plot = new Rect(5d, 4d, 120d, 30d);
        var scale = StimulusWaveformControl.GetAxisScale(descriptor);
        var times = StimulusWaveformControl.GetDirectCurrentTransitionTimes(
            descriptor,
            durationSeconds
        );
        var minX = plot.Left + plot.Width * times[1] / durationSeconds;
        var maxX = plot.Left + plot.Width * times[2] / durationSeconds;
        var amplitude = Math.Max(0.05d, descriptor.Current);
        var signedAmplitude =
            descriptor.Direction == StimulusDirection.Negative ? -amplitude : amplitude;
        var expectedY =
            plot.Bottom
            - (Math.Clamp(signedAmplitude, scale.Minimum, scale.Maximum) - scale.Minimum)
                / (scale.Maximum - scale.Minimum)
                * plot.Height;

        var start = StimulusWaveformControl.GetAnimatedDirectCurrentMarkerPoint(
            plot,
            descriptor,
            scale.Minimum,
            scale.Maximum,
            durationSeconds,
            0d
        );
        var middle = StimulusWaveformControl.GetAnimatedDirectCurrentMarkerPoint(
            plot,
            descriptor,
            scale.Minimum,
            scale.Maximum,
            durationSeconds,
            1d
        );
        var end = StimulusWaveformControl.GetAnimatedDirectCurrentMarkerPoint(
            plot,
            descriptor,
            scale.Minimum,
            scale.Maximum,
            durationSeconds,
            2d
        );
        var returning = StimulusWaveformControl.GetAnimatedDirectCurrentMarkerPoint(
            plot,
            descriptor,
            scale.Minimum,
            scale.Maximum,
            durationSeconds,
            3d
        );

        Assert.Equal(minX, start.X, 6);
        Assert.Equal((minX + maxX) / 2d, middle.X, 6);
        Assert.Equal(maxX, end.X, 6);
        Assert.Equal(middle.X, returning.X, 6);
        foreach (var point in new[] { start, middle, end, returning })
        {
            Assert.InRange(point.X, minX - 1e-6, maxX + 1e-6);
            Assert.Equal(expectedY, point.Y, 6);
        }
    }

    [Theory]
    [InlineData(StimulusDirection.Positive, 50d, 0.25d)]
    [InlineData(StimulusDirection.Bidirectional, 50d, 0.5d)]
    [InlineData(StimulusDirection.Bidirectional, 1d, 0.7d)]
    public void AnimatedPulsePointsRemainAxisAlignedBoundedAndPolarityAware(
        StimulusDirection direction,
        double dutyPercent,
        double cycleShift
    )
    {
        var descriptor = CreateDescriptor(
            StimulusKind.TPcs,
            direction,
            frequency: 40d,
            dutyPercent: dutyPercent,
            current: 1.5d
        );
        var phaseOffsetSeconds = cycleShift / descriptor.Frequency;
        var points = StimulusWaveformControl.GetAnimatedPulsePoints(descriptor, phaseOffsetSeconds);

        Assert.Equal(0d, points[0].X, 6);
        Assert.Equal(1d, points[^1].X, 6);
        for (var i = 1; i < points.Count; i++)
        {
            Assert.True(points[i].X >= points[i - 1].X - 1e-9);
            Assert.InRange(points[i].X, 0d, 1d);
            // Every segment must be purely horizontal or purely vertical (no diagonal artifacts).
            Assert.True(
                Math.Abs(points[i].X - points[i - 1].X) < 1e-9
                    || Math.Abs(points[i].Y - points[i - 1].Y) < 1e-9
            );
        }

        Assert.Contains(points, p => Math.Abs(p.Y - 1.5d) < 1e-6);
        if (direction == StimulusDirection.Bidirectional)
            Assert.Contains(points, p => Math.Abs(p.Y + 1.5d) < 1e-6);
        else
            Assert.DoesNotContain(points, p => p.Y < 0d);
    }

    [Fact]
    public void OscillatingPhaseOffsetAdvancesTacsAndTrnsWithoutAlteringZeroPhase()
    {
        var tacsPositive = CreateDescriptor(
            StimulusKind.TAcs,
            StimulusDirection.Positive,
            frequency: 40d,
            current: 1.6d
        );
        var tacsBipolar = CreateDescriptor(
            StimulusKind.TAcs,
            StimulusDirection.Bidirectional,
            frequency: 40d,
            current: 1.6d
        );
        var trns = CreateDescriptor(
            StimulusKind.TRns,
            StimulusDirection.Bidirectional,
            current: 1.6d
        );

        var tacsWindowMs = 4000d / tacsPositive.Frequency;
        var quarterCycleOffset = 0.25d / tacsPositive.Frequency;

        // Positive tACS starts at midpoint (amplitude / 2) at phase 0 and hits peak (+amplitude) at +1/4 cycle.
        Assert.Equal(
            0.8d,
            StimulusWaveformControl.GetWaveformValue(tacsPositive, 0d, tacsWindowMs, 0d),
            6
        );
        Assert.Equal(
            1.6d,
            StimulusWaveformControl.GetWaveformValue(
                tacsPositive,
                0d,
                tacsWindowMs,
                quarterCycleOffset
            ),
            6
        );

        // Bidirectional tACS starts at 0 at phase 0 and hits +amplitude at +1/4 cycle, -amplitude at +3/4 cycle.
        Assert.Equal(
            0d,
            StimulusWaveformControl.GetWaveformValue(tacsBipolar, 0d, tacsWindowMs, 0d),
            6
        );
        Assert.Equal(
            1.6d,
            StimulusWaveformControl.GetWaveformValue(
                tacsBipolar,
                0d,
                tacsWindowMs,
                quarterCycleOffset
            ),
            6
        );
        Assert.Equal(
            -1.6d,
            StimulusWaveformControl.GetWaveformValue(
                tacsBipolar,
                0d,
                tacsWindowMs,
                quarterCycleOffset * 3d
            ),
            6
        );

        // tRNS advances smoothly when phaseOffsetSeconds is non-zero.
        var trnsWindowMs = StimulusWaveformControl.GetTimeWindowMilliseconds(trns);
        var trnsStatic = StimulusWaveformControl.GetWaveformValue(trns, 0.25d, trnsWindowMs, 0d);
        var trnsShifted = StimulusWaveformControl.GetWaveformValue(
            trns,
            0.25d,
            trnsWindowMs,
            StimulusWaveformControl.GetCompactPhaseOffsetSeconds(trns, trnsWindowMs, 0.5d)
        );
        Assert.NotEqual(trnsStatic, trnsShifted);

        // At 50 ms frame intervals (20 Hz, Nyquist = 10 Hz), every tRNS harmonic stays below Nyquist.
        var phaseStepPerTick =
            StimulusWaveformControl.GetCompactPhaseOffsetSeconds(trns, trnsWindowMs, 0.05d)
            / (trnsWindowMs / 1000d);
        foreach (var angularFrequency in new[] { 137d, 311d, 557d })
            Assert.True(angularFrequency * phaseStepPerTick < Math.PI);
    }

    [Fact]
    public void ZeroPhaseWaveformValuePreservesExactPreChangeFloatingPointOrder()
    {
        var tacs = CreateDescriptor(
            StimulusKind.TAcs,
            StimulusDirection.Bidirectional,
            frequency: 37d,
            current: 1.75d
        );
        var windowMilliseconds = 4000d / tacs.Frequency;
        for (var index = 0; index <= 480; index++)
        {
            var time = (double)index / 480;
            var expectedElapsedSeconds = time * windowMilliseconds / 1000d;
            var expected =
                Math.Max(0.05, tacs.Current)
                * Math.Sin(expectedElapsedSeconds * Math.PI * 2d * Math.Max(0.1d, tacs.Frequency));
            var actual = StimulusWaveformControl.GetWaveformValue(
                tacs,
                time,
                windowMilliseconds,
                0d
            );
            Assert.Equal(
                BitConverter.DoubleToInt64Bits(expected),
                BitConverter.DoubleToInt64Bits(actual)
            );
        }
    }

    [Fact]
    public Task AttachedCompactControlStartsAndStopsTimerWhenIsAnimatedToggles() =>
        TestVisualRoot.RunOnUiThreadAsync(async () =>
        {
            var root = new TestVisualRoot();
            var control = new StimulusWaveformControl
            {
                DisplayMode = StimulusWaveformDisplayMode.Compact,
                Descriptor = CreateDescriptor(StimulusKind.TAcs, StimulusDirection.Bidirectional),
                IsAnimated = true,
            };

            try
            {
                Assert.False(control.IsAttachedToVisualTree());
                Assert.False(control.IsAnimationTimerRunning);
                Assert.False(control.IsAnimationClockRunning);

                root.Children.Add(control);
                Assert.True(control.IsAttachedToVisualTree());
                Assert.True(control.IsAnimationTimerRunning);
                Assert.True(control.IsAnimationClockRunning);
                Assert.Equal(1, control.AnimationTimerCreatedCount);
                Assert.Equal(1, control.AnimationTimerStartCount);

                var invalidationsAtStart = control.AnimationInvalidationCount;
                await Task.Delay(130);
                Assert.True(control.AnimationInvalidationCount > invalidationsAtStart);

                var invalidationsBeforeStop = control.AnimationInvalidationCount;
                control.IsAnimated = false;
                Assert.False(control.IsAnimationTimerRunning);
                Assert.False(control.IsAnimationClockRunning);
                Assert.Equal(0d, control.AnimationElapsedSeconds);
                Assert.True(control.AnimationInvalidationCount > invalidationsBeforeStop);
                var invalidationsAfterStop = control.AnimationInvalidationCount;
                await Task.Delay(130);
                Assert.Equal(invalidationsAfterStop, control.AnimationInvalidationCount);

                control.IsAnimated = true;
                Assert.True(control.IsAnimationTimerRunning);
                Assert.True(control.IsAnimationClockRunning);
                Assert.Equal(1, control.AnimationTimerCreatedCount);
                Assert.Equal(2, control.AnimationTimerStartCount);

                control.DisplayMode = StimulusWaveformDisplayMode.Detailed;
                Assert.False(control.IsAnimationTimerRunning);
                Assert.False(control.IsAnimationClockRunning);

                control.DisplayMode = StimulusWaveformDisplayMode.Compact;
                Assert.True(control.IsAnimationTimerRunning);
                Assert.Equal(3, control.AnimationTimerStartCount);
            }
            finally
            {
                root.Children.Remove(control);
            }
        });

    [Fact]
    public Task ReplacingDescriptorWhileAnimatingPreservesPhaseWithoutRestartingTimer() =>
        TestVisualRoot.RunOnUiThreadAsync(async () =>
        {
            var root = new TestVisualRoot();
            var control = new StimulusWaveformControl
            {
                DisplayMode = StimulusWaveformDisplayMode.Compact,
                Descriptor = CreateDescriptor(StimulusKind.TAcs, StimulusDirection.Bidirectional),
                IsAnimated = true,
            };

            try
            {
                root.Children.Add(control);
                Assert.True(control.IsAnimationTimerRunning);
                await Task.Delay(35);
                var elapsedBeforeSwap = control.AnimationElapsedSeconds;
                var startsBeforeSwap = control.AnimationTimerStartCount;
                Assert.True(elapsedBeforeSwap > 0d);

                var replacements = new[]
                {
                    CreateDescriptor(
                        StimulusKind.TPcs,
                        StimulusDirection.Positive,
                        dutyPercent: 50d
                    ),
                    CreateDescriptor(StimulusKind.TDcs, StimulusDirection.Negative, rampSeconds: 7d),
                    CreateDescriptor(StimulusKind.TRns, StimulusDirection.Bidirectional),
                    CreateShamDirect(StimulusDirection.Positive, rampSeconds: 13d),
                    CreateShamAlternating(frequency: 40d),
                };
                foreach (var next in replacements)
                {
                    var invalidationsBefore = control.AnimationInvalidationCount;
                    control.Descriptor = next;
                    Assert.True(control.IsAnimationTimerRunning);
                    Assert.True(control.IsAnimationClockRunning);
                    Assert.Equal(startsBeforeSwap, control.AnimationTimerStartCount);
                    Assert.True(control.AnimationElapsedSeconds >= elapsedBeforeSwap);
                    Assert.True(control.AnimationInvalidationCount > invalidationsBefore);
                }

                control.Descriptor = CreateDescriptor(
                    StimulusKind.EnvelopeTAcs,
                    StimulusDirection.Bidirectional
                );
                Assert.False(control.IsAnimationTimerRunning);
                Assert.False(control.IsAnimationClockRunning);
                Assert.Equal(0d, control.AnimationElapsedSeconds);

                control.Descriptor = CreateDescriptor(StimulusKind.TAcs, StimulusDirection.Positive);
                Assert.True(control.IsAnimationTimerRunning);
                Assert.Equal(startsBeforeSwap + 1, control.AnimationTimerStartCount);

                control.Descriptor = null;
                Assert.False(control.IsAnimationTimerRunning);
                Assert.False(control.IsAnimationClockRunning);
            }
            finally
            {
                root.Children.Remove(control);
            }
        });

    [Fact]
    public Task DetachStopsAnimationTimerAndReattachStartsOnceWithoutDuplicatingTimer() =>
        TestVisualRoot.RunOnUiThreadAsync(() =>
        {
            var root = new TestVisualRoot();
            var control = new StimulusWaveformControl
            {
                DisplayMode = StimulusWaveformDisplayMode.Compact,
                Descriptor = CreateDescriptor(StimulusKind.TDcs, StimulusDirection.Positive),
                IsAnimated = true,
            };

            try
            {
                root.Children.Add(control);
                Assert.True(control.IsAttachedToVisualTree());
                Assert.True(control.IsAnimationTimerRunning);
                Assert.Equal(1, control.AnimationTimerCreatedCount);
                Assert.Equal(1, control.AnimationTimerStartCount);

                root.Children.Remove(control);
                Assert.False(control.IsAttachedToVisualTree());
                Assert.False(control.IsAnimationTimerRunning);
                Assert.False(control.IsAnimationClockRunning);
                Assert.Equal(0d, control.AnimationElapsedSeconds);

                root.Children.Add(control);
                Assert.True(control.IsAttachedToVisualTree());
                Assert.True(control.IsAnimationTimerRunning);
                Assert.True(control.IsAnimationClockRunning);
                Assert.Equal(1, control.AnimationTimerCreatedCount);
                Assert.Equal(2, control.AnimationTimerStartCount);
            }
            finally
            {
                root.Children.Remove(control);
            }
        });

    [Fact]
    public void TpcsPulsePointsProduceFourSharpSquarePulsesAtConfiguredCurrentAndDuty()
    {
        var plan = new StimulusModeConfigurationViewModel(StimulusKind.TPcs);
        var descriptor = plan.CreateWaveformDescriptor();

        Assert.Equal(StimulusKind.TPcs, descriptor.Kind);
        Assert.Equal(1.8d, descriptor.Current, 6);
        Assert.Equal(80d, descriptor.Frequency, 6);
        Assert.Equal(79d, descriptor.DutyPercent, 6);

        var points = StimulusWaveformControl.GetPulsePoints(descriptor);
        Assert.Equal(20, points.Count);

        var risingEdges = 0;
        var fallingEdges = 0;
        var flatTops = 0;
        for (var i = 1; i < points.Count; i++)
        {
            var dx = points[i].X - points[i - 1].X;
            var dy = points[i].Y - points[i - 1].Y;
            // Every segment is strictly horizontal or strictly vertical (no trapezoid ramp).
            Assert.True(Math.Abs(dx) < 1e-9 || Math.Abs(dy) < 1e-9);
            if (Math.Abs(dx) < 1e-9 && points[i - 1].Y == 0d && Math.Abs(points[i].Y - 1.8d) < 1e-6)
                risingEdges++;
            else if (
                Math.Abs(dx) < 1e-9
                && Math.Abs(points[i - 1].Y - 1.8d) < 1e-6
                && points[i].Y == 0d
            )
                fallingEdges++;
            else if (
                Math.Abs(dy) < 1e-9
                && Math.Abs(points[i].Y - 1.8d) < 1e-6
                && Math.Abs(dx - 0.79d / 4d) < 1e-6
            )
                flatTops++;
        }

        Assert.Equal(4, risingEdges);
        Assert.Equal(4, fallingEdges);
        Assert.Equal(4, flatTops);
    }

    [Theory]
    [InlineData(StimulusKind.TDcs, ShamWaveformMode.Direct, StimulusArrayMode.DualChannel)]
    [InlineData(StimulusKind.TAcs, ShamWaveformMode.Direct, StimulusArrayMode.DualChannel)]
    [InlineData(StimulusKind.TRns, ShamWaveformMode.Direct, StimulusArrayMode.DualChannel)]
    [InlineData(StimulusKind.TPcs, ShamWaveformMode.Direct, StimulusArrayMode.DualChannel)]
    [InlineData(StimulusKind.Sham, ShamWaveformMode.Direct, StimulusArrayMode.DualChannel)]
    [InlineData(StimulusKind.Sham, ShamWaveformMode.Alternating, StimulusArrayMode.DualChannel)]
    [InlineData(StimulusKind.EnvelopeTAcs, ShamWaveformMode.Direct, StimulusArrayMode.DualChannel)]
    [InlineData(StimulusKind.TPcs, ShamWaveformMode.Direct, StimulusArrayMode.Hd)]
    [InlineData(StimulusKind.TPcs, ShamWaveformMode.Direct, StimulusArrayMode.MultiTarget)]
    public void PlanPageAndSingleStimulusDialogResolveIdenticalWaveformDescriptor(
        StimulusKind kind,
        ShamWaveformMode shamMode,
        StimulusArrayMode arrayMode
    )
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
        var plan = new StimulusModeConfigurationViewModel(kind, capability);
        if (kind != StimulusKind.EnvelopeTAcs)
            plan.SelectedArrayOption = plan.ArrayOptions.Single(o => Equals(o.Value, arrayMode));
        if (kind == StimulusKind.Sham)
            plan.SelectedShamModeOption = plan.ShamModeOptions.Single(o =>
                Equals(o.Value, shamMode)
            );
        if (arrayMode == StimulusArrayMode.MultiTarget)
        {
            plan.Targets[0].PeakCurrent = 1.6d;
            plan.AddTargetCommand.Execute(null);
            plan.Targets[1].PeakCurrent = 1.2d;
        }

        var planDescriptor = plan.CreateWaveformDescriptor();
        var snapshot = plan.CreateSnapshot();
        var assignments = snapshot
            .Targets.SelectMany(
                (target, index) =>
                {
                    if (target.Channels.Count > 0)
                        return target.Channels.Select(
                            (ch, chIndex) =>
                                new StimulusElectrodeAssignment(
                                    $"S{index}_{chIndex}",
                                    target.TargetId,
                                    ch.PhysicalChannelId,
                                    ch.Role
                                )
                        );
                    return
                    [
                        new StimulusElectrodeAssignment(
                            $"A{index}",
                            target.TargetId,
                            1 + index * 2,
                            StimulationChannelRole.FixedActive
                        ),
                        new StimulusElectrodeAssignment(
                            $"C{index}",
                            target.TargetId,
                            2 + index * 2,
                            StimulationChannelRole.Selectable
                        ),
                    ];
                }
            )
            .ToArray();
        var route = new ExperimentRunRouteData(
            "EXP-PARITY",
            "SUB-PARITY",
            ExperimentStimulusConfigurationSnapshot.From(snapshot, assignments),
            assignments,
            [],
            string.Empty,
            string.Empty,
            500,
            creationMode: ExperimentCreationMode.StimulusOnly
        );
        using var dialog = new SingleStimulusExperimentDialogViewModel(
            route,
            new SingleStimulusExperimentTests.RunService()
        );

        Assert.Equal(planDescriptor, dialog.Waveform);
        if (kind == StimulusKind.TPcs)
        {
            Assert.Equal(
                StimulusWaveformControl.GetPulsePoints(planDescriptor),
                StimulusWaveformControl.GetPulsePoints(dialog.Waveform)
            );
        }
    }

    [Fact]
    public void EnvelopeRendererSupportsCompactCardHeightWhileGuardingTinySizes()
    {
        Assert.True(EnvelopeWaveformRenderer.CanRender(new Size(139, 38), compact: true));
        Assert.False(EnvelopeWaveformRenderer.CanRender(new Size(39, 38), compact: true));
        Assert.False(EnvelopeWaveformRenderer.CanRender(new Size(139, 23), compact: true));
        Assert.False(EnvelopeWaveformRenderer.CanRender(new Size(139, 38), compact: false));
        Assert.True(EnvelopeWaveformRenderer.CanRender(new Size(200, 120), compact: false));
    }

    [Fact]
    public Task CompactOverviewCardRendersDistinctTpcsSquarePulsesAndVisibleEnvelopeWaveform() =>
        TestVisualRoot.RunOnUiThreadAsync(() =>
        {
            using var applicationScope = TestVisualRoot.LoadApplicationResources();

            var (tpcsPixels, format) = RenderCompactPixels(
                new StimulusModeConfigurationViewModel(StimulusKind.TPcs).CreateWaveformDescriptor()
            );
            var (tdcsPixels, _) = RenderCompactPixels(
                new StimulusModeConfigurationViewModel(StimulusKind.TDcs).CreateWaveformDescriptor()
            );
            var (envelopePixels, _) = RenderCompactPixels(
                new StimulusModeConfigurationViewModel(
                    StimulusKind.EnvelopeTAcs
                ).CreateWaveformDescriptor()
            );

            var tpcsInk = CountColoredPixels(tpcsPixels, format);
            var tdcsInk = CountColoredPixels(tdcsPixels, format);
            var envelopeInk = CountColoredPixels(envelopePixels, format);
            Assert.True(tpcsInk > 80, $"Expected visible tPCS pulse strokes, got {tpcsInk} px");
            Assert.True(tdcsInk > 80, $"Expected visible tDCS ramp strokes, got {tdcsInk} px");
            Assert.True(
                envelopeInk > 40,
                $"Expected visible Envelope-tACS curve at compact height 38, got {envelopeInk} px"
            );

            // Observable shape distinction: tPCS has 4 pulse gaps returning to baseline in the
            // interior (x in [25%, 75%]) whereas tDCS holds a flat high plateau across the entire
            // middle region with zero ink along the bottom baseline.
            var tpcsMidBaselineInk = CountColoredPixelsInRect(
                tpcsPixels,
                format,
                139,
                38,
                30,
                32,
                108,
                36
            );
            var tdcsMidBaselineInk = CountColoredPixelsInRect(
                tdcsPixels,
                format,
                139,
                38,
                30,
                32,
                108,
                36
            );
            Assert.True(
                tpcsMidBaselineInk > tdcsMidBaselineInk + 20,
                $"tPCS should return to baseline between pulses (tPCS={tpcsMidBaselineInk}, tDCS={tdcsMidBaselineInk})"
            );
        });

    private static (byte[] Pixels, PixelFormat Format) RenderCompactPixels(
        WaveformDescriptor descriptor
    )
    {
        const int width = 139;
        const int height = 38;
        var control = new StimulusWaveformControl
        {
            Width = width,
            Height = height,
            DisplayMode = StimulusWaveformDisplayMode.Compact,
            Descriptor = descriptor,
        };
        control.Measure(new Size(width, height));
        control.Arrange(new Rect(0, 0, width, height));

        using var bitmap = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        bitmap.Render(control);
        var stride = width * 4;
        var buffer = new byte[stride * height];
        var handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        try
        {
            bitmap.CopyPixels(
                new PixelRect(0, 0, width, height),
                handle.AddrOfPinnedObject(),
                buffer.Length,
                stride
            );
        }
        finally
        {
            handle.Free();
        }
        return (buffer, bitmap.Format ?? PixelFormats.Bgra8888);
    }

    private static int CountColoredPixels(byte[] pixels, PixelFormat format) =>
        CountColoredPixelsInRect(pixels, format, 139, 38, 0, 0, 139, 38);

    private static int CountColoredPixelsInRect(
        byte[] pixels,
        PixelFormat format,
        int width,
        int height,
        int x0,
        int y0,
        int x1,
        int y1
    )
    {
        var isRgba = format == PixelFormats.Rgba8888;
        var count = 0;
        for (var y = Math.Max(0, y0); y < Math.Min(height, y1); y++)
        {
            for (var x = Math.Max(0, x0); x < Math.Min(width, x1); x++)
            {
                var offset = (y * width + x) * 4;
                var r = isRgba ? pixels[offset] : pixels[offset + 2];
                var g = pixels[offset + 1];
                var b = isRgba ? pixels[offset + 2] : pixels[offset];
                var a = pixels[offset + 3];
                // Count strong purple waveform stroke pixels (exclude faint #EAD9FF baseline).
                if (a > 128 && b > 180 && g < 160 && r > 90)
                    count++;
            }
        }
        return count;
    }

    [Fact]
    public Task ViewModelDeliveringBindingDrivesAttachedWaveformControlTimer() =>
        TestVisualRoot.RunOnUiThreadAsync(async () =>
        {
            var service = new SingleStimulusExperimentTests.RunService
            {
                Block = true,
                ConfirmStartGate = new(TaskCreationOptions.RunContinuationsAsynchronously),
            };
            using var model = new SingleStimulusExperimentDialogViewModel(
                SingleStimulusExperimentTests.Route(),
                service
            );
            var root = new TestVisualRoot();
            using var applicationScope = TestVisualRoot.LoadApplicationResources();
            var view = new SingleStimulusExperimentDialogView { DataContext = model };

            var deliveredTrue = new TaskCompletionSource(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            model.PropertyChanged += (_, args) =>
            {
                if (
                    args.PropertyName
                        == nameof(SingleStimulusExperimentDialogViewModel.IsDeliveringStimulation)
                    && model.IsDeliveringStimulation
                )
                    deliveredTrue.TrySetResult();
            };

            try
            {
                root.Children.Add(view);
                view.ApplyTemplate();
                view.GetVisualDescendants().OfType<ContentPresenter>().Single().UpdateChild();
                var card = view.GetVisualDescendants().OfType<StimulusOverviewCard>().Single();
                Assert.True(Application.Current!.TryGetResource(
                    typeof(StimulusOverviewCard), card.ActualThemeVariant, out var theme
                ));
                card.Theme = Assert.IsType<ControlTheme>(theme);
                TestVisualRoot.ApplyControlTemplate(card);
                var waveform = card.GetVisualDescendants().OfType<StimulusWaveformControl>().Single();
                Assert.False(card.IsAnimated);
                Assert.False(waveform.IsAnimated);
                Assert.False(waveform.IsAnimationTimerRunning);

                var run = model.StartCommand.ExecuteAsync(null);
                await service.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
                Assert.True(model.IsRunning);
                Assert.False(model.IsDeliveringStimulation);
                Assert.False(waveform.IsAnimated);
                Assert.False(waveform.IsAnimationTimerRunning);

                service.ConfirmStartGate.SetResult();
                await deliveredTrue.Task.WaitAsync(TimeSpan.FromSeconds(5));
                Assert.True(model.IsDeliveringStimulation);
                Assert.True(card.IsAnimated);
                Assert.True(waveform.IsAnimated);
                Assert.True(waveform.IsAnimationTimerRunning);

                await model.EmergencyStopCommand.ExecuteAsync(null);
                await run.WaitAsync(TimeSpan.FromSeconds(5));
                Assert.False(model.IsDeliveringStimulation);
                Assert.False(card.IsAnimated);
                Assert.False(waveform.IsAnimated);
                Assert.False(waveform.IsAnimationTimerRunning);
            }
            finally
            {
                root.Children.Remove(view);
            }
        });

    internal sealed class TestVisualRoot : Panel
    {
        private static readonly object InitGate = new();
        private static TaskCompletionSource? _uiReady;

        public TestVisualRoot()
        {
            var presentationSourceType = typeof(TopLevel).Assembly.GetType(
                "Avalonia.Controls.PresentationSource",
                throwOnError: true
            )!;
            var source = (IPresentationSource)
                RuntimeHelpers.GetUninitializedObject(presentationSourceType);
            var rootField = presentationSourceType
                .GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
                .First(field => typeof(Visual).IsAssignableFrom(field.FieldType));
            rootField.SetValue(source, this);

            var timer = Activator.CreateInstance(
                typeof(DefaultRenderTimer),
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                binder: null,
                args: [60],
                culture: null
            )!;
            var loopType = typeof(Visual).Assembly.GetType(
                "Avalonia.Rendering.DefaultRenderLoop",
                throwOnError: true
            )!;
            var loop = Activator.CreateInstance(
                loopType,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                binder: null,
                args: [timer],
                culture: null
            )!;
            var compositor = Activator.CreateInstance(
                typeof(Compositor),
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                binder: null,
                args: [loop, null, true],
                culture: null
            );
            var rendererType = typeof(Visual).Assembly.GetType(
                "Avalonia.Rendering.Composition.CompositingRenderer",
                throwOnError: true
            )!;
            var renderer = Activator.CreateInstance(
                rendererType,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                binder: null,
                args: [source, compositor, new Func<IEnumerable<IPlatformRenderSurface>>(() => [])],
                culture: null
            );
            var rendererField = presentationSourceType
                .GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
                .First(field =>
                    field.Name.Contains("renderer", StringComparison.OrdinalIgnoreCase)
                    && field.FieldType.IsAssignableFrom(rendererType)
                );
            rendererField.SetValue(source, renderer);

            OnAttachedToVisualTreeCore(new VisualTreeAttachmentEventArgs(this, source));
        }

        public static void ApplyControlTemplate(TemplatedControl control)
        {
            typeof(StyledElement)
                .GetMethod("ApplyStyling", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
                .Invoke(control, null);
            control.ApplyTemplate();
        }

        public static IDisposable LoadApplicationResources()
        {
            var locatorType = typeof(AvaloniaLocator);
            const BindingFlags staticMembers =
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            var scope = (IDisposable)locatorType.GetMethod("EnterScope", staticMembers)!
                .Invoke(null, null)!;
            try
            {
                var locator = locatorType.GetProperty("CurrentMutable", staticMembers)!
                    .GetValue(null)!;
                var app = new App();
                var binding = locatorType.GetMethod("Bind", Type.EmptyTypes)!
                    .MakeGenericMethod(typeof(Application))
                    .Invoke(locator, null)!;
                binding.GetType().GetMethod("ToConstant")!.MakeGenericMethod(typeof(App)).Invoke(binding, [app]);
                Avalonia.Skia.SkiaPlatform.Initialize();
                app.Initialize();
                return scope;
            }
            catch
            {
                scope.Dispose();
                throw;
            }
        }

        public static Task RunOnUiThreadAsync(Action action) =>
            RunOnUiThreadAsync(() =>
            {
                action();
                return Task.CompletedTask;
            });

        public static async Task RunOnUiThreadAsync(Func<Task> action)
        {
            await EnsureUiThreadAsync();
            await Dispatcher.UIThread.InvokeAsync(action);
        }

        private static Task EnsureUiThreadAsync()
        {
            lock (InitGate)
            {
                if (_uiReady is not null)
                    return _uiReady.Task;
                _uiReady = new(TaskCreationOptions.RunContinuationsAsynchronously);
                var thread = new Thread(() =>
                {
                    try
                    {
                        var managedImplType = typeof(Dispatcher)
                            .Assembly.GetTypes()
                            .First(t => t.Name == "ManagedDispatcherImpl");
                        var managedImpl = Activator.CreateInstance(
                            managedImplType,
                            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                            binder: null,
                            args: [null],
                            culture: null
                        );
                        var dispatcher = (Dispatcher)
                            Activator.CreateInstance(
                                typeof(Dispatcher),
                                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                                binder: null,
                                args: [managedImpl],
                                culture: null
                            )!;
                        var uiThreadField = typeof(Dispatcher).GetField(
                            "s_uiThread",
                            BindingFlags.Static | BindingFlags.NonPublic
                        )!;
                        uiThreadField.SetValue(null, dispatcher);
                        _uiReady.TrySetResult();
                        dispatcher.MainLoop(CancellationToken.None);
                    }
                    catch (Exception exception)
                    {
                        _uiReady.TrySetException(exception);
                    }
                })
                {
                    IsBackground = true,
                    Name = "AvaloniaTestUiThread",
                };
                thread.Start();
                return _uiReady.Task;
            }
        }
    }

    private static double ValueAt(WaveformDescriptor descriptor, double elapsedSeconds) =>
        StimulusWaveformControl.GetDirectCurrent(
            descriptor,
            elapsedSeconds,
            durationSeconds: 60d,
            amplitude: descriptor.Current
        );

    private static double ShamValueAt(WaveformDescriptor descriptor, double elapsedSeconds) =>
        StimulusWaveformControl.GetShamDirectCurrent(
            descriptor,
            elapsedSeconds,
            durationSeconds: 150d,
            amplitude: descriptor.Current
        );

    private static double ShamAlternatingValueAt(
        WaveformDescriptor descriptor,
        double elapsedSeconds
    ) =>
        StimulusWaveformControl.GetShamAlternatingCurrent(
            descriptor,
            elapsedSeconds,
            amplitude: descriptor.Current
        );

    private static double ShamAlternatingValueAtNormalizedTime(
        WaveformDescriptor descriptor,
        double normalizedTime
    ) =>
        ShamAlternatingValueAt(
            descriptor,
            StimulusWaveformControl.GetTimeWindowMilliseconds(descriptor) / 1000d * normalizedTime
        );

    private static WaveformDescriptor CreateTdcs(StimulusDirection direction, double rampSeconds) =>
        CreateDescriptor(StimulusKind.TDcs, direction, rampSeconds: rampSeconds);

    private static WaveformDescriptor CreateShamDirect(
        StimulusDirection direction,
        double rampSeconds
    ) => CreateDescriptor(StimulusKind.Sham, direction, rampSeconds: rampSeconds);

    private static WaveformDescriptor CreateShamAlternating(double frequency) =>
        CreateDescriptor(
            StimulusKind.Sham,
            StimulusDirection.Bidirectional,
            frequency: frequency,
            shamMode: ShamWaveformMode.Alternating
        );

    private static WaveformDescriptor CreateDescriptor(
        StimulusKind kind,
        StimulusDirection direction,
        double rampSeconds = 7d,
        double frequency = 40d,
        ShamWaveformMode shamMode = ShamWaveformMode.Direct,
        double current = 2d,
        double dutyPercent = 79d
    ) =>
        new(
            kind,
            StimulusArrayMode.DualChannel,
            direction,
            shamMode,
            current,
            rampSeconds,
            frequency,
            dutyPercent
        );
}

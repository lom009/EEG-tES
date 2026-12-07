using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using EGGtCSPlatform.Communication.Core;
using EGGtCSPlatform.DeviceSdk;
using EGGtCSPlatform.Interfaces;
using EGGtCSPlatform.MainApp;
using EGGtCSPlatform.Persistence;
using EGGtCSPlatform.Services;
using EGGtCSPlatform.ViewModels;
using EGGtCSPlatform.ViewModels.Pages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Xunit;

namespace EGGtCSPlatform.Tests;

public sealed partial class SingleStimulusExperimentTests
{
    [Fact]
    public async Task EnvelopeSetupRoundTripsThroughDatabaseWithoutCreatingRun()
    {
        await using var fixture = new DatabaseFixture();
        var id = await fixture.InitializeAsync();
        var persistence = new ExperimentPersistenceService(
            fixture.Factory,
            new CurrentOperatorContext(),
            fixture.Mapping
        );
        var original = Template();
        var configuration = original with
        {
            StimulusConfiguration = original.StimulusConfiguration with
            {
                Kind = StimulusKind.EnvelopeTAcs,
                Direction = StimulusDirection.Bidirectional,
                Envelope = new EnvelopeParameters(DelayMilliseconds: 125, IsDeviceSetup: true),
            },
        };
        await persistence.SaveConfigurationAsync(id, configuration, []);
        var loaded = await persistence.LoadTemplateAsync(id);
        Assert.Equal(
            configuration.StimulusConfiguration.Envelope,
            loaded.StimulusConfiguration.Envelope
        );
        Assert.Equal(
            configuration.StimulusConfiguration.Targets[0].PeakCurrent,
            loaded.StimulusConfiguration.Targets[0].PeakCurrent
        );
        Assert.Equal(StimulusKind.EnvelopeTAcs, loaded.StimulusConfiguration.Kind);
        await using var db = fixture.Factory.CreateDbContext();
        Assert.Empty(await db.ExperimentRuns.ToListAsync());
    }

    [Theory]
    [InlineData(ExperimentRunMode.Manual, 1)]
    [InlineData(ExperimentRunMode.Automatic, 2)]
    public async Task AcquisitionOnlyPersistsActualStagesAndPackageRoundTrips(
        ExperimentRunMode mode,
        int cycles
    )
    {
        await using var fixture = new DatabaseFixture();
        fixture.Mapping.Save(
            32,
            ElectrodePositionCatalog
                .Default.ElectrodeIds.Select(id => new EegPhysicalChannelMapping(
                    id,
                    id == "C3" ? 1 : null
                ))
                .ToArray()
        );
        var experimentId = await fixture.InitializeAsync();
        var persistence = new ExperimentPersistenceService(
            fixture.Factory,
            new CurrentOperatorContext(),
            fixture.Mapping
        );
        var template = Template() with
        {
            CreationMode = ExperimentCreationMode.AcquisitionOnly,
            AcquisitionChannels = ["C3"],
            ReferenceChannel = "FCz",
            GroundChannel = "AFz",
            Timing = new ExperimentTimingTemplate(mode, 100, 50, 0, 0, cycles),
        };
        // Legacy stimulus data is irrelevant to a newly saved acquisition-only configuration.
        await persistence.SaveConfigurationAsync(experimentId, template, []);
        var saved = await persistence.LoadTemplateAsync(experimentId);
        Assert.Empty(saved.StimulusConfiguration.Targets);
        Assert.Empty(saved.StimulusElectrodes);
        Assert.Equal(0, saved.Timing.StimulationMilliseconds);
        Assert.Equal(0, saved.Timing.RecoveryMilliseconds);

        await using var runtime = new DeviceRuntime.DeviceRuntimeBuilder().UseSimulation().Build();
        await foreach (var candidate in runtime.Discovery.DiscoverAsync(TimeSpan.Zero))
            await runtime.ConnectVerifiedAsync(candidate);
        using var service = new DeviceExperimentRunService(runtime.Devices, fixture.Mapping);
        await using var coordinator = new ExperimentRunPersistenceCoordinator(
            fixture.Factory,
            fixture.Session
        );
        var source = Route(experimentId);
        var route = new ExperimentRunRouteData(
            source.ExperimentId,
            source.SubjectId,
            source.StimulusConfiguration,
            source.StimulusElectrodes,
            ["C3"],
            "FCz",
            "AFz",
            500,
            DeviceSdk.DeviceId.Simulator.Value,
            experimentId,
            importedTiming: template.Timing,
            creationMode: ExperimentCreationMode.AcquisitionOnly
        );
        using var model = new ExperimentRunPageViewModel(
            route,
            new AcquisitionTestRouter(),
            service,
            timingOptions: new ExperimentRunTimingOptions
            {
                DurationMinimumMilliseconds = 1,
                DurationStepMilliseconds = 1,
            },
            persistence: coordinator,
            eegChannelMappings: fixture.Mapping
        );
        Assert.True(model.IsManualMode);
        Assert.Equal(1, model.CycleCount);
        await model.StartAcquisitionCommand.ExecuteAsync(null);
        Assert.True(model.IsCompleted);

        await using var db = fixture.Factory.CreateDbContext();
        var run = await db.ExperimentRuns.SingleAsync();
        Assert.Equal(ExperimentRunStatus.Completed, run.Status);
        Assert.Equal(0, run.StimulationDurationMilliseconds);
        Assert.Equal(0, run.RecoveryDurationMilliseconds);
        var events = await db.ExperimentEvents.OrderBy(x => x.Sequence).ToListAsync();
        Assert.Equal(ExperimentEventKind.Acquisition, Assert.Single(events).Kind);
        Assert.Equal(ExperimentRunMode.Manual.ToString(), run.RunMode);
        Assert.Equal(1, run.CycleCount);
        Assert.Equal(0, run.BlankingDurationMilliseconds);
        var history = await persistence.LoadHistoricalRunAsync(run.Id);
        Assert.Single(history.HistoricalResult!.StageIntervals);
        Assert.Equal(0.1, history.HistoricalResult.StageIntervals.Last().EndSeconds, 8);
        using var replay = new ExperimentRunPageViewModel(
            history,
            new AcquisitionTestRouter(),
            service
        );
        Assert.Single(replay.TimelineSegments);

        var serializer = new ExperimentPackageSerializer(
            StimulusCapabilityProfile.Default,
            ElectrodePositionCatalog.Default,
            fixture.Mapping,
            new ApplicationVersionProvider()
        );
        await using var raw = new FileEegRawPacketStore(fixture.Directory);
        var export = new EegExportService(
            fixture.Factory,
            persistence,
            serializer,
            new NoReveal(),
            new EegArtifactFinalizer(),
            raw
        );
        var result = await export.ExportAsync(
            run.Id,
            new EegExportSelection(false, false, true),
            fixture.Directory,
            revealResult: false
        );
        var imported = await serializer.ReadAsync(Assert.Single(result.Paths));
        Assert.Equal(ExperimentCreationMode.AcquisitionOnly, imported.CreationMode);
        Assert.Equal(
            AcquisitionOnlyConfiguration.NormalizeTiming(template.Timing),
            imported.Timing
        );
        Assert.Empty(imported.StimulusElectrodes);
        Assert.Equal(new[] { "C3" }, imported.AcquisitionChannels);

        var json = JsonNode.Parse(await File.ReadAllTextAsync(result.Paths[0]))!.AsObject();
        json["timing"]!["mode"] = (int)mode;
        json["timing"]!["cycleCount"] = cycles;
        json["timing"]!["blankingMilliseconds"] = 50;
        json.Remove("stimulus");
        var missingStimulusFile = Path.Combine(fixture.Directory, "missing-stimulus.expp");
        await File.WriteAllTextAsync(missingStimulusFile, json.ToJsonString());
        var legacyImported = await serializer.ReadAsync(missingStimulusFile);
        Assert.Equal(ExperimentCreationMode.AcquisitionOnly, legacyImported.CreationMode);
        Assert.Equal(
            AcquisitionOnlyConfiguration.NormalizeTiming(template.Timing),
            legacyImported.Timing
        );
    }

    private sealed class AcquisitionTestRouter : INavigationRouter
    {
        public void Navigate(ApplicationPageNames route) { }

        public void Navigate(StartExperimentRouteData route) { }

        public void Navigate(StimulusConfigurationRouteData route) { }

        public void Navigate(ElectrodeConfigurationRouteData route) { }

        public void Navigate(ExperimentRunRouteData route) { }

        public void Navigate(ExperimentRerunRouteData route) { }

        public void GoBack() { }

        public void GoHome() { }
    }

    [Fact]
    public void DefaultsAndDurationValidationUseExistingDurationModel()
    {
        using var model = new SingleStimulusExperimentDialogViewModel(Route(), new RunService());
        Assert.Equal(10m, model.Duration.DurationValue);
        Assert.Equal("min", model.Duration.SelectedUnit!.Label);
        Assert.True(model.CanStart);
        Assert.False(model.CanEmergencyStop);
        model.Duration.SelectedUnit = model.Duration.Units[1];
        Assert.Equal(600m, model.Duration.DurationValue);
        model.Duration.DurationValue = 1;
        Assert.False(model.CanStart); // Two seven-second ramps do not fit.
        model.Duration.DurationValue = 15;
        Assert.True(model.CanStart);
        model.Duration.DurationValue = 15.5m;
        Assert.False(model.CanStart);
        model.Duration.DurationValue = 65536;
        Assert.False(model.CanStart);
    }

    [Fact]
    public async Task CompletedDialogMustCloseAndNewDialogCreatesIndependentRun()
    {
        var service = new RunService();
        using var model = new SingleStimulusExperimentDialogViewModel(Route(), service);
        model.Show();
        await model.StartCommand.ExecuteAsync(null);
        Assert.Equal("已结束", model.StatusText);
        Assert.Equal(TimeSpan.FromMinutes(10), model.Elapsed);
        Assert.True(model.IsFinished);
        Assert.False(model.CanEdit);
        Assert.False(model.CanStart);
        Assert.Equal("0分0秒", model.RemainingText);
        await model.StartCommand.ExecuteAsync(null);
        Assert.Single(service.Requests);
        model.CloseExperimentCommand.Execute(null);
        Assert.False(model.IsDialogOpen);
        using var reopened = new SingleStimulusExperimentDialogViewModel(Route(), service);
        reopened.Duration.DurationValue = 2;
        await reopened.StartCommand.ExecuteAsync(null);
        Assert.Equal(2, service.Requests.Count);
        Assert.NotEqual(service.Requests[0].RecordingId, service.Requests[1].RecordingId);
        Assert.All(
            service.Requests,
            request =>
            {
                Assert.Empty(request.ChannelIds);
                Assert.Equal(TimeSpan.Zero, request.TimelineOffset);
                Assert.NotNull(request.StimulusConfiguration);
                Assert.Equal(2, request.StimulusElectrodes!.Count);
            }
        );
        Assert.Equal(TimeSpan.FromMinutes(2), service.Requests[1].Duration);
        Assert.Equal(0, service.Acquisitions + service.Recordings + service.Automatic);
    }

    [Fact]
    public async Task RunningLocksCloseDurationAndDuplicateStartThenStopUnlocks()
    {
        var service = new RunService { Block = true };
        using var model = new SingleStimulusExperimentDialogViewModel(Route(), service);
        model.Show();
        var run = model.StartCommand.ExecuteAsync(null);
        Assert.True(model.IsRunning);
        Assert.False(model.CanClose);
        Assert.False(model.CanEdit);
        Assert.False(model.StartCommand.CanExecute(null));
        model.CloseExperimentCommand.Execute(null);
        model.OverlayDismissCommand.Execute(null);
        Assert.True(model.IsDialogOpen);
        await model.StartCommand.ExecuteAsync(null);
        Assert.Single(service.Requests);
        await model.EmergencyStopCommand.ExecuteAsync(null);
        await run;
        Assert.Equal("已紧急停止", model.StatusText);
        Assert.False(model.CanStart);
        Assert.False(model.CanEdit);
        Assert.True(model.IsFinished);
        model.CloseExperimentCommand.Execute(null);
        Assert.False(model.IsDialogOpen);
    }

    [Fact]
    public async Task FailedStopStaysLockedAndCanBeRetried()
    {
        var service = new RunService
        {
            Block = true,
            StopFailure = new IOException("disconnected"),
        };
        using var model = new SingleStimulusExperimentDialogViewModel(Route(), service);
        var run = model.StartCommand.ExecuteAsync(null);
        await model.EmergencyStopCommand.ExecuteAsync(null);
        await run;
        Assert.Equal("停止未确认", model.StatusText);
        Assert.False(model.IsFinished);
        Assert.False(model.CanClose);
        Assert.False(model.CanStart);
        Assert.True(model.CanEmergencyStop);
        service.StopFailure = null;
        await model.EmergencyStopCommand.ExecuteAsync(null);
        Assert.Equal("已紧急停止", model.StatusText);
        Assert.True(model.IsFinished);
        Assert.False(model.HasError);
        Assert.True(model.CanClose);
        Assert.Equal(2, service.Stops);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task StartFailureReportsErrorAndUnconfirmedStopDoesNotEnableRestart(
        bool stopFailed
    )
    {
        var service = new RunService
        {
            StartFailure = new StimulationException(
                StimulationFailureKind.StartRejected,
                "rejected",
                stopCommandRequested: true,
                stopFailure: stopFailed ? "timeout" : null
            ),
        };
        using var model = new SingleStimulusExperimentDialogViewModel(Route(), service);
        await model.StartCommand.ExecuteAsync(null);
        Assert.True(model.HasError);
        Assert.Equal(!stopFailed, model.CanStart);
        Assert.Equal(!stopFailed, model.CanClose);
        Assert.False(model.IsFinished);
        if (!stopFailed)
        {
            service.StartFailure = null;
            await model.StartCommand.ExecuteAsync(null);
            Assert.True(model.IsFinished);
            Assert.Equal(2, service.Requests.Count);
        }
    }

    [Fact]
    public async Task CountdownUsesTelemetryRoundsUpAndZeroDoesNotCompleteRun()
    {
        var service = new RunService { Block = true };
        using var model = new SingleStimulusExperimentDialogViewModel(Route(), service);
        Assert.False(model.ShowRemaining);
        var run = model.StartCommand.ExecuteAsync(null);
        Assert.True(model.ShowRemaining);
        Assert.Equal("10分0秒", model.RemainingText);
        service.Progress(-1);
        Assert.Equal("10分0秒", model.RemainingText);
        service.Progress(37.2);
        Assert.Equal("9分23秒", model.RemainingText);
        service.Progress(36);
        Assert.Equal("9分23秒", model.RemainingText);
        service.Progress(599.1);
        Assert.Equal("0分1秒", model.RemainingText);
        service.Progress(601);
        Assert.Equal("0分0秒", model.RemainingText);
        Assert.False(model.IsFinished);
        Assert.False(model.CanClose);
        await model.EmergencyStopCommand.ExecuteAsync(null);
        await run;
    }

    [Fact]
    public async Task EmergencyStopFreezesRemainingAndLateTelemetryCannotChangeResult()
    {
        var service = new RunService { Block = true };
        using var model = new SingleStimulusExperimentDialogViewModel(Route(), service);
        var run = model.StartCommand.ExecuteAsync(null);
        service.Progress(37);
        await model.EmergencyStopCommand.ExecuteAsync(null);
        await run;
        Assert.Equal("9分23秒", model.RemainingText);
        service.Progress(50);
        Assert.Equal("9分23秒", model.RemainingText);
        Assert.Equal(SingleStimulusRunState.Interrupted, model.State);
        Assert.False(model.CanStart);
    }

    [Fact]
    public async Task CountdownSupportsMaximumDeviceDurationAndSecondsUnit()
    {
        var service = new RunService { Block = true };
        using var model = new SingleStimulusExperimentDialogViewModel(Route(), service);
        model.Duration.SelectedUnit = model.Duration.Units[1];
        model.Duration.DurationValue = 65535;
        var run = model.StartCommand.ExecuteAsync(null);
        Assert.Equal("1092分15秒", model.RemainingText);
        await model.EmergencyStopCommand.ExecuteAsync(null);
        await run;
    }

    [Fact]
    public async Task TelemetrySubscriptionIsRemovedOnClose()
    {
        var service = new RunService();
        var model = new SingleStimulusExperimentDialogViewModel(Route(), service);
        Assert.Equal(1, service.Subscribers);
        await model.StartCommand.ExecuteAsync(null);
        model.Dispose();
        Assert.Equal(0, service.Subscribers);
    }

    [Fact]
    public void HistoricalDialogDoesNotNeedRawFilesOrSubscribeToDevice()
    {
        var service = new RunService();
        var history = new HistoricalExperimentRunContext(
            Guid.NewGuid(),
            string.Empty,
            ExperimentRunStatus.InterruptedByUser,
            DateTimeOffset.UnixEpoch,
            DateTimeOffset.UnixEpoch.AddSeconds(27),
            new Dictionary<int, string>(),
            [],
            LogicalTimelineEndSeconds: 12
        );
        using var model = new SingleStimulusExperimentDialogViewModel(
            Route(history: history),
            service
        );
        Assert.True(model.IsReadOnly);
        Assert.False(model.CanStart);
        Assert.True(model.CanClose);
        Assert.Equal(TimeSpan.FromSeconds(12), model.Elapsed);
        Assert.Equal("已紧急停止", model.StatusText);
        Assert.Equal(0, service.Subscribers);
    }

    [Fact]
    public async Task MigrationKeepsOldModeAndExplicitSingleModeIsPersistedAsZero()
    {
        await using var fixture = new DatabaseFixture();
        await using var db = fixture.Factory.CreateDbContext();
        await db.GetService<IMigrator>().MigrateAsync("20260910130000_RenameGenerationParameters");
        await db.Database.ExecuteSqlRawAsync(
            """
            INSERT INTO Operators (Username,NormalizedUsername,PasswordSalt,PasswordHash,PasswordIterations,IsEnabled,CreatedAtUtc)
            VALUES ('old','old',X'01',X'01',1,1,'2026-09-01');
            INSERT INTO Subjects (SubjectCode,NormalizedSubjectCode,CreatedAtUtc) VALUES ('old','old','2026-09-01');
            INSERT INTO Experiments (ExperimentCode,ScheduledAt,Remarks,Status,CreatedAtUtc,UpdatedAtUtc,OperatorId,SubjectId)
            VALUES ('old','2026-09-01','',0,'2026-09-01','2026-09-01',1,1);
            """
        );
        await db.Database.MigrateAsync();
        Assert.False(db.Database.HasPendingModelChanges());
        var old = await db.Experiments.SingleAsync();
        Assert.Equal(ExperimentCreationMode.AcquisitionAndStimulation, old.CreationMode);
        var added = CreateExperiment();
        added.CreationMode = ExperimentCreationMode.StimulusOnly;
        db.Experiments.Add(added);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        Assert.Equal(
            ExperimentCreationMode.StimulusOnly,
            (await db.Experiments.SingleAsync(x => x.Id == added.Id)).CreationMode
        );
    }

    [Fact]
    public async Task TwoRunsPersistTimingAndHistoryWithoutEegFilesAndPackageRoundTrips()
    {
        await using var fixture = new DatabaseFixture();
        var experimentId = await fixture.InitializeAsync();
        var persistence = new ExperimentPersistenceService(
            fixture.Factory,
            new CurrentOperatorContext(),
            fixture.Mapping
        );
        await persistence.SaveConfigurationAsync(experimentId, Template(), []);
        await using var coordinator = new ExperimentRunPersistenceCoordinator(
            fixture.Factory,
            fixture.Session
        );
        var service = new RunService();
        using (
            var model = new SingleStimulusExperimentDialogViewModel(
                Route(experimentId),
                service,
                coordinator
            )
        )
        {
            await model.StartCommand.ExecuteAsync(null);
            model.CloseExperimentCommand.Execute(null);
        }
        await persistence.SaveConfigurationAsync(experimentId, Template(), []);
        using (
            var model = new SingleStimulusExperimentDialogViewModel(
                Route(experimentId),
                service,
                coordinator
            )
        )
        {
            model.Duration.DurationValue = 2;
            service.Block = true;
            var run = model.StartCommand.ExecuteAsync(null);
            await service.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
            await model.EmergencyStopCommand.ExecuteAsync(null);
            await run;
        }
        await using var db = fixture.Factory.CreateDbContext();
        var runs = await db.ExperimentRuns.ToListAsync();
        Assert.Equal(2, runs.Count);
        Assert.Single(runs, run => run.Status == ExperimentRunStatus.Completed);
        Assert.Single(runs, run => run.Status == ExperimentRunStatus.InterruptedByUser);
        Assert.All(
            runs,
            run =>
            {
                Assert.Equal(0, run.AcquisitionDurationMilliseconds);
                Assert.Equal(0, run.BlankingDurationMilliseconds);
                Assert.Equal(0, run.RecoveryDurationMilliseconds);
            }
        );
        Assert.Empty(await db.EegFiles.ToListAsync());
        Assert.All(
            await db.ExperimentEvents.ToListAsync(),
            item => Assert.Equal(ExperimentEventKind.Stimulation, item.Kind)
        );
        Assert.DoesNotContain(
            await db.ExperimentElectrodes.ToListAsync(),
            item => string.IsNullOrEmpty(item.SiteId)
        );
        var changed = Template();
        await persistence.SaveConfigurationAsync(
            experimentId,
            changed with
            {
                StimulusConfiguration = changed.StimulusConfiguration with { RampSeconds = 2 },
            },
            []
        );
        var historical = await persistence.LoadHistoricalRunAsync(runs[0].Id);
        Assert.Equal(7, historical.StimulusConfiguration.RampSeconds);
        Assert.Equal(ExperimentCreationMode.StimulusOnly, historical.CreationMode);
        Assert.Empty(historical.AcquisitionChannels);
        Assert.Equal(string.Empty, historical.HistoricalResult!.RawFilePath);
        var template = await persistence.LoadTemplateAsync(experimentId);
        Assert.Equal(ExperimentCreationMode.StimulusOnly, template.CreationMode);
        var serializer = new ExperimentPackageSerializer(
            StimulusCapabilityProfile.Default with
            {
                StimulusSiteIds = template.StimulusElectrodes.Select(x => x.SiteId).ToHashSet(),
            },
            ElectrodePositionCatalog.Default,
            fixture.Mapping,
            new ApplicationVersionProvider()
        );
        var file = Path.Combine(fixture.Directory, "single.expp");
        await serializer.WriteAsync(file, template);
        var imported = await serializer.ReadAsync(file);
        Assert.Equal(ExperimentCreationMode.StimulusOnly, imported.CreationMode);
        Assert.Empty(imported.AcquisitionChannels);
        Assert.Equal(template.Timing, imported.Timing);
        var json = JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject();
        json.Remove("creationMode");
        var legacy = JsonSerializer.Deserialize<ExperimentPackageV1>(
            json.ToJsonString(),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
            }
        );
        Assert.Equal(ExperimentCreationMode.AcquisitionAndStimulation, legacy!.CreationMode);
        await using var raw = new FileEegRawPacketStore(fixture.Directory);
        var export = new EegExportService(
            fixture.Factory,
            persistence,
            serializer,
            new NoReveal(),
            new EegArtifactFinalizer(),
            raw
        );
        var first = runs.Single(r => r.Status == ExperimentRunStatus.Completed);
        var result = await export.ExportAsync(
            first.Id,
            new EegExportSelection(false, false, true),
            fixture.Directory,
            revealResult: false
        );
        var exported = await serializer.ReadAsync(Assert.Single(result.Paths));
        Assert.Equal(
            first.StimulationDurationMilliseconds,
            exported.Timing.StimulationMilliseconds
        );
        Assert.Equal(7, exported.StimulusConfiguration.RampSeconds);
        var noEeg = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            export.ExportAsync(
                first.Id,
                new EegExportSelection(true, false, false),
                fixture.Directory,
                revealResult: false
            )
        );
        Assert.Contains("没有脑电采集数据", noEeg.Message);
    }

    [Fact]
    public async Task SharedDeviceServiceCompletesSingleStimulationOnSimulator()
    {
        await using var fixture = new DatabaseFixture();
        await using var runtime = new DeviceRuntime.DeviceRuntimeBuilder().UseSimulation().Build();
        await foreach (var candidate in runtime.Discovery.DiscoverAsync(TimeSpan.Zero))
            await runtime.ConnectVerifiedAsync(candidate);
        using var service = new DeviceExperimentRunService(runtime.Devices, fixture.Mapping);
        var source = Route();
        var route = new ExperimentRunRouteData(
            source.ExperimentId,
            source.SubjectId,
            source.StimulusConfiguration with
            {
                RampSeconds = 0,
            },
            source.StimulusElectrodes,
            [],
            "",
            "",
            500,
            deviceId: DeviceSdk.DeviceId.Simulator.Value,
            creationMode: ExperimentCreationMode.StimulusOnly
        );
        using var model = new SingleStimulusExperimentDialogViewModel(route, service);
        model.Duration.SelectedUnit = model.Duration.Units[1];
        model.Duration.DurationValue = 1;
        await model.StartCommand.ExecuteAsync(null).WaitAsync(TimeSpan.FromSeconds(10));
        Assert.False(model.HasError, model.ErrorText);
        Assert.Equal("已结束", model.StatusText);
        Assert.Equal(TimeSpan.FromSeconds(1), model.Elapsed);
    }

    [Fact]
    public async Task SingleStimulusDialogForTpcsPreservesPulseParadigmAndAnimatesDuringDelivery()
    {
        var plan = new StimulusModeConfigurationViewModel(StimulusKind.TPcs);
        var planDescriptor = plan.CreateWaveformDescriptor();
        var snapshot = plan.CreateSnapshot();
        var targetId = snapshot.Targets[0].TargetId;
        var assignments = new[]
        {
            new StimulusElectrodeAssignment("Fz", targetId, 9, StimulationChannelRole.FixedActive),
            new StimulusElectrodeAssignment("CP4", targetId, 1, StimulationChannelRole.Selectable),
        };
        var route = new ExperimentRunRouteData(
            "EXP-TPCS-001",
            "SUB-TPCS-001",
            ExperimentStimulusConfigurationSnapshot.From(snapshot, assignments),
            assignments,
            [],
            string.Empty,
            string.Empty,
            500,
            creationMode: ExperimentCreationMode.StimulusOnly
        );
        var service = new RunService
        {
            Block = true,
            ConfirmStartGate = new(TaskCreationOptions.RunContinuationsAsynchronously),
            CompletionGate = new(TaskCreationOptions.RunContinuationsAsynchronously),
        };
        using var model = new SingleStimulusExperimentDialogViewModel(route, service);

        Assert.Equal("1.80 mA", model.CurrentText);
        Assert.Equal("未开始", model.StatusText);
        Assert.Equal(planDescriptor, model.Waveform);
        Assert.Equal(StimulusKind.TPcs, model.Waveform.Kind);
        Assert.False(model.IsDeliveringStimulation);

        var run = model.StartCommand.ExecuteAsync(null);
        await service.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        service.ConfirmStartGate.SetResult();
        await service.Confirmed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal("tPCS刺激中", model.StatusText);
        Assert.True(model.IsDeliveringStimulation);

        service.CompletionGate.SetResult();
        await run.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(model.IsDeliveringStimulation);
        Assert.Equal("已结束", model.StatusText);
    }

    [Fact]
    public async Task ApplicationExitCancellationPreservesExitStatus()
    {
        await using var fixture = new DatabaseFixture();
        var id = await fixture.InitializeAsync();
        await using var coordinator = new ExperimentRunPersistenceCoordinator(
            fixture.Factory,
            fixture.Session
        );
        var service = new RunService { Block = true };
        using var model = new SingleStimulusExperimentDialogViewModel(
            Route(id),
            service,
            coordinator
        );
        var running = model.StartCommand.ExecuteAsync(null);
        await service.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await coordinator.RequestInterruptionAsync("application-exit");
        await running;
        await coordinator.FinishAsync(
            ExperimentRunStatus.InterruptedByExit,
            ExperimentIncidentKind.ApplicationExit
        );
        await using var db = fixture.Factory.CreateDbContext();
        Assert.Equal(
            ExperimentRunStatus.InterruptedByExit,
            (await db.ExperimentRuns.SingleAsync()).Status
        );
        Assert.False(model.HasError);
    }

    [Fact]
    public async Task FailedStopKeepsApplicationExitProtectionUntilStopIsConfirmed()
    {
        await using var fixture = new DatabaseFixture();
        var id = await fixture.InitializeAsync();
        await using var coordinator = new ExperimentRunPersistenceCoordinator(
            fixture.Factory,
            fixture.Session
        );
        var service = new RunService { Block = true, StopFailure = new IOException("timeout") };
        using var model = new SingleStimulusExperimentDialogViewModel(
            Route(id),
            service,
            coordinator
        );
        var running = model.StartCommand.ExecuteAsync(null);
        await service.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await model.EmergencyStopCommand.ExecuteAsync(null);
        await running;
        Assert.True(coordinator.IsActive);
        Assert.False(model.CanClose);
        await using (var db = fixture.Factory.CreateDbContext())
            Assert.Contains(
                await db.ExperimentIncidents.ToListAsync(),
                x => x.Kind == ExperimentIncidentKind.DeviceFailure
            );
        service.StopFailure = null;
        await model.EmergencyStopCommand.ExecuteAsync(null);
        Assert.False(coordinator.IsActive);
        Assert.False(model.CanStart);
        Assert.True(model.IsFinished);
        Assert.True(model.CanClose);
    }

    [Fact]
    public async Task DeliveringStimulationIsFalseBeforeDeviceConfirmsStartAndDuringPersistenceStages()
    {
        var persistence = new GatedPersistenceCoordinator();
        var service = new RunService
        {
            Block = true,
            ConfirmStartGate = new(TaskCreationOptions.RunContinuationsAsynchronously),
            CompletionGate = new(TaskCreationOptions.RunContinuationsAsynchronously),
        };
        using var model = new SingleStimulusExperimentDialogViewModel(
            Route(databaseId: 42),
            service,
            persistence
        );
        var deliveringTransitions = new List<bool>();
        var deliveredTrue = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        model.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(SingleStimulusExperimentDialogViewModel.IsDeliveringStimulation))
            {
                deliveringTransitions.Add(model.IsDeliveringStimulation);
                if (model.IsDeliveringStimulation)
                    deliveredTrue.TrySetResult();
            }
        };

        Assert.False(model.IsDeliveringStimulation);

        var run = model.StartCommand.ExecuteAsync(null);
        await persistence.PrepareEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(SingleStimulusRunState.Starting, model.State);
        Assert.True(model.IsRunning);
        Assert.False(model.IsDeliveringStimulation);

        persistence.PrepareGate.SetResult();
        await service.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(SingleStimulusRunState.Running, model.State);
        Assert.True(model.IsRunning);
        Assert.False(model.IsDeliveringStimulation);
        Assert.Empty(deliveringTransitions);

        service.ConfirmStartGate.SetResult();
        await deliveredTrue.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(model.IsDeliveringStimulation);
        Assert.Equal([true], deliveringTransitions);

        service.CompletionGate.SetResult();
        await persistence.CompleteEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(SingleStimulusRunState.Running, model.State);
        Assert.False(model.IsDeliveringStimulation);
        Assert.Equal([true, false], deliveringTransitions);

        persistence.CompleteGate.SetResult();
        await run.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(SingleStimulusRunState.Completed, model.State);
        Assert.False(model.IsRunning);
        Assert.False(model.IsDeliveringStimulation);
    }

    [Fact]
    public async Task DeliveringStimulationBecomesFalseImmediatelyOnStopAndStaysFalseDuringStopUnconfirmed()
    {
        var service = new RunService
        {
            Block = true,
            StopFailure = new IOException("disconnected"),
            StopGate = new(TaskCreationOptions.RunContinuationsAsynchronously),
        };
        var errors = new GatedErrorDialogService();
        using var model = new SingleStimulusExperimentDialogViewModel(
            Route(),
            service,
            errors: errors
        );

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

        var run = model.StartCommand.ExecuteAsync(null);
        await deliveredTrue.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(model.IsDeliveringStimulation);

        var stop = model.EmergencyStopCommand.ExecuteAsync(null);
        await service.StopEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(SingleStimulusRunState.Stopping, model.State);
        Assert.False(model.IsDeliveringStimulation);

        service.StopGate.SetResult();
        await errors.Shown.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(SingleStimulusRunState.StopUnconfirmed, model.State);
        Assert.True(model.StopUnconfirmed);
        Assert.False(model.IsDeliveringStimulation);

        errors.Release.SetResult();
        await stop.WaitAsync(TimeSpan.FromSeconds(5));
        await run.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(SingleStimulusRunState.StopUnconfirmed, model.State);
        Assert.False(model.IsDeliveringStimulation);

        service.StopFailure = null;
        service.StopGate = null;
        await model.EmergencyStopCommand.ExecuteAsync(null);
        Assert.Equal(SingleStimulusRunState.Interrupted, model.State);
        Assert.False(model.IsDeliveringStimulation);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DeliveringStimulationStaysFalseWhileStartFailureErrorDialogIsPending(
        bool stopFailed
    )
    {
        var service = new RunService
        {
            StartFailure = new StimulationException(
                StimulationFailureKind.StartRejected,
                "rejected",
                stopCommandRequested: true,
                stopFailure: stopFailed ? "timeout" : null
            ),
        };
        var errors = new GatedErrorDialogService();
        using var model = new SingleStimulusExperimentDialogViewModel(
            Route(),
            service,
            errors: errors
        );
        var everDelivered = false;
        model.PropertyChanged += (_, args) =>
        {
            if (
                args.PropertyName
                    == nameof(SingleStimulusExperimentDialogViewModel.IsDeliveringStimulation)
                && model.IsDeliveringStimulation
            )
                everDelivered = true;
        };

        var run = model.StartCommand.ExecuteAsync(null);
        await errors.Shown.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(model.IsRunning);
        Assert.Equal(
            stopFailed ? SingleStimulusRunState.StopUnconfirmed : SingleStimulusRunState.Failed,
            model.State
        );
        Assert.False(model.IsDeliveringStimulation);
        Assert.False(everDelivered);

        errors.Release.SetResult();
        await run.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(model.IsRunning);
        Assert.False(model.IsDeliveringStimulation);
        Assert.False(everDelivered);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeviceExperimentRunServiceConfirmsDeliveringOnlyAfterStartAck(
        bool acceptStart
    )
    {
        var device = new GatedStimulationDevice(acceptStart);
        await using var manager = new DeviceManager(connectedDevices: [device]);
        using var service = new DeviceExperimentRunService(manager, new NoopMappingService());
        var source = Route();
        var route = new ExperimentRunRouteData(
            source.ExperimentId,
            source.SubjectId,
            source.StimulusConfiguration with
            {
                RampSeconds = 0,
            },
            source.StimulusElectrodes,
            [],
            "",
            "",
            500,
            deviceId: device.Identity.DeviceId.Value,
            creationMode: ExperimentCreationMode.StimulusOnly
        );
        using var model = new SingleStimulusExperimentDialogViewModel(route, service);
        model.Duration.SelectedUnit = model.Duration.Units[1];
        model.Duration.DurationValue = 5;
        var deliveredHistory = new List<bool>();
        model.PropertyChanged += (_, args) =>
        {
            if (
                args.PropertyName
                == nameof(SingleStimulusExperimentDialogViewModel.IsDeliveringStimulation)
            )
                deliveredHistory.Add(model.IsDeliveringStimulation);
        };

        var run = model.StartCommand.ExecuteAsync(null);
        await device.ConfigureEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(model.IsDeliveringStimulation);
        Assert.Empty(deliveredHistory);

        device.ConfigureGate.SetResult();
        await device.StartEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(model.IsDeliveringStimulation);
        Assert.Empty(deliveredHistory);

        device.StartGate.SetResult();
        if (acceptStart)
        {
            await device.WaitUntilDeliveringAsync(model);
            Assert.True(model.IsDeliveringStimulation);
            Assert.Equal([true], deliveredHistory);

            device.Emit(new StimulationCompletedEvent());
            await run.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Equal(SingleStimulusRunState.Completed, model.State);
            Assert.False(model.IsDeliveringStimulation);
            Assert.Equal([true, false], deliveredHistory);
        }
        else
        {
            await run.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Equal(SingleStimulusRunState.Failed, model.State);
            Assert.False(model.IsDeliveringStimulation);
            Assert.Empty(deliveredHistory);
        }
    }

    internal static ExperimentRunRouteData Route(
        long databaseId = 0,
        HistoricalExperimentRunContext? history = null
    )
    {
        var source = ExperimentRunRouteDataDefaults.Create();
        return new ExperimentRunRouteData(
            source.ExperimentId,
            source.SubjectId,
            source.StimulusConfiguration,
            source.StimulusElectrodes,
            [],
            "",
            "",
            500,
            experimentDatabaseId: databaseId,
            historicalResult: history,
            creationMode: ExperimentCreationMode.StimulusOnly
        );
    }

    private static ExperimentConfigurationTemplate Template()
    {
        var route = Route();
        var s = route.StimulusConfiguration;
        var configuration = new StimulusConfigurationSnapshot(
            s.Kind,
            s.ArrayMode,
            s.Direction,
            s.ShamMode,
            s.RampSeconds,
            s.Frequency,
            s.DutyPercent,
            s.Targets.Select(t => new StimulusTargetSnapshot(
                    t.TargetId,
                    t.DisplayOrder,
                    t.PeakCurrent,
                    t.FixedActivePhysicalChannelId,
                    t.Channels.Select(c => new StimulationPhysicalChannelSnapshot(
                            c.PhysicalChannelId,
                            c.Role,
                            c.Current
                        ))
                        .ToArray()
                ))
                .ToArray()
        );
        return new ExperimentConfigurationTemplate(
            configuration,
            route.StimulusElectrodes,
            [],
            "",
            "",
            500,
            new ExperimentTimingTemplate(ExperimentRunMode.Manual, 0, 0, 600000, 0, 1),
            "test",
            CreationMode: ExperimentCreationMode.StimulusOnly
        );
    }

    private static ExperimentEntity CreateExperiment() =>
        new()
        {
            ExperimentCode = "EXP-20261012-001",
            ScheduledAt = DateTimeOffset.UtcNow,
            Remarks = "",
            Operator = new OperatorEntity
            {
                Username = Guid.NewGuid().ToString(),
                NormalizedUsername = Guid.NewGuid().ToString(),
                PasswordSalt = [1],
                PasswordHash = [1],
                PasswordIterations = 1,
            },
            Subject = new SubjectEntity
            {
                SubjectCode = Guid.NewGuid().ToString(),
                NormalizedSubjectCode = Guid.NewGuid().ToString(),
            },
        };

    private sealed class NoReveal : IFileRevealService
    {
        public void Reveal(string path) { }
    }

    private sealed class DatabaseFixture : IAsyncDisposable
    {
        public string Directory { get; } =
            Path.Combine(Path.GetTempPath(), "single-stimulus-tests", Guid.NewGuid().ToString("N"));
        public Factory Factory { get; }
        public EegPhysicalChannelMappingService Mapping { get; }
        public ApplicationSessionState Session { get; } = new() { Id = Guid.NewGuid() };

        public DatabaseFixture()
        {
            System.IO.Directory.CreateDirectory(Directory);
            Factory = new Factory(
                new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlite($"Data Source={Path.Combine(Directory, "test.db")};Pooling=False")
                    .Options
            );
            Mapping = new EegPhysicalChannelMappingService(Path.Combine(Directory, "mapping.json"));
        }

        public async Task<long> InitializeAsync()
        {
            await using var db = Factory.CreateDbContext();
            await db.Database.MigrateAsync();
            var experiment = CreateExperiment();
            db.Experiments.Add(experiment);
            db.ApplicationSessions.Add(
                new ApplicationSessionEntity
                {
                    Id = Session.Id,
                    StartedAtUtc = DateTimeOffset.UtcNow,
                    LastHeartbeatAtUtc = DateTimeOffset.UtcNow,
                }
            );
            await db.SaveChangesAsync();
            return experiment.Id;
        }

        public ValueTask DisposeAsync()
        {
            System.IO.Directory.Delete(Directory, true);
            return ValueTask.CompletedTask;
        }
    }

    private sealed class Factory(DbContextOptions<AppDbContext> options)
        : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }

    internal sealed class RunService : IExperimentRunService
    {
        private EventHandler<ExperimentRunTelemetryEventArgs>? _telemetry;
        public int Subscribers { get; private set; }
        public event EventHandler<ExperimentRunTelemetryEventArgs>? TelemetryReceived
        {
            add
            {
                _telemetry += value;
                Subscribers++;
            }
            remove
            {
                _telemetry -= value;
                Subscribers--;
            }
        }
        public List<StimulationRunRequest> Requests { get; } = [];

        public void Progress(double seconds) =>
            _telemetry?.Invoke(
                this,
                new ExperimentRunTelemetryEventArgs(
                    new ExperimentRunTelemetry(
                        ExperimentRunStage.Stimulation,
                        TimeSpan.FromSeconds(seconds),
                        TimeSpan.FromSeconds(seconds),
                        0,
                        1,
                        1,
                        2,
                        0,
                        true,
                        [],
                        []
                    )
                )
            );

        public int Acquisitions,
            Automatic,
            Recordings,
            Stops;
        public bool Block;
        public Exception? StartFailure,
            StopFailure;
        public TaskCompletionSource Started { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Confirmed { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource StopEntered { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource? ConfirmStartGate;
        public TaskCompletionSource? CompletionGate;
        public TaskCompletionSource? StopGate;

        public Task StartAcquisitionAsync(
            AcquisitionRunRequest request,
            CancellationToken cancellationToken = default
        )
        {
            Acquisitions++;
            return Task.CompletedTask;
        }

        public Task StartAutomaticExperimentAsync(
            AutomaticExperimentRunRequest request,
            CancellationToken cancellationToken = default
        )
        {
            Automatic++;
            return Task.CompletedTask;
        }

        public Task BeginRecordingAsync(
            EegRecordingMetadata metadata,
            CancellationToken cancellationToken = default
        )
        {
            Recordings++;
            return Task.CompletedTask;
        }

        public async Task StartStimulationAsync(
            StimulationRunRequest request,
            CancellationToken cancellationToken = default
        )
        {
            Requests.Add(request);
            if (StartFailure is not null)
                throw StartFailure;
            if (Block)
            {
                Started.TrySetResult();
                if (ConfirmStartGate is not null)
                    await ConfirmStartGate.Task.WaitAsync(cancellationToken);
                request.OnStimulationStarted?.Invoke();
                Confirmed.TrySetResult();
                if (CompletionGate is not null)
                    await CompletionGate.Task.WaitAsync(cancellationToken);
                else
                    await Task.Delay(Timeout.Infinite, cancellationToken);
            }
            else
            {
                request.OnStimulationStarted?.Invoke();
                Confirmed.TrySetResult();
            }
        }

        public Task StopCurrentOperationAsync(
            string deviceId,
            CancellationToken cancellationToken = default
        ) => Task.CompletedTask;

        public async Task EmergencyStopAsync(
            string deviceId,
            CancellationToken cancellationToken = default
        )
        {
            Stops++;
            StopEntered.TrySetResult();
            if (StopGate is not null)
                await StopGate.Task.WaitAsync(cancellationToken);
            if (StopFailure is not null)
                throw StopFailure;
        }
    }

    private sealed class GatedErrorDialogService : IExperimentRunErrorDialogService
    {
        public TaskCompletionSource Shown { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public async Task ShowAsync(string title, string message)
        {
            Shown.TrySetResult();
            await Release.Task;
        }
    }

    private sealed class GatedPersistenceCoordinator : IExperimentRunPersistenceCoordinator
    {
        public TaskCompletionSource PrepareEntered { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource PrepareGate { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource CompleteEntered { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource CompleteGate { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public bool IsActive { get; private set; }
        public Guid RunId { get; private set; }
        public string DeviceId { get; private set; } = string.Empty;
        public CancellationToken RunCancellationToken => CancellationToken.None;

        public void ReportProgress(Guid runId, ExperimentRunStage stage, int cycle, TimeSpan elapsed) { }

        public async Task<ExperimentConfigurationSaveResult> PrepareAsync(
            ExperimentRunPreparation preparation,
            string deviceId,
            CancellationToken cancellationToken = default
        )
        {
            RunId = preparation.RunId;
            DeviceId = deviceId;
            IsActive = true;
            PrepareEntered.TrySetResult();
            await PrepareGate.Task.WaitAsync(cancellationToken);
            return new(preparation.ExperimentId, "EXP-GATED", false);
        }

        public Task RequestStageAsync(
            ExperimentRunStage stage,
            int cycle,
            TimeSpan timelineStart,
            CancellationToken cancellationToken = default
        ) => Task.CompletedTask;

        public Task ObserveStageAsync(
            ExperimentRunStage stage,
            int cycle,
            TimeSpan timelineStart,
            TimeSpan elapsed,
            CancellationToken cancellationToken = default
        ) => Task.CompletedTask;

        public async Task CompleteCurrentStageAsync(
            TimeSpan timelineEnd,
            CancellationToken cancellationToken = default
        )
        {
            CompleteEntered.TrySetResult();
            await CompleteGate.Task.WaitAsync(cancellationToken);
        }

        public Task RequestInterruptionAsync(
            string source,
            CancellationToken cancellationToken = default
        ) => Task.CompletedTask;

        public Task FinishAsync(
            ExperimentRunStatus status,
            ExperimentIncidentKind? incidentKind = null,
            Exception? exception = null,
            string source = "experiment-run",
            bool? deviceStopSucceeded = null,
            string? deviceStopError = null,
            CancellationToken cancellationToken = default,
            EegPacketStatistics? packetStatistics = null,
            TimeSpan? timelineEnd = null,
            double? dataEndExclusiveSeconds = null
        )
        {
            IsActive = false;
            return Task.CompletedTask;
        }

        public Task RecordIncidentAsync(
            ExperimentIncidentKind kind,
            string source,
            string message,
            Exception? exception = null,
            CancellationToken cancellationToken = default
        ) => Task.CompletedTask;

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class NoopMappingService : IEegPhysicalChannelMappingService
    {
        public EegPhysicalChannelMappingSnapshot Load() => new(32, [], []);

        public void Save(int count, IReadOnlyList<EegPhysicalChannelMapping> mappings) { }

        public string StoragePath => "memory";
    }

    private sealed class GatedStimulationDevice(bool acceptStart)
        : IEggtCsDevice,
            IStimulationCapability
    {
        private readonly Channel<DeviceEventEnvelope> _events =
            Channel.CreateUnbounded<DeviceEventEnvelope>();

        public TaskCompletionSource ConfigureEntered { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource ConfigureGate { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource StartEntered { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource StartGate { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public DeviceIdentity Identity { get; } = new(new("gated-stim"), "gated-stim", null, null);
        public DeviceCapabilities Capabilities => DeviceCapabilities.Simulator;
        public DeviceStateSnapshot State =>
            new(
                DeviceConnectionState.Connected,
                DeviceOperationState.Ready,
                100,
                DateTimeOffset.UtcNow
            );
        public IEegAcquisitionCapability? EegAcquisition => null;
        public IStimulationCapability Stimulation => this;
        public IImpedanceCapability? Impedance => null;
        public IToleranceCapability? Tolerance => null;

        public Task<DeviceStatusResponse> ReadStatusAsync(
            CancellationToken cancellationToken = default
        ) =>
            Task.FromResult(
                new DeviceStatusResponse(
                    DeviceCommandStatus.Success,
                    DeviceOperationState.Ready,
                    100
                )
            );

        public IAsyncEnumerable<DeviceEventEnvelope> ReadEventsAsync(
            CancellationToken cancellationToken = default
        ) => _events.Reader.ReadAllAsync(cancellationToken);

        public void Emit(DeviceEvent item) =>
            _events.Writer.TryWrite(
                new(
                    Identity.DeviceId,
                    Guid.Empty,
                    DateTimeOffset.UtcNow,
                    item,
                    EventDeliveryClass.Control
                )
            );

        public ValueTask DisconnectAsync(CancellationToken cancellationToken = default) =>
            ValueTask.CompletedTask;

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;

        public async Task<DeviceCommandResult> ConfigureAsync(
            StimulationConfiguration configuration,
            CancellationToken cancellationToken = default
        )
        {
            ConfigureEntered.TrySetResult();
            await ConfigureGate.Task.WaitAsync(cancellationToken);
            return DeviceCommandResult.Success;
        }

        public async Task<DeviceCommandResult> StartAsync(
            TimeSpan duration,
            CancellationToken cancellationToken = default
        )
        {
            StartEntered.TrySetResult();
            await StartGate.Task.WaitAsync(cancellationToken);
            return acceptStart
                ? DeviceCommandResult.Success
                : new DeviceCommandResult(DeviceCommandStatus.DeviceBusy, "busy");
        }

        public Task<DeviceCommandResult> StopAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(DeviceCommandResult.Success);

        public async Task WaitUntilDeliveringAsync(SingleStimulusExperimentDialogViewModel model)
        {
            var deadline = DateTime.UtcNow.AddSeconds(5);
            while (!model.IsDeliveringStimulation && DateTime.UtcNow < deadline)
                await Task.Delay(5);
        }
    }
}

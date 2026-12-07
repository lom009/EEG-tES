# 4 个失败测试基线对照报告

## 1. 测试背景与日志取证

从 `/tmp/eeg-calendar-verify.MWDqsY/tests.log`（2026-11-30 10:59，全量运行 1,284 项：通过 1,280、失败 4、跳过 0、耗时 27 s）中提取出 4 个失败测试的完整名称与报错：

1. `EGGtCSPlatform.Tests.ConfigurationOptionsTests.StronglyTypedConfigurationBindsHeartbeatAndSerialLogValues`
   - 失败位置：`desktop/EGGtCSPlatform.Tests/ConfigurationOptionsTests.cs:266`
   - 错误信息：`Assert.Equal() Failure: Values differ` / `Expected: Simulated` / `Actual: Real`
2. `EGGtCSPlatform.Tests.DeviceManagerAndApplicationTests.PhysicalEegAcquisitionCompletesWithoutCompletionEventWhilePacketsKeepArriving`
   - 失败位置：`desktop/EGGtCSPlatform.Tests/DeviceManagerAndApplicationTests.cs:1830` -> `VerifyPhysicalConnectionAsync`（L2578）-> `DeviceSession.SendAttemptAsync`（L453）
   - 错误信息：`EGGtCSPlatform.Communication.Core.RequestTimeoutException : ReadDeviceStatusRequest did not receive a response within 00:00:01.`
3. `EGGtCSPlatform.Tests.RuntimeEnvelopeTrainingTests.ExitCleanupStopsSimulationAndAllowsAnotherSession(mixed: True)`
   - 失败位置：`desktop/EGGtCSPlatform.Tests/RuntimeEnvelopeTrainingTests.cs:109` -> `Host.Create`（L418/432）-> `DeviceRuntime.VerifyAsync`（L467）-> `DeviceSession.SendAttemptAsync`（L453）
   - 错误信息：`EGGtCSPlatform.Communication.Core.RequestTimeoutException : ReadDeviceStatusRequest did not receive a response within 00:00:01.`
4. `EGGtCSPlatform.Tests.ConfigurableDeviceBackendTests.LoopbackHybridUsesRealSocketForEegAcquisitionAndImpedanceDetection`
   - 失败位置：`desktop/EGGtCSPlatform.Tests/ConfigurableDeviceBackendTests.cs:192`（异步外层行 462）
   - 错误信息：`Assert.Equal() Failure: Values differ` / `Expected: Simulated` / `Actual: Real`

> 注：同目录的 `/tmp/eeg-calendar-verify.MWDqsY/calendar-tests.log` 显示日历定向测试 27/27 全部通过。

---

## 2. 干净 HEAD 导出与执行环境记录

1. **基线导出**：
   - 开始前发现 `/private/tmp/eeg-baseline` 存在上一轮中断任务残留的 `EGGtCSPlatform.Tests/{bin,obj}`，已清空后重新执行：
     `git archive HEAD desktop AGENTS.md | tar -x -C /private/tmp/eeg-baseline`（`HEAD = 8f2c253`）。
2. **缺失项与处理**：
   - 干净导出不含被 `.gitignore` 忽略的 `obj/project.assets.json`，直接运行 `--no-restore` 报错：
     `error NETSDK1004: 找不到资产文件“/private/tmp/eeg-baseline/desktop/EGGtCSPlatform.Tests/obj/project.assets.json”。运行 NuGet 包还原以生成此文件。`
   - 处理方式：在 `/private/tmp/eeg-baseline/desktop` 下执行离线还原，仅使用 `acceptance/dotnet-local` 指向的本地缓存目录，未触碰仓库工作区、未联网、未从工作区复制任何文件：
     `"/Volumes/Mac 1/EEG-tES/acceptance/dotnet-local" restore EGGtCSPlatform.Tests/EGGtCSPlatform.Tests.csproj --source "/Volumes/Mac 1/Codex/Projects/EEG-tES/.tools/nuget-packages" -m:1`（用时 186 ms，全部 11 个工程还原成功）。
3. **测试执行命令**：
   - 包装脚本：`/Volumes/Mac 1/EEG-tES/acceptance/dotnet-local`
   - 公共参数：`--no-restore -m:1 -p:UsedAvaloniaProducts= -p:UseSharedCompilation=false`
   - 筛选条件：
     `FullyQualifiedName=EGGtCSPlatform.Tests.ConfigurationOptionsTests.StronglyTypedConfigurationBindsHeartbeatAndSerialLogValues|FullyQualifiedName=EGGtCSPlatform.Tests.DeviceManagerAndApplicationTests.PhysicalEegAcquisitionCompletesWithoutCompletionEventWhilePacketsKeepArriving|FullyQualifiedName~EGGtCSPlatform.Tests.RuntimeEnvelopeTrainingTests.ExitCleanupStopsSimulationAndAllowsAnotherSession|FullyQualifiedName=EGGtCSPlatform.Tests.ConfigurableDeviceBackendTests.LoopbackHybridUsesRealSocketForEegAcquisitionAndImpedanceDetection`
     （共匹配 5 个用例，含 `[Theory]` 的 `mixed: True` 与 `mixed: False`）
   - **HEAD 干净导出**（`/private/tmp/eeg-baseline/desktop`）：
     - 第 1 次：构建并运行，日志 `/private/tmp/eeg-changes/baseline-run1.log`，结果目录 `/private/tmp/eeg-changes/baseline-run1`
     - 第 2 次：追加 `--no-build` 复用同构建再跑，日志 `/private/tmp/eeg-changes/baseline-run2.log`，结果目录 `/private/tmp/eeg-changes/baseline-run2`
   - **当前工作区**（`/Volumes/Mac 1/EEG-tES/desktop`）：
     - 核实现有编译产物 `desktop/EGGtCSPlatform.Tests/bin/Debug/net10.0/EGGtCSPlatform.Tests.dll` 时间戳为 `2026-11-30 10:58`（晚于工作区最新一次文件修改 `10:57:42`），为避免向工作区写入任何文件或与并行任务产生构建冲突，两次对照均使用 `--no-build --no-restore` 并将 `--results-directory` 指向 `/private/tmp/eeg-changes/workspace-run1` 与 `/private/tmp/eeg-changes/workspace-run2`（日志分别保存在 `/private/tmp/eeg-changes/workspace-run1.log`、`/private/tmp/eeg-changes/workspace-run2.log`）。

---

## 3. 对照结果表

| 测试全名 | HEAD 干净导出（第1次/第2次） | 当前工作区（第1次/第2次） | 失败信息摘要 | 结论 |
| --- | --- | --- | --- | --- |
| `EGGtCSPlatform.Tests.ConfigurationOptionsTests.StronglyTypedConfigurationBindsHeartbeatAndSerialLogValues` | 失败 (56 ms) / 失败 (42 ms) | 失败 (54 ms) / 失败 (42 ms) | `Assert.Equal() Failure: Values differ` — `Expected: Simulated`, `Actual: Real`（`ConfigurationOptionsTests.cs:266`，断言 `backend.Capabilities.Tolerance`） | **改动前就失败** |
| `EGGtCSPlatform.Tests.ConfigurableDeviceBackendTests.LoopbackHybridUsesRealSocketForEegAcquisitionAndImpedanceDetection` | 失败 (297 ms) / 失败 (284 ms) | 失败 (287 ms) / 失败 (283 ms) | `Assert.Equal() Failure: Values differ` — `Expected: Simulated`, `Actual: Real`（`ConfigurableDeviceBackendTests.cs:192`，断言 `device.CapabilitySource(DeviceCapabilityKind.Tolerance)`） | **改动前就失败** |
| `EGGtCSPlatform.Tests.DeviceManagerAndApplicationTests.PhysicalEegAcquisitionCompletesWithoutCompletionEventWhilePacketsKeepArriving` | 通过 (1 s) / 通过 (1 s) | 通过 (1 s) / 通过 (1 s)（全量 `tests.log` 失败） | `tests.log`: `RequestTimeoutException: ReadDeviceStatusRequest did not receive a response within 00:00:01.`（`DeviceManagerAndApplicationTests.cs:1830`） | **不稳定** |
| `EGGtCSPlatform.Tests.RuntimeEnvelopeTrainingTests.ExitCleanupStopsSimulationAndAllowsAnotherSession(mixed: True)` | 通过 (168 ms) / 通过 (131 ms) | 通过 (147 ms) / 通过 (130 ms)（全量 `tests.log` 失败） | `tests.log`: `RequestTimeoutException: ReadDeviceStatusRequest did not receive a response within 00:00:01.`（`RuntimeEnvelopeTrainingTests.cs:109`） | **不稳定** |

> 附注：`ExitCleanupStopsSimulationAndAllowsAnotherSession(mixed: False)` 在 HEAD 干净导出（34 ms / 33 ms）与当前工作区（33 ms / 33 ms）亦均 2/2 通过。

---

## 4. 原因证据与结论说明

1. **前 2 项（设备模式断言不符）—— 确认为「改动前就失败」**：
   - 在干净的 `HEAD`（`8f2c253`）与当前工作区均 100% 稳定复现相同报错（各 2/2 失败）。
   - 直接源码证据：`HEAD:desktop/EGGtCSPlatform/Services/DeviceBackendOptions.cs:54` 已定义为：
     `public DeviceCapabilitySource Tolerance { get; set; } = DeviceCapabilitySource.Real;`
     而两个测试均构造默认 `DeviceBackendOptions` 并断言 `Tolerance` 为 `DeviceCapabilitySource.Simulated`。工作区未修改 `DeviceBackendOptions.cs` 或这两个测试文件。
2. **后 2 项（`ReadDeviceStatusRequest` 1 秒超时）—— 确认为「不稳定」（非本次改动引入）**：
   - 单独筛选运行时，HEAD 干净导出与当前工作区均 2/2 通过；但二者的报错均出现在全量 1,284 项测试并发执行（`/tmp/eeg-calendar-verify.MWDqsY/tests.log`）期间，超时阈值均为硬编码 1 秒（`00:00:01`）。
   - 工作区所有未提交改动均集中在 UI `.axaml`、日历控件、`FontScaleService`、电极坐标布局及 `AxamlDesignResourceTests.cs`，**未改动** `Communication.Core`、`DeviceSdk`、`DeviceRuntime` 或相关测试代码，可排除改动引入。
   - 备注：本次未在 HEAD 干净导出中跑全量 1,284 项压力复现偶发超时（按任务要求仅定向筛选 4 个测试各跑 2 次）。

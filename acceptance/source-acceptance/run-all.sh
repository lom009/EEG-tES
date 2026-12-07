#!/bin/bash
cd '/Volumes/Mac 1/EEG-tES'
D=acceptance/source-acceptance
F=(--no-restore -m:1 -p:UsedAvaloniaProducts= -p:UseSharedCompilation=false)
echo "start $(date)"
acceptance/dotnet-local build desktop/EGGtCSPlatform.sln "${F[@]}" > $D/01-build.log 2>&1
echo "build exit=$?"
for p in EGGtCSPlatform.Tests EGGtCSPlatform.SpeechTraining.Tests EGGtCSPlatform.Audio.Core.Tests EGGtCSPlatform.Audio.Dsp.Tests EGGtCSPlatform.Communication.Tests EGGtCSPlatform.DeviceRuntime.Tests; do
  acceptance/dotnet-local test desktop/$p/$p.csproj --no-build "${F[@]}" > $D/02-test-$p.log 2>&1
  echo "$p exit=$?"
done
echo "end $(date)"

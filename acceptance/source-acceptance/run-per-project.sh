#!/bin/bash
cd '/Volumes/Mac 1/EEG-tES'
D=acceptance/source-acceptance
F=(--no-restore -m:1 -p:UsedAvaloniaProducts= -p:UseSharedCompilation=false)
echo "start $(date)"
for p in EGGtCSPlatform.Tests EGGtCSPlatform.SpeechTraining.Tests EGGtCSPlatform.VisualTests; do
  acceptance/dotnet-local build desktop/$p/$p.csproj "${F[@]}" > $D/11-build-$p.log 2>&1
  echo "build $p exit=$?"
done
for p in EGGtCSPlatform.Tests EGGtCSPlatform.SpeechTraining.Tests; do
  acceptance/dotnet-local test desktop/$p/$p.csproj --no-build "${F[@]}" > $D/12-test-$p.log 2>&1
  echo "test $p exit=$?"
done
echo "end $(date)"

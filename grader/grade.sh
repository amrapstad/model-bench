#!/bin/sh
# Grades C# code in the model-bench .NET container.
#   /work/core/**.cs   the code under test  -> Game.Core
#   /work/tests/**.cs  the tests to run     -> Game.Tests
# Writes /work/out/build.log, /work/out/results.trx and /work/out/status (build-failed|tested|timeout).
set -u
LIMIT="${GRADE_TIMEOUT:-90}"
mkdir -p /work/out
G=/opt/template   # graded in place: each container starts from a fresh copy, restore paths stay valid
rm -f $G/Game.Tests/Warmup.cs
[ -d /work/core ] && cp -r /work/core/. $G/Game.Core/
[ -d /work/tests ] && cp -r /work/tests/. $G/Game.Tests/
cd "$G"
if ! dotnet build Game.Tests/Game.Tests.csproj --no-restore -nologo -clp:NoSummary -v:q > /work/out/build.log 2>&1; then
  echo build-failed > /work/out/status
  exit 0
fi
timeout "$LIMIT" dotnet test Game.Tests/Game.Tests.csproj --no-build --nologo \
  --logger "trx;LogFileName=results.trx" --results-directory /work/out > /work/out/test.log 2>&1
code=$?
if [ "$code" = 124 ]; then echo timeout > /work/out/status; else echo tested > /work/out/status; fi
exit 0

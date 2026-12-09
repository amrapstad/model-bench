# The C# grader: compiles code and runs NUnit tests with no network access.
# Pinned SDK and packages, restored at build time, so every machine grades the same way.
FROM mcr.microsoft.com/dotnet/sdk:8.0.404

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1 \
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 \
    NUGET_PACKAGES=/opt/nuget \
    HOME=/tmp \
    DOTNET_CLI_HOME=/tmp

COPY template /opt/template
RUN cd /opt/template && dotnet restore Game.Tests/Game.Tests.csproj \
 && dotnet build Game.Tests/Game.Tests.csproj --no-restore -v:q \
 && dotnet test Game.Tests/Game.Tests.csproj --no-build -v:q \
 && rm -rf Game.Tests/bin Game.Tests/obj/Debug Game.Core/bin Game.Core/obj/Debug /tmp/* \
 && chmod -R a+rwX /opt/nuget /opt/template

COPY grade.sh /usr/local/bin/grade
ENTRYPOINT ["grade"]

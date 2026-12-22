FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY worker/PracticeLab.Worker.csproj worker/
RUN dotnet restore worker/PracticeLab.Worker.csproj

COPY worker/ worker/
RUN dotnet publish worker/PracticeLab.Worker.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "PracticeLab.Worker.dll"]
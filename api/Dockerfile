FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY api/PracticeLab.Api.csproj api/
RUN dotnet restore api/PracticeLab.Api.csproj

COPY api/ api/
RUN dotnet publish api/PracticeLab.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# libkrb5: Npgsql probes for GSSAPI and logs an error without it; drop the apt
# index in the same layer so it never reaches the final image.
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT [ "dotnet", "PracticeLab.Api.dll" ]
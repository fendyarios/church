#syntax=docker/dockerfile:1.7-labs

# For lower image size, use a chiseled image, but has no shell access
# FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy-chiseled-extra AS base
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

RUN apt-get update && apt-get install -y \
    fontconfig \
    fonts-dejavu-core \
    fonts-liberation

WORKDIR /app
ARG environment=Production
ENV ASPNETCORE_ENVIRONMENT=$environment
ENV DOTNET_GCHighMemPercent="0x50"


FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS prepare

# Required for Time Zone database lookups
RUN apk add --no-cache tzdata

WORKDIR /backend
COPY --parents src/**/*.csproj .
WORKDIR /backend/src
COPY nuget.config .
RUN dotnet restore Dms.Api/Dms.Api.csproj
COPY /src/. .

# Copy OCR resources into the container
COPY /src/Dms.Service/FileProcessing/OCR/Resources /app/FileProcessing/OCR/Resources

FROM prepare AS build
RUN dotnet build Dms.Api/Dms.Api.csproj -c release -o /app --no-restore /warnaserror

FROM build AS test-base
WORKDIR /backend
COPY --parents test/**/*.csproj .
COPY dms-backend.sln .
RUN dotnet restore dms-backend.sln

FROM test-base AS license-checker
WORKDIR /backend
RUN dotnet new tool-manifest
RUN dotnet tool install --local nuget-license --version 3.0.1
WORKDIR /backend/license-checker
COPY /license-checker/* .
RUN dotnet nuget-license \
    --input ../dms-backend.sln \
    --ignored-packages ignored-packages.json \
    --allowed-license-types allowed-backend-licenses.json \
    --licenseurl-to-license-mappings license-mapping.json \
    --override-package-information override-packages.json \
    --output jsonPretty \
    --include-transitive \
    --error-only

FROM test-base AS testrunner
WORKDIR /backend
COPY test/. test/.
ENTRYPOINT ["dotnet", "test", "--logger:trx", "--collect:\"XPlat code coverage\"", "--no-restore", "--results-directory:/TestResults"]

FROM build AS published-worker
WORKDIR /backend/src
# COPY from license-checker ensures the license check passes before publish
COPY --from=license-checker /backend/license-checker /backend/license-checker
RUN dotnet publish Dms.Worker/Dms.Worker.csproj -c Release -o /app

FROM build AS published-api
WORKDIR /backend/src
# COPY from license-checker ensures the license check passes before publish
COPY --from=license-checker /backend/license-checker /backend/license-checker
RUN dotnet publish Dms.Api/Dms.Api.csproj -c Release -o /app

FROM base as worker
WORKDIR /app
COPY --from=published-worker /app .
ENTRYPOINT ["dotnet", "Dms.Worker.dll"]

FROM base AS api
WORKDIR /app
COPY --from=published-api /app .
ENTRYPOINT ["dotnet", "Dms.Api.dll"]
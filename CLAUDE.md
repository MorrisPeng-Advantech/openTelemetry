# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

ABP Framework application (AbpOtelDemo) demonstrating OpenTelemetry integration with .NET 10.0. Uses Domain-Driven Design (DDD) layered architecture with OpenIddict authentication.

## Build & Run Commands

```bash
# Build solution
dotnet build AbpOtelDemo/AbpOtelDemo/aspnet-core/AbpOtelDemo.slnx

# Run API Host (main application)
dotnet run --project AbpOtelDemo/AbpOtelDemo/aspnet-core/src/AbpOtelDemo.HttpApi.Host

# Run database migrations and seed data
dotnet run --project AbpOtelDemo/AbpOtelDemo/aspnet-core/src/AbpOtelDemo.DbMigrator

# Install client-side libraries (if needed)
abp install-libs
```

## Test Commands

```bash
# Run all tests
dotnet test AbpOtelDemo/AbpOtelDemo/aspnet-core/AbpOtelDemo.slnx

# Run specific test project
dotnet test AbpOtelDemo/AbpOtelDemo/aspnet-core/test/AbpOtelDemo.Application.Tests
dotnet test AbpOtelDemo/AbpOtelDemo/aspnet-core/test/AbpOtelDemo.Domain.Tests
```

## OpenTelemetry Infrastructure

```bash
# Start Jaeger + OTLP Collector
cd otel-lab && docker compose up -d

# Verify containers
docker compose ps

# View Jaeger UI: http://localhost:16686
# Service name: abp-otel-demo
```

## Architecture

**Layered Structure** (`AbpOtelDemo/AbpOtelDemo/aspnet-core/src/`):
- `Domain.Shared` → Constants, enums, localization resources
- `Domain` → Entities, aggregates, domain services
- `Application.Contracts` → DTOs, application service interfaces
- `Application` → Application service implementations
- `EntityFrameworkCore` → EF Core DbContext, migrations
- `HttpApi` → API controllers
- `HttpApi.Host` → Main runnable API host with OpenTelemetry configured

**Key Module**: `AbpOtelDemoHttpApiHostModule.cs` contains OpenTelemetry setup with:
- ASP.NET Core instrumentation
- HTTP client instrumentation
- OTLP exporter to `localhost:4317`

## Configuration

- **Database**: SQLite (default path in `appsettings.json`)
- **Auth Server**: `https://localhost:44368`
- **OTLP Endpoint**: `http://localhost:4317`

## Prerequisites

- .NET 10.0+ SDK
- Node.js v20.11+ (for client-side libraries)
- Docker (for OpenTelemetry infrastructure)
- ABP CLI (optional): `dotnet tool install -g Volo.Abp.Cli`

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy shared build configuration
COPY ["Directory.Packages.props", "."]
COPY ["Directory.Build.props", "."]

# Copy project files
COPY ["src/PayHub.Reconciler.Api/PayHub.Reconciler.Api.csproj", "src/PayHub.Reconciler.Api/"]
COPY ["src/PayHub.Reconciler.Application/PayHub.Reconciler.Application.csproj", "src/PayHub.Reconciler.Application/"]
COPY ["src/PayHub.Reconciler.Domain/PayHub.Reconciler.Domain.csproj", "src/PayHub.Reconciler.Domain/"]
COPY ["src/PayHub.Reconciler.Infrastructure/PayHub.Reconciler.Infrastructure.csproj", "src/PayHub.Reconciler.Infrastructure/"]
COPY ["src/PayHub.Reconciler.Common/PayHub.Reconciler.Common.csproj", "src/PayHub.Reconciler.Common/"]

# Restore dependencies
RUN dotnet restore "src/PayHub.Reconciler.Api/PayHub.Reconciler.Api.csproj"

# Copy everything else
COPY . .

# Build
WORKDIR "/src/src/PayHub.Reconciler.Api"
RUN dotnet build "PayHub.Reconciler.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PayHub.Reconciler.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create non-root user
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

ENTRYPOINT ["dotnet", "PayHub.Reconciler.Api.dll"]

# Multi-stage production Dockerfile for Focus Quest (ASP.NET Core 9.0 + SQLite + SignalR + Swagger)
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Restore dependencies first for optimal layer caching
COPY FocusQuest.sln ./
COPY FocusQuest/FocusQuest.csproj FocusQuest/
RUN dotnet restore FocusQuest/FocusQuest.csproj

# Copy source and publish self-contained runtime output
COPY FocusQuest/ FocusQuest/
WORKDIR /src/FocusQuest
RUN dotnet publish FocusQuest.csproj -c Release -o /app/publish /p:UseAppHost=false

# Lean ASP.NET Core 9.0 runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Create writable directory for SQLite persistence
RUN mkdir -p /app/data

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/focusquest.db"

COPY --from=build /app/publish ./

EXPOSE 8080

ENTRYPOINT ["dotnet", "FocusQuest.dll"]

# syntax=docker/dockerfile:1

# Build stage: restore and publish with the full SDK.
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Copy the project file first so `docker build` can cache the NuGet restore
# while only the source changes.
COPY Warsha-MVC/Warsha-MVC.csproj Warsha-MVC/
RUN dotnet restore Warsha-MVC/Warsha-MVC.csproj

COPY . .
RUN dotnet publish Warsha-MVC/Warsha-MVC.csproj -c Release -o /app --no-restore

# Runtime stage: the ASP.NET Core runtime image already defines the non-root
# `app` user (uid 1654), so the site does not run as root.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app

COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "Warsha-MVC.dll"]

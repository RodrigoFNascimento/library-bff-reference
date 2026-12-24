FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copies the projects first to reuse the restore layer while they do not change.
COPY ["Directory.Build.props", "global.json", "./"]
COPY ["src/Domain/Domain.csproj", "src/Domain/"]
COPY ["src/Application/Application.csproj", "src/Application/"]
COPY ["src/Infrastructure/Infrastructure.csproj", "src/Infrastructure/"]
COPY ["src/WebApi/WebApi.csproj", "src/WebApi/"]
RUN dotnet restore "src/WebApi/WebApi.csproj"

COPY ["src/", "src/"]
RUN dotnet publish "src/WebApi/WebApi.csproj" -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV OTEL_SERVICE_NAME=library-bff
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "WebApi.dll"]

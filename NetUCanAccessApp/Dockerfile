FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["NetUCanAccessApp/NetUCanAccessApp.csproj", "NetUCanAccessApp/"]
RUN dotnet restore "NetUCanAccessApp/NetUCanAccessApp.csproj"
COPY . .
WORKDIR "/src/NetUCanAccessApp"
RUN dotnet build "./NetUCanAccessApp.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./NetUCanAccessApp.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NetUCanAccessApp.dll"]

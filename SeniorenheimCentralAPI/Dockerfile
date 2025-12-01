FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["SeniorenheimCentralAPI/SeniorenheimCentralAPI.csproj", "SeniorenheimCentralAPI/"]
RUN dotnet restore "SeniorenheimCentralAPI/SeniorenheimCentralAPI.csproj"
COPY . .
WORKDIR "/src/SeniorenheimCentralAPI"
RUN dotnet build "SeniorenheimCentralAPI.csproj" -c Release  -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "SeniorenheimCentralAPI.csproj" -c Release  -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SeniorenheimCentralAPI.dll"]

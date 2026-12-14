FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/ManufacturingDemo.Shared/ManufacturingDemo.Shared.csproj src/ManufacturingDemo.Shared/
COPY src/ManufacturingDemo.Simulator/ManufacturingDemo.Simulator.csproj src/ManufacturingDemo.Simulator/
RUN dotnet restore src/ManufacturingDemo.Simulator/ManufacturingDemo.Simulator.csproj

COPY src/ src/
RUN dotnet publish src/ManufacturingDemo.Simulator/ManufacturingDemo.Simulator.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "ManufacturingDemo.Simulator.dll"]
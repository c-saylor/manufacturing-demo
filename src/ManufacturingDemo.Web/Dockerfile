# ---- Build stage: has the full SDK ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only project files first, then restore (cached unless dependencies change)
COPY src/ManufacturingDemo.Shared/ManufacturingDemo.Shared.csproj src/ManufacturingDemo.Shared/
COPY src/ManufacturingDemo.Web/ManufacturingDemo.Web.csproj src/ManufacturingDemo.Web/
RUN dotnet restore src/ManufacturingDemo.Web/ManufacturingDemo.Web.csproj

# Now copy the source and publish
COPY src/ src/
RUN dotnet publish src/ManufacturingDemo.Web/ManufacturingDemo.Web.csproj -c Release -o /app --no-restore

# ---- Runtime stage: small image, no SDK ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ManufacturingDemo.Web.dll"]
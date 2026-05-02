FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY WarehouseCrm.csproj ./
RUN dotnet restore WarehouseCrm.csproj

COPY . ./
RUN dotnet publish WarehouseCrm.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

ENV WAREHOUSE_CRM_PORT=8080
ENV WAREHOUSE_CRM_NO_BROWSER=1

COPY --from=build /app/publish ./

EXPOSE 8080

ENTRYPOINT ["dotnet", "warehouse_crm.dll"]

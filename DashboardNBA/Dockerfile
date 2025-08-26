# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY DashboardNBA.csproj ./
RUN dotnet restore DashboardNBA.csproj

COPY . ./
RUN dotnet build DashboardNBA.csproj -c Release -o /app/build
RUN dotnet publish DashboardNBA.csproj -c Release -o /app/publish

# Etapa runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5110
ENTRYPOINT ["dotnet", "DashboardNBA.dll"]

# Etapa 1: Compilação
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Backend/ ./
RUN dotnet restore SistemaControleLeitura.Api/SistemaControleLeitura.Api.csproj
RUN dotnet publish SistemaControleLeitura.Api/SistemaControleLeitura.Api.csproj -c Release -o /app/publish

# Etapa 2: Execução
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SistemaControleLeitura.Api.dll"]
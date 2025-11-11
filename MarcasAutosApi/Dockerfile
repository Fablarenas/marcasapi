# Dockerfile para API de Marcas de Autos
# Construye y ejecuta la aplicación ASP.NET Core con .NET 8

# Etapa 1: Base runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Etapa 2: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias
COPY ["MarcasAutosApi/MarcasAutosApi.csproj", "MarcasAutosApi/"]
RUN dotnet restore "MarcasAutosApi/MarcasAutosApi.csproj"

# Copiar el resto del código y compilar
COPY . .
WORKDIR "/src/MarcasAutosApi"
RUN dotnet build "MarcasAutosApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Etapa 3: Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "MarcasAutosApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Etapa 4: Final
FROM base AS final
WORKDIR /app

# Instalar postgresql-client para pg_isready
RUN apt-get update && \
    apt-get install -y postgresql-client && \
    rm -rf /var/lib/apt/lists/*

# Copiar archivos publicados
COPY --from=publish /app/publish .

# Copiar script de inicio
COPY ["MarcasAutosApi/docker-entrypoint.sh", "/app/"]
RUN chmod +x /app/docker-entrypoint.sh

# Variables de entorno por defecto
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["/app/docker-entrypoint.sh"]
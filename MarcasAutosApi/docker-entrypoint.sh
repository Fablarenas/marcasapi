#!/bin/bash
set -e

echo "=========================================="
echo "API de Marcas de Autos - Iniciando..."
echo "=========================================="

# Esperar a que PostgreSQL esté listo
echo "Esperando a que PostgreSQL esté disponible..."
until pg_isready -h postgres -p 5432 -U postgres 2>&1; do
  echo "PostgreSQL no está listo - esperando..."
  sleep 2
done

echo "PostgreSQL está listo!"

# Iniciar la aplicación (las migraciones se aplican desde el código)
echo "Iniciando la API..."
echo "Las migraciones se aplicarán automáticamente..."
echo "=========================================="
exec dotnet MarcasAutosApi.dll





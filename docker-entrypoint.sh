#!/bin/bash
set -e

echo "Aguardando SQL Server estar pronto..."

# Aguarda o SQL Server aceitar conexões
until /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P SqlServer2024! -Q "SELECT 1" > /dev/null 2>&1; do
    echo "SQL Server não está pronto ainda - aguardando..."
    sleep 3
done

echo "SQL Server está pronto!"
echo "Aplicando migrations..."

# Navega para o diretório da aplicação e aplica migrations
cd /app
dotnet ef database update --no-build --project /app/StudentManagement.API.dll || {
    echo "Aviso: Não foi possível aplicar migrations via dll. Tentando método alternativo..."
}

echo "Iniciando aplicação..."
exec dotnet StudentManagement.API.dll

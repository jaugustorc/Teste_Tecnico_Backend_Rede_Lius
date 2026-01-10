#!/bin/bash
set -e

echo "Aguardando SQL Server estar pronto..."

# Tenta conectar até conseguir
max_attempts=30
attempt=0

while [ $attempt -lt $max_attempts ]; do
    attempt=$((attempt + 1))
    echo "Tentativa $attempt de $max_attempts..."
    
    # Tenta fazer uma query simples usando a connection string da aplicação
    if timeout 5 bash -c "</dev/tcp/sqlserver/1433" 2>/dev/null; then
        echo "SQL Server está aceitando conexões!"
        sleep 5  # Aguarda mais um pouco para garantir que está totalmente pronto
        break
    fi
    
    if [ $attempt -eq $max_attempts ]; then
        echo "ERRO: SQL Server não ficou pronto após $max_attempts tentativas"
        exit 1
    fi
    
    echo "SQL Server ainda não está pronto. Aguardando 2 segundos..."
    sleep 2
done

echo "Iniciando aplicação..."
exec dotnet StudentManagement.API.dll

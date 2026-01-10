# Docker Setup - Student Management API

## 📋 Pré-requisitos

- Docker Engine 20.10+
- Docker Compose 1.29+

## 🚀 Quick Start

### 1. Configurar variáveis de ambiente

Copie o arquivo de exemplo e configure as variáveis:

```bash
cp .env.example .env
```

**IMPORTANTE**: Altere as senhas e chaves secretas no arquivo `.env` para valores seguros em produção.

### 2. Iniciar os serviços

```bash
docker-compose up -d
```

### 3. Verificar status dos containers

```bash
docker-compose ps
```

### 4. Aplicar migrations (primeira execução)

```bash
docker-compose exec api dotnet ef database update
```

### 5. Acessar a aplicação

- **API**: http://localhost:5000
- **Swagger**: http://localhost:5000/swagger
- **Health Check**: http://localhost:5000/health
- **SQL Server**: localhost:1433

## 🔧 Comandos Úteis

### Ver logs

```bash
# Todos os serviços
docker-compose logs -f

# Apenas API
docker-compose logs -f api

# Apenas SQL Server
docker-compose logs -f sqlserver
```

### Parar serviços

```bash
docker-compose stop
```

### Parar e remover containers

```bash
docker-compose down
```

### Parar e remover containers + volumes (⚠️ APAGA DADOS)

```bash
docker-compose down -v
```

### Reconstruir imagens

```bash
docker-compose build --no-cache
docker-compose up -d
```

### Executar comandos dentro do container

```bash
# Shell da API
docker-compose exec api /bin/bash

# Executar migrations
docker-compose exec api dotnet ef migrations add MigrationName
docker-compose exec api dotnet ef database update
```

### Acessar SQL Server

```bash
docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'SqlServer2024!'
```

## 🏗️ Arquitetura Docker

### Multi-Stage Build

O Dockerfile utiliza multi-stage build para:
- ✅ Reduzir tamanho final da imagem
- ✅ Separar ambiente de build do runtime
- ✅ Melhorar cache de layers
- ✅ Aumentar segurança

### Boas Práticas Implementadas

#### Dockerfile
- ✅ Multi-stage build (build, publish, final)
- ✅ Otimização de cache de layers
- ✅ Non-root user (appuser)
- ✅ Health check configurado
- ✅ .dockerignore para excluir arquivos desnecessários
- ✅ Imagens oficiais da Microsoft

#### Docker Compose
- ✅ Health checks em ambos serviços
- ✅ Restart policy (unless-stopped)
- ✅ Depends on com condition (aguarda health check)
- ✅ Networks isoladas
- ✅ Volumes nomeados
- ✅ Variáveis de ambiente estruturadas
- ✅ Driver de volume explícito

## 🔒 Segurança

### Produção

Para ambiente de produção, certifique-se de:

1. **Alterar credenciais padrão**:
   - SQL Server SA password
   - JWT Secret Key
   - Todas as senhas no `.env`

2. **Usar secrets do Docker** (Docker Swarm/Kubernetes):
   ```yaml
   secrets:
     db_password:
       external: true
   ```

3. **Limitar portas expostas**:
   - Não exponha SQL Server (porta 1433) publicamente
   - Use reverse proxy (Nginx/Traefik) na frente da API

4. **Habilitar HTTPS**:
   - Configure certificados SSL
   - Remova porta HTTP em produção

5. **Scan de vulnerabilidades**:
   ```bash
   docker scan studentmanagement_api
   ```

## 📊 Monitoramento

### Health Checks

A aplicação possui endpoints de health check:

- **API**: `GET http://localhost:5000/health`
- **SQL Server**: Verificação via sqlcmd

Status dos health checks:
```bash
docker-compose ps
```

### Recursos

Monitorar uso de recursos:
```bash
docker stats
```

## 🐛 Troubleshooting

### API não inicia

1. Verificar logs:
   ```bash
   docker-compose logs api
   ```

2. Verificar se SQL Server está healthy:
   ```bash
   docker-compose ps sqlserver
   ```

3. Verificar variáveis de ambiente:
   ```bash
   docker-compose config
   ```

### SQL Server não conecta

1. Aguardar health check (pode levar ~30s):
   ```bash
   docker-compose ps
   ```

2. Testar conexão manualmente:
   ```bash
   docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'SqlServer2024!'
   ```

### Porta já em uso

Altere as portas no `docker-compose.yml`:
```yaml
ports:
  - "5050:80"  # Mudou de 5000 para 5050
```

### Limpar tudo e recomeçar

```bash
docker-compose down -v
docker system prune -a
docker-compose up -d --build
```

## 📚 Referências

- [Docker Best Practices](https://docs.docker.com/develop/dev-best-practices/)
- [.NET Docker Images](https://hub.docker.com/_/microsoft-dotnet)
- [Docker Compose Documentation](https://docs.docker.com/compose/)
- [Health Check Reference](https://docs.docker.com/engine/reference/builder/#healthcheck)

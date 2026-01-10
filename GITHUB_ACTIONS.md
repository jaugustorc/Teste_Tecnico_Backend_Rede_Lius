# GitHub Actions CI/CD

Documentação das pipelines de CI/CD configuradas para o projeto Student Management API.

## 📋 Workflows Configurados

### 1. CI Pipeline (`ci.yml`)

Pipeline de Integração Contínua que executa em todos os pushes e pull requests.

#### Triggers
- Push para branches: `main`, `develop`
- Pull requests para: `main`, `develop`
- Execução manual via `workflow_dispatch`

#### Jobs

##### **build-and-test**
Compila e testa a aplicação.

**Etapas:**
1. ✅ Checkout do código
2. ✅ Setup do .NET 6.0
3. ✅ Cache de pacotes NuGet
4. ✅ Restore de dependências
5. ✅ Build da solução (Release)
6. ✅ Execução dos testes unitários
7. ✅ Publicação dos resultados dos testes

**Tempo estimado:** ~3-5 minutos

##### **code-quality**
Análise de qualidade de código (executado após testes passarem).

**Etapas:**
1. ✅ Checkout do código
2. ✅ Setup do .NET
3. ✅ Build para análise

**Tempo estimado:** ~2-3 minutos

##### **docker-build**
Build e push da imagem Docker (apenas para `main` e `develop`).

**Etapas:**
1. ✅ Checkout do código
2. ✅ Setup do Docker Buildx
3. ✅ Login no Docker Hub (apenas main)
4. ✅ Extração de metadados
5. ✅ Build da imagem Docker
6. ✅ Push para Docker Hub (apenas main)

**Tempo estimado:** ~5-8 minutos

##### **security-scan**
Scan de segurança com Trivy.

**Etapas:**
1. ✅ Checkout do código
2. ✅ Scan de vulnerabilidades
3. ✅ Upload dos resultados para GitHub Security

**Tempo estimado:** ~2-3 minutos

### 2. CD Pipeline (`cd.yml`)

Pipeline de Entrega Contínua para deploys.

#### Triggers
- Release publicada
- Execução manual com seleção de ambiente

#### Environments
- **Staging**: Deploy automático
- **Production**: Deploy manual com aprovação

## 🔧 Configuração Inicial

### 1. Secrets Necessários

Configure os seguintes secrets no GitHub (`Settings` → `Secrets and variables` → `Actions`):

```
DOCKER_USERNAME=seu-usuario-dockerhub
DOCKER_PASSWORD=seu-token-dockerhub
```

#### Como criar token do Docker Hub:
1. Acesse https://hub.docker.com/settings/security
2. Clique em "New Access Token"
3. Dê um nome (ex: "github-actions")
4. Copie o token e adicione como secret no GitHub

### 2. Configurar Environments (Opcional)

Para usar proteção de branch e aprovações:

1. Vá em `Settings` → `Environments`
2. Crie dois environments:
   - `staging`
   - `production`
3. Configure proteção para `production`:
   - ✅ Required reviewers (1-2 pessoas)
   - ✅ Wait timer (opcional, ex: 5 minutos)

### 3. Configurar Dependabot

O arquivo `dependabot.yml` já está configurado para:
- ✅ Atualizar pacotes NuGet semanalmente
- ✅ Atualizar imagens Docker semanalmente
- ✅ Atualizar GitHub Actions semanalmente

## 🚀 Como Usar

### Executar CI automaticamente

Simplesmente faça push ou crie um PR:

```bash
git add .
git commit -m "feat: nova funcionalidade"
git push origin develop
```

A pipeline será executada automaticamente.

### Executar CI manualmente

1. Vá em `Actions` no GitHub
2. Selecione `CI/CD Pipeline`
3. Clique em `Run workflow`
4. Selecione a branch
5. Clique em `Run workflow`

### Deploy para Staging

```bash
# Via workflow manual
1. Actions → CD - Deploy → Run workflow
2. Selecione "staging"
3. Run workflow
```

### Deploy para Production

```bash
# Via Release
1. Crie uma nova release no GitHub
2. O deploy para production será executado automaticamente
3. Aguarde aprovação (se configurado)

# Ou via workflow manual
1. Actions → CD - Deploy → Run workflow
2. Selecione "production"
3. Run workflow
4. Aguarde aprovação (se configurado)
```

## 📊 Visualizar Resultados

### Testes

Os resultados dos testes aparecem diretamente na aba `Actions`:
- ✅ Testes passados: checkmark verde
- ❌ Testes falhos: X vermelho
- Clique no job para ver detalhes

### Security Scan

Resultados do Trivy aparecem em:
- `Security` tab → `Code scanning alerts`
- Vulnerabilidades são listadas por severidade

### Docker Images

Imagens publicadas ficam disponíveis em:
```
docker pull seu-usuario/studentmanagement-api:main
docker pull seu-usuario/studentmanagement-api:develop
docker pull seu-usuario/studentmanagement-api:sha-abc123
```

## 🔍 Monitoramento

### Status Badges

Adicione ao README.md:

```markdown
![CI/CD](https://github.com/seu-usuario/seu-repo/actions/workflows/ci.yml/badge.svg)
![Security](https://github.com/seu-usuario/seu-repo/actions/workflows/security.yml/badge.svg)
```

### Notificações

Configure notificações em:
1. GitHub → `Settings` → `Notifications`
2. Selecione preferências para Actions

## 🐛 Troubleshooting

### Build falha

1. Verifique os logs no Actions
2. Execute localmente:
   ```bash
   dotnet restore
   dotnet build --configuration Release
   dotnet test --configuration Release
   ```

### Testes falham

1. Verifique os logs detalhados no Actions
2. Execute localmente:
   ```bash
   dotnet test --verbosity detailed
   ```

### Docker build falha

1. Verifique se Dockerfile está correto
2. Teste localmente:
   ```bash
   docker build -t test .
   ```

### Secrets não funcionam

1. Verifique se secrets foram criados corretamente
2. Nomes devem ser EXATAMENTE iguais ao workflow
3. Secrets não aparecem nos logs (são mascarados)

## 📈 Otimizações

### Cache de NuGet

O workflow usa cache para acelerar builds:
- Primeira execução: ~5 min
- Execuções subsequentes: ~2-3 min

### Build Matrix (Opcional)

Para testar múltiplas versões do .NET:

```yaml
strategy:
  matrix:
    dotnet-version: ['6.0.x', '7.0.x', '8.0.x']
```

### Executar jobs em paralelo

Jobs independentes executam em paralelo:
- `build-and-test` + `security-scan` (paralelo)
- `code-quality` (após build-and-test)
- `docker-build` (após build-and-test)

## 🔒 Segurança

### Boas Práticas Implementadas

✅ **Não commitar secrets** - Usar GitHub Secrets
✅ **Pin de actions** - Usar versões específicas (@v4)
✅ **Scan de segurança** - Trivy para vulnerabilidades
✅ **Least privilege** - Permissions mínimas necessárias
✅ **Code scanning** - Upload SARIF para GitHub Security
✅ **Dependabot** - Atualizações automáticas de dependências

### Melhorias Futuras

- [ ] Code coverage reports
- [ ] SonarQube/SonarCloud integration
- [ ] Deploy automático para Kubernetes/Azure/AWS
- [ ] Slack/Discord notifications
- [ ] Performance testing
- [ ] E2E testing
- [ ] Semantic versioning automático

## 📚 Recursos

- [GitHub Actions Documentation](https://docs.github.com/actions)
- [.NET GitHub Actions](https://github.com/actions/setup-dotnet)
- [Docker Build Action](https://github.com/docker/build-push-action)
- [Trivy Security Scanner](https://github.com/aquasecurity/trivy-action)
- [Dependabot Configuration](https://docs.github.com/code-security/dependabot)

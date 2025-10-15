# Prova de Conceito - Azure Durable Functions Retry

## Objetivo
Testar o comportamento de retry do Azure Durable Functions quando ocorre uma falha durante o processamento de um array de produtos.

## Cenário de Teste
- Array fixo de 10 produtos
- Simulação de erro no 5º produto
- Verificar se o retry continua do ponto onde parou ou reprocessa todos os produtos

## Como Testar

### Opção 1: Script Automatizado (Recomendado)
```bash
# Na raiz do projeto, execute o script:
test-durable-functions.bat
```

### Opção 2: Manual

#### 1. Executar os Serviços Necessários
```bash
# Na raiz do projeto
docker-compose up -d
```

#### 2. Executar a Aplicação
```bash
cd CrudFunction
dotnet ef database update  # Executar migrações
dotnet run
```

#### 3. Iniciar a Orquestração
Faça uma requisição POST para:
```
POST http://localhost:7071/api/start-products-processing
```

#### 4. Consultar o Status
Use o `instanceId` retornado para consultar o status:
```
GET http://localhost:7071/api/orchestration-status/{instanceId}
```

## Comportamento Esperado

### Primeira Execução
1. Processa produtos 1, 2, 3, 4 com sucesso
2. Falha no produto 5 (erro simulado)
3. Orquestração entra em estado de falha

### Após o Retry
1. **O Azure Durable Functions deve continuar do produto 5**
2. **NÃO deve reprocessar os produtos 1, 2, 3, 4**
3. Deve processar produtos 5, 6, 7, 8, 9, 10

## Arquivos Criados

### Functions
- `ProcessProductsOrchestrator.cs` - Orquestrador principal
- `ProcessProductActivity.cs` - Activity que persiste os produtos
- `StartProductsProcessing.cs` - HTTP trigger para iniciar
- `GetOrchestrationStatus.cs` - HTTP trigger para consultar status

### Configurações
- `host.json` - Configuração do Durable Functions
- `Program.cs` - Registro dos serviços

## Logs Importantes
- Verifique os logs para confirmar que os produtos 1-4 não são reprocessados no retry
- Confirme que o produto 5 é processado novamente após o erro
- Observe o comportamento de checkpoint do Durable Functions

## Simulação de Erro
O erro é simulado no `ProcessProductActivity.cs` quando `produto.Indice == 5`:
```csharp
if (produto.Indice == 5)
{
    throw new InvalidOperationException($"Erro simulado no produto {produto.Indice} - Banco de dados indisponível!");
}
```

## Configurações de Retry
O Durable Functions usa configurações padrão de retry. Para customizar, você pode modificar o `host.json` ou implementar políticas de retry customizadas.

# Exception Handling Middleware - Fila Poison

Este documento explica como funciona o middleware de tratamento de exceções que envia mensagens para a fila "teste-poison".

## Funcionalidade

Quando uma exceção é gerada em qualquer Azure Function, o middleware automaticamente:

1. **Captura informações da exceção:**
   - Nome da função que gerou o erro (ex: "ProcessProductActivity")
   - Nome do método (ex: "Run")
   - Mensagem de erro
   - Tipo da exceção
   - **Input completo recebido pela função** (ex: objeto ProdutoInfo serializado)
   - Timestamp do erro
   - ID de correlação único

2. **Envia para a fila "teste-poison":**
   - Cria a fila automaticamente se não existir
   - Serializa as informações em JSON
   - Envia a mensagem para processamento posterior

3. **Captura de Input para ActivityTrigger:**
   - Utiliza o `ErrorContextService` para capturar o input antes do processamento
   - Armazena o input usando o `InvocationId` como chave
   - Limpa automaticamente o contexto após capturar a exceção

## Arquivos Modificados

### 1. `Models/ErrorMessage.cs`
Modelo que define a estrutura da mensagem de erro enviada para a fila.

### 2. `Services/ErrorContextService.cs` (Novo)
Serviço singleton que armazena temporariamente o input das funções para captura pelo middleware.

### 3. `Middlewares/ExceptionHandlingMiddleware.cs`
- Modificado para capturar exceções
- Extrai informações do contexto da função
- Utiliza o `ErrorContextService` para obter o input completo
- Envia mensagem para a fila "teste-poison"
- Limpa automaticamente o contexto após capturar exceções

### 4. `Functions/ProcessProductActivity.cs`
- Modificado para armazenar o input no `ErrorContextService` no início do processamento
- Re-lança exceções para que o middleware possa capturá-las
- Limpa o contexto após processamento bem-sucedido

### 5. `Extensions/BuilderExtensions.cs`
- Registra o `ErrorContextService` como dependência

### 6. `Program.cs`
- Registra o `QueueServiceClient` como dependência
- Configura a injeção de dependência para o middleware

### 7. `Functions/ProcessTestePoisonQueue.cs` (Novo)
Função que processa as mensagens da fila "teste-poison" e registra os erros.

## Estrutura da Mensagem de Erro

```json
{
  "functionName": "ProcessProductActivity",
  "methodName": "Run",
  "errorMessage": "Erro simulado no produto 5 - Banco de dados indisponível!",
  "errorType": "InvalidOperationException",
  "input": {
    "nome": "Produto 5",
    "valor": 50.00,
    "indice": 5
  },
  "timestamp": "2024-01-15T10:30:00.000Z",
  "correlationId": "12345678-1234-1234-1234-123456789012"
}
```

## Como Testar

1. Execute a aplicação com `docker-compose up`
2. Chame a função que simula erro (ex: `StartProductsProcessing`)
3. Verifique os logs da função `ProcessTestePoisonQueue`
4. A fila "teste-poison" será criada automaticamente no Azurite

## Configuração

O middleware usa a connection string `StorageConnection` configurada em:
- `local.settings.json` para desenvolvimento local
- `docker-compose.yml` para ambiente Docker

## Benefícios

- **Monitoramento centralizado:** Todos os erros são capturados em um local
- **Informações detalhadas:** Input e contexto completo do erro
- **Processamento assíncrono:** Não impacta a performance da função original
- **Rastreabilidade:** ID de correlação para debugging
- **Extensibilidade:** Fácil adicionar novas funcionalidades de notificação

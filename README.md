# DeveloperStore Sales API

API de vendas criada para o exercício **Developer Evaluation Project**.

O projeto implementa um CRUD completo de vendas usando uma organização inspirada em **DDD/Clean Architecture**. Para referências externas de outros domínios, como cliente, filial e produto, foi usado o padrão de **External Identities** com denormalização de descrições: a venda armazena `CustomerId + CustomerName`, `BranchId + BranchName` e cada item armazena `ProductId + ProductName`.

## Stack

- .NET 8
- ASP.NET Core Web API
- C#
- xUnit para testes unitários
- Repositório em memória para simplificar a execução local

## Estrutura

```txt
src/
  DeveloperStore.Api/             # Controllers e configuração da API
  DeveloperStore.Application/     # DTOs e serviços de aplicação
  DeveloperStore.Domain/          # Entidades, regras de negócio e interfaces
  DeveloperStore.Infrastructure/  # Implementação de repositórios

tests/
  DeveloperStore.UnitTests/       # Testes das regras de domínio
```

## Regras de negócio implementadas

- Quantidade menor que 4 itens: sem desconto.
- Quantidade de 4 a 9 itens iguais: 10% de desconto.
- Quantidade de 10 a 20 itens iguais: 20% de desconto.
- Quantidade acima de 20 itens iguais: venda inválida.
- Venda pode ser cancelada.
- Item da venda pode ser cancelado.
- Ao cancelar um item, o total da venda é recalculado.

## Eventos de domínio

Os eventos abaixo são registrados no log da aplicação:

- `SaleCreated`
- `SaleModified`
- `SaleCancelled`
- `ItemCancelled`

Não há publicação real em message broker, conforme permitido pelo enunciado.

## Como executar

Requisitos:

- .NET SDK 8 instalado

Na raiz do projeto:

```bash
dotnet restore
dotnet build
dotnet run --project src/DeveloperStore.Api
```

A API ficará disponível por padrão em uma porta informada pelo ASP.NET Core no terminal, por exemplo:

```txt
http://localhost:5000
https://localhost:5001
```

## Como executar com Docker

```bash
docker build -t developer-store-sales-api .
docker run -p 8080:8080 developer-store-sales-api
```

Depois acesse:

```txt
http://localhost:8080/api/sales
```

## Como rodar os testes

```bash
dotnet test
```

## Endpoints

### Criar venda

```http
POST /api/sales
```

Exemplo de request:

```json
{
  "saleNumber": "SALE-001",
  "saleDate": "2026-06-18T21:00:00Z",
  "customerId": "e9a9051a-61cf-4e34-98e3-f9a61f9c7b01",
  "customerName": "Rodrigo Customer",
  "branchId": "7c97edb0-2651-4f81-9985-96bb72211111",
  "branchName": "Main Branch",
  "items": [
    {
      "productId": "5c2f7452-8fa1-4780-8a69-9f996d4a1111",
      "productName": "Product A",
      "quantity": 4,
      "unitPrice": 100
    },
    {
      "productId": "4815de67-9e2e-4ff4-8ac8-e36fdde22222",
      "productName": "Product B",
      "quantity": 10,
      "unitPrice": 50
    }
  ]
}
```

### Listar vendas

```http
GET /api/sales
```

### Buscar venda por ID

```http
GET /api/sales/{id}
```

### Atualizar venda

```http
PUT /api/sales/{id}
```

O corpo é igual ao request de criação.

### Deletar venda

```http
DELETE /api/sales/{id}
```

### Cancelar venda

```http
PATCH /api/sales/{id}/cancel
```

### Cancelar item da venda

```http
PATCH /api/sales/{saleId}/items/{itemId}/cancel
```

## Observações de design

- `Sale` é a aggregate root.
- `SaleItem` concentra as regras de desconto por quantidade.
- O total da venda é calculado a partir dos itens não cancelados.
- A API não depende de cadastro real de clientes, produtos ou filiais. Ela salva o ID externo e a descrição denormalizada, conforme o enunciado.
- O repositório em memória foi escolhido para deixar o projeto simples de rodar, testar e estudar. Em um cenário real, a interface `ISaleRepository` poderia ser implementada com EF Core, SQL Server, PostgreSQL ou MongoDB.

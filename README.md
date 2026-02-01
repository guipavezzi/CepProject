# CepProject

Projeto simples em ASP.NET Core MVC para busca e listagem de CEPs cadastrados.

## Tecnologias Utilizadas

- ASP.NET Core MVC (.NET 9)
- Docker (para banco SQL Server)
- Entity Framework Core
- Bootstrap 5

## Estrutura do Banco de Dados

A tabela principal do projeto é `CEP`. Comando SQL utilizado:

```sql
CREATE TABLE [dbo].[CEP] (
    [Id] INT IDENTITY (1,1) NOT NULL,
    [cep] CHAR(9),
    [logradouro] NVARCHAR(500),
    [complemento] NVARCHAR(500),
    [bairro] NVARCHAR(500),
    [localidade] NVARCHAR(500),
    [uf] CHAR(2),
    [unidade] BIGINT,
    [ibge] INT,
    [gia] NVARCHAR(500)
);
```

## Como Rodar

1. Subir o banco de dados via Docker ou qualquer forma que preferir:

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=SuaSenha123!" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

2. Rodar o projeto:

```bash
dotnet run
```

## Funcionalidades

- Buscar CEP específico e exibir detalhes em modal.
- Buscar todos os CEPs de uma determinada UF em modal.
- Listar todos os CEPs cadastrados no banco em uma tabela.


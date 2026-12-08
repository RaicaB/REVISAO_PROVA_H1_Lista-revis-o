
# API de Catálogo de Jogos

Projeto desenvolvido para a disciplina de Construção de APIs utilizando .NET 8, SQLite, Dapper e Swagger.

## Como Executar

1. Abra a solução `Uniaraxa.sln` no Visual Studio.

2. No terminal da raiz do projeto execute:

```bash
dotnet restore --source https://api.nuget.org/v3/index.json
```

3. Compile a solução:

```bash
dotnet build --no-restore
```

4. Execute a aplicação:

```bash
dotnet run --project Uniaraxa.API --no-restore
```

5. Acesse a documentação da API pelo Swagger.

## Funcionalidades Implementadas

- Cadastro de jogos
- Consulta de todos os jogos
- Consulta de jogo por ID
- Atualização de jogos
- Exclusão de jogos
- Consulta por gênero
- Consulta de jogos ativos

## Regra de Negócio

RN

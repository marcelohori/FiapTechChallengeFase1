# FIAP Cloud Games (FCG)

## Estrutura do Projeto

FiapCloudGames/
- src/
  - FCG.Domain/           (Entidades, Value Objects, Interfaces)
  - FCG.Application/      (DTOs, Services, Validators)
  - FCG.Infrastructure/   (EF Core, Repositories, JWT)
  - FCG.API/              (Controllers, Middleware)
- tests/
  - FCG.Tests.Unit/       (Testes unitarios)
  - FCG.Tests.Integration/(Testes de integracao)
- docs/                   (Documentacao)

## Como Executar

1. Configure o banco de dados em src/FCG.API/appsettings.json
2. Execute as migrations: dotnet ef database update
3. Execute o projeto: dotnet run --project src/FCG.API
4. Acesse: https://localhost:5001

## Proximos Passos

Adicione os arquivos .cs nas pastas correspondentes seguindo a arquitetura DDD.

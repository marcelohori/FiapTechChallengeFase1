Fiap Cloud Games (FCG) API

Esta é a API backend para o Fiap Cloud Games (FCG), uma plataforma para gerenciamento de usuários, jogos, bibliotecas de jogos pessoais e promoções.

O projeto é construído em .NET 8 e segue princípios de Arquitetura Limpa (Clean Architecture) para separar as preocupações (Domínio, Aplicação, Infraestrutura e API).

🚀 Funcionalidades Principais

Autenticação de Usuários: Registro de novas contas e login com JWT (JSON Web Tokens).

Gerenciamento de Usuários: Perfis de usuário (usuário comum e Admin) com endpoints protegidos por role.

Catálogo de Jogos: Gerenciamento completo de jogos (CRUD), incluindo busca.

Biblioteca Pessoal: Cada usuário pode adicionar ou remover jogos da sua biblioteca pessoal.

Sistema de Promoções: Administradores podem criar promoções com descontos percentuais para jogos específicos.

~~Consulta Avançada com GraphQL: Um endpoint /graphql que permite filtragem dinâmica, ordenação e paginação no catálogo de jogos.~~

🛠️ Pilha Tecnológica (Tech Stack)

.NET 8: A mais recente plataforma de desenvolvimento da Microsoft.

ASP.NET Core: Para a construção da Web API.

Entity Framework Core: ORM para interação com o banco de dados (SQL Server).

~~HotChocolate: Para implementação do servidor GraphQL.~~

JWT Bearer Tokens: Para autenticação e autorização.

Arquitetura Limpa (Clean Architecture): Separação clara de responsabilidades.

Domain-Driven Design (DDD): Conceitos como Entidades, Agregados e Value Objects (ex: Email, Price).

Serilog: Para logging estruturado.

FluentValidation: Para validação de DTOs (Data Transfer Objects).

xUnit & FluentAssertions: Para testes de unidade e integração.

🏁 Como Executar

Clone o repositório:

git clone [https://github.com/marcelohori/FiapTechChallengeFase1
.git](https://github.com/marcelohori/FiapTechChallengeFase1
.git)
cd FiapCloudGames


Configure o appsettings.json:
No projeto FCG.API, configure seu appsettings.Development.json com a string de conexão para seu banco SQL Server e defina um segredo JWT seguro.

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FiapCloudGames_Dev;Trusted_Connection=true;"
  },
  "Jwt": {
    "Secret": "SUA_CHAVE_SECRETA_MUITO_LONGA_E_SEGURA_AQUI",
    "Issuer": "FiapCloudGames",
    "Audience": "FiapCloudGamesUsers"
  }
}


Aplique as Migrações do EF Core:
Execute o comando a partir do diretório do projeto FCG.Infrastructure:

dotnet ef database update --startup-project ../FCG.API/FCG.API.csproj


Execute a API:
Navegue até o diretório FCG.API e execute:

dotnet run


A API estará disponível em https://localhost:7250 (ou outra porta definida no seu launchSettings.json).
O Swagger UI estará disponível na raiz (/).
O Banana Cake Pop (cliente GraphQL) estará disponível em /graphql.

REST API Endpoints

A API está dividida pelos seguintes controladores:

1. Auth API (/api/auth)

Gerencia o registro e login de usuários.

POST /api/auth/register

Descrição: Registra um novo usuário.

Body: RegisterUserDto

POST /api/auth/login

Descrição: Autentica um usuário e retorna um JWT.

Body: LoginDto

2. Users API (/api/users)

Gerencia os perfis de usuário.

GET /api/users/me

Autorização: Usuário Autenticado

Descrição: Retorna o perfil do usuário atualmente logado.

PUT /api/users/me

Autorização: Usuário Autenticado

Descrição: Atualiza o perfil (ex: nome) do usuário atualmente logado.

Body: UpdateUserDto

GET /api/users

Autorização: Admin

Descrição: Retorna uma lista de todos os usuários.

GET /api/users/{id}

Autorização: Admin

Descrição: Retorna um usuário específico pelo ID.

DELETE /api/users/{id}

Autorização: Admin

Descrição: Desativa uma conta de usuário.

3. Games API (/api/games)

Gerencia o catálogo de jogos.

GET /api/games

Descrição: Retorna todos os jogos ativos (com preços promocionais aplicados, se houver).

GET /api/games/{id}

Descrição: Retorna um jogo específico pelo ID (com preço promocional, se houver).

POST /api/games

Autorização: Admin

Descrição: Cria um novo jogo no catálogo.

Body: CreateGameDto

GET /api/games/search

Descrição: Procura jogos por título ou descrição.

Query Param: ?query=...

4. Library API (/api/library)

Gerencia a biblioteca de jogos pessoal de um usuário.

GET /api/library

Autorização: Usuário Autenticado

Descrição: Retorna a lista de jogos na biblioteca do usuário logado.

POST /api/library/{gameId}

Autorização: Usuário Autenticado

Descrição: Adiciona um jogo à biblioteca do usuário (simula uma "compra").

DELETE /api/library/{gameId}

Autorização: Usuário Autenticado

Descrição: Remove um jogo da biblioteca do usuário.

5. Promotions API (/api/promotions)

Gerencia as promoções dos jogos.

POST /api/promotions

Autorização: Admin

Descrição: Cria uma nova promoção (desconto) para um jogo.

Body: CreatePromotionDto

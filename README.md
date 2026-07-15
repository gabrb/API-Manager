# Manager API

API RESTful para gerenciamento de usuários (CRUD), desenvolvida em **C# / .NET (ASP.NET Core)**, seguindo os princípios de **Clean Architecture** e **Domain-Driven Design (DDD)**. O projeto conta com autenticação via **JWT**, persistência em **MySQL** através do **Entity Framework Core**, validações de domínio com **FluentValidation**, mapeamento de objetos com **AutoMapper** e criptografia de senhas.

## Sobre o projeto

A aplicação expõe endpoints para autenticação e para operações de CRUD de usuários (criar, atualizar, remover, buscar por id, buscar por email, buscar por nome, listar todos). Todas as rotas de usuário são protegidas por autenticação JWT, exceto a rota de login, que gera o token de acesso.

## Arquitetura

O projeto é dividido em múltiplos projetos (assemblies), cada um representando uma camada da arquitetura em camadas / Clean Architecture:

```
Manager.API        -> Camada de apresentação (Controllers, ViewModels, autenticação JWT, Swagger)
Manager.Services    -> Camada de aplicação (Services, DTOs, Interfaces de serviço)
Manager.Domain      -> Camada de domínio (Entities, Validators, regras de negócio)
Manager.Infra       -> Camada de infraestrutura (DbContext, Mappings, Repositories)
Manager.Core        -> Elementos compartilhados (Exceptions de domínio)
```

### Fluxo de uma requisição

```
Controller (API) -> ViewModel -> DTO -> Service -> Entity (Domain) -> Repository (Infra) -> Banco de Dados
```

- O **Controller** recebe a requisição HTTP e a converte em uma `ViewModel`.
- A `ViewModel` é mapeada (via AutoMapper) para um `DTO`.
- O `Service` aplica as regras de negócio, converte o `DTO` em uma `Entity` e delega a persistência ao `Repository`.
- A `Entity` se autovalida usando o `FluentValidation` (`UserValidator`), lançando `DomainException` em caso de dados inválidos.
- O `Repository` executa as operações no banco de dados via `Entity Framework Core`.
- O resultado percorre o caminho inverso até o `Controller`, que devolve uma resposta padronizada (`ResultViewModel`).

## Tecnologias utilizadas

| Categoria | Tecnologia | Versão |
|---|---|---|
| Linguagem / SDK | C# / .NET | **net9.0** |
| Mapeamento de objetos | AutoMapper | **16.2.0** |
| Criptografia | EscNet | **9.0.0** |
| Autenticação | Microsoft.AspNetCore.Authentication.JwtBearer | **9.0.9** |
| Documentação de API | Swashbuckle.AspNetCore (Swagger/OpenAPI) | **10.2.3** |
| ORM | Microsoft.EntityFrameworkCore | **9.0.0** |
| ORM (design-time) | Microsoft.EntityFrameworkCore.Design | **9.0.0** |
| ORM (tooling/migrations) | Microsoft.EntityFrameworkCore.Tools | **9.0.0** |
| Provider de banco | Pomelo.EntityFrameworkCore.MySql | **9.0.0** |
| Validação de domínio | FluentValidation | **12.1.1** |
| Validação de entrada (API) | Data Annotations | nativo do .NET 9 |
| Banco de dados | MySQL | **(depende da instância utilizada, mas eu usei o 9.7.1)** |


## Estrutura de pastas (por projeto)

**Manager.API**
```
Controllers/     -> AuthController, UserController
Token/           -> ITokenGenerator, TokenGenerator (geração de JWT)
Utillities/      -> Responses (respostas padronizadas de erro)
ViewModels/      -> CreateUserViewModel, UpdateUserViewModel, LoginViewModel, ResultViewModel
Program.cs       -> Configuração de DI, JWT, AutoMapper, Swagger e pipeline HTTP
```

**Manager.Services**
```
DTO/             -> UserDTO
Interfaces/      -> IUserService
Services/        -> UserService
```

**Manager.Domain**
```
Entities/        -> Base, User
Validators/       -> UserValidator
```

**Manager.Infra**
```
Context/         -> ManagerContext (DbContext)
Mappings/        -> UserMap (Fluent API do EF Core)
Interfaces/      -> IBaseRepository, IUserRepository
Repositories/    -> BaseRepository, UserRepository
```

**Manager.Core**
```
Exceptions/      -> DomainException
```

## Autenticação

A autenticação é feita via **JWT**. O endpoint de login valida as credenciais configuradas em `appsettings` (`Jwt:Login` e `Jwt:Password`) e, em caso de sucesso, retorna um token assinado com `HmacSha256`, válido por um período configurável (`Jwt:HoursToExpire`).

Todas as demais rotas de usuário exigem o header:
```
Authorization: Bearer <token>
```

## Endpoints

### Auth
| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/v1/auth/login` | Autentica e retorna um token JWT |

### Usuários (requer autenticação)
| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/v1/users/create` | Cria um novo usuário |
| PUT | `/api/v1/users/update` | Atualiza um usuário existente |
| DELETE | `/api/v1/users/remove/{id}` | Remove um usuário pelo id |
| GET | `/api/v1/users/{id}` | Busca um usuário pelo id |
| GET | `/api/v1/users/get-all` | Lista todos os usuários |
| GET | `/api/v1/users/get-by-email?email=` | Busca um usuário pelo email exato |
| GET | `/api/v1/users/search-by-name?name=` | Busca usuários cujo nome contenha o termo informado |
| GET | `/api/v1/users/search-by-email?email=` | Busca usuários cujo email contenha o termo informado |

## Padrão de resposta

Todas as respostas da API seguem o formato:

```json
{
  "message": "Usuário criado com sucesso!",
  "success": true,
  "data": { }
}
```

Em caso de erro de validação de domínio, `data` contém a lista de erros encontrados.

## Validações

- **ViewModels** (camada API): validadas via Data Annotations (`Required`, `MinLength`, `MaxLength`, `RegularExpression`, `Range`).
- **Entities** (camada Domain): auto-validação via **FluentValidation** (`UserValidator`), disparada em toda alteração de estado da entidade (criação, `ChangeName`, `ChangeEmail`, `ChangePassword`). Falhas geram `DomainException`.

## Segurança de dados

As senhas dos usuários são criptografadas antes de serem persistidas, utilizando o algoritmo **Rijndael** (biblioteca `EscNet.Cryptography`). O campo `Password` do `UserDTO` é marcado com `[JsonIgnore]` para nunca ser exposto nas respostas da API.

## Pacotes por projeto (`.csproj`)

**Manager.API** — `net9.0`
- AutoMapper `16.2.0`
- EscNet `9.0.0`
- Microsoft.AspNetCore.Authentication.JwtBearer `9.0.9`
- Swashbuckle.AspNetCore `10.2.3`

**Manager.Services** — `net9.0`
- AutoMapper `16.2.0`
- EscNet `9.0.0`

**Manager.Infra** — `net9.0`
- Microsoft.EntityFrameworkCore `9.0.0`
- Microsoft.EntityFrameworkCore.Design `9.0.0`
- Microsoft.EntityFrameworkCore.Tools `9.0.0`
- Pomelo.EntityFrameworkCore.MySql `9.0.0`

**Manager.Core** — `net9.0`
- Sem pacotes NuGet (apenas classes compartilhadas, como `DomainException`)

**Manager.Domain** — `FluentValidation`

## Banco de dados

- **SGBD:** MySQL
- **Banco:** `UserManagerAPI`
- **Mapeamento:** Fluent API do EF Core (`UserMap`), com colunas customizadas (`name`, `email`, `password`) e chave primária auto incremento (`UseMySqlIdentityColumn`)
- **Padrão de repositório:** Repository genérico (`IBaseRepository<T>` / `BaseRepository<T>`) com CRUD reutilizável, especializado por `IUserRepository` / `UserRepository` para consultas específicas (por email, por nome)

## Como executar o projeto

### Pré-requisitos
- .NET SDK instalado
- MySQL em execução localmente (ou acessível via connection string)

### Passos

1. Clone o repositório.
2. Passos 3, 4 e 5 são feitos com user-secrets, te vira pra fazer issae
3. Configure a connection string do MySQL em `appsettings.json` (chave `ConnectionStrings:USER_MANAGER`).
4. Configure as chaves de JWT em `appsettings.json`:
   ```json
   "Jwt": {
     "Key": "sua-chave-secreta",
     "Login": "usuario-de-teste",
     "Password": "senha-de-teste",
     "HoursToExpire": "bota algum número aqui né fi"
   }
   ```
5. Configure a chave de criptografia em `appsettings.json` (`Cryptography`).
6. Execute as migrations do Entity Framework Core (se aplicável) para criar o banco de dados.
7. Rode a aplicação:
   ```bash
   cd .\Manager.API (no driver que tu tiver colocado essa desgraça)
   dotnet clean
   dotnet build
   dotnet run --project Manager.API
   ```

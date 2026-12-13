# RegistryLab-EF

API REST acadêmica para cadastro de usuários. O projeto demonstra **Entity Framework Core (EF Core)**, um ORM para mapear classes C# para tabelas relacionais, usando SQLite e migrations.

## O que este projeto demonstra

- operações CRUD com ASP.NET Core;
- persistência relacional local em SQLite;
- migrations do EF Core para versionar o esquema;
- validação de entrada e índices únicos para e-mail e código de pessoa;
- hash de senha com `PasswordHasher` do ASP.NET Core;
- DTOs de resposta que não expõem a senha nem o hash;
- Swagger disponível no ambiente de desenvolvimento.

É uma amostra acadêmica local. **Não implementa login, autenticação, autorização ou proteção contra abuso e não está pronta para produção.** Use somente dados fictícios.

## Requisitos

- Git;
- .NET 10 SDK.

O .NET 10 é a linha LTS escolhida para manter o projeto em uma versão com suporte vigente. Consulte a [política de suporte do .NET](https://learn.microsoft.com/dotnet/core/releases-and-support).

## Executar

Na raiz do repositório:

```powershell
dotnet restore RegistryLab.EF.sln
dotnet run --project src/RegistryLab.EF.Api/RegistryLab.EF.Api.csproj
```

Na primeira execução, a aplicação aplica as migrations e cria `registrylab-ef.db` ao lado do projeto. Não há seed automático. O arquivo SQLite é local e está no `.gitignore`.

Swagger: <http://localhost:5154/swagger>

O arquivo [`RegistryLab.EF.Api.http`](src/RegistryLab.EF.Api/RegistryLab.EF.Api.http) contém exemplos de requisição com dados fictícios. O endereço de desenvolvimento está em `Properties/launchSettings.json`.

## Rotas

Base: `/api/usuarios`

| Método | Rota | Resultado |
| --- | --- | --- |
| `POST` | `/api/usuarios` | Cria um usuário; e-mail ou código repetido retorna `409`. |
| `GET` | `/api/usuarios` | Lista usuários sem campos de senha. |
| `GET` | `/api/usuarios/{email}` | Consulta pelo e-mail normalizado. |
| `PUT` | `/api/usuarios/{email}` | Substitui os dados editáveis. |
| `PATCH` | `/api/usuarios/{email}` | Altera somente os campos enviados. |
| `DELETE` | `/api/usuarios/{email}` | Remove o cadastro. |

A senha só é aceita na entrada para gerar o hash. O modelo de resposta contém e-mail, nome, código de pessoa, idade e sexo.

## Estrutura

```text
src/RegistryLab.EF.Api/   API, domínio, DTOs, contexto e migrations
docs/                    escopo, arquitetura, segurança e diagrama
.github/workflows/       build no GitHub Actions
RegistryLab.EF.sln       solução .NET
```

Detalhes: [escopo e aceite](docs/escopo.md), [arquitetura](docs/arquitetura.md), [segurança e limites](docs/seguranca.md) e [diagrama de implantação](docs/diagrams/implantacao.png).

## Compilar

```powershell
dotnet build RegistryLab.EF.sln --configuration Release
```

O workflow do GitHub compila a solução em pull requests e em alterações na branch principal. As evidências em PDF da versão anterior foram retiradas porque continham dados pessoais; esta revisão não as trata como evidência atual.

## Licença

MIT. Consulte [LICENSE](LICENSE).

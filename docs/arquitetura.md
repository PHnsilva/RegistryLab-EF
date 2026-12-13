# Arquitetura

## Visão geral

```text
Cliente local (Swagger/HTTP) -> ASP.NET Core API -> EF Core -> arquivo SQLite
```

O diagrama [implantacao.png](diagrams/implantacao.png) mostra os componentes executados no computador local. A fonte editável é [implantacao.json](diagrams/implantacao.json).

## Organização do código

- `Controllers/UsuariosController.cs`: rotas HTTP, validação automática do ASP.NET Core e códigos de resposta.
- `Dtos/`: contratos de entrada e resposta; `UsuarioResponse` não contém senha nem hash.
- `Models/Usuario.cs`: registro persistido, incluindo o campo `SenhaHash`.
- `Data/AppDbContext.cs`: mapeamento EF Core e índice único para código de pessoa.
- `Data/Migrations/`: histórico versionado do esquema SQLite.
- `Program.cs`: configuração da API, do provider SQLite e do hasher de senha.

## Persistência

O e-mail normalizado é a chave primária relacional. O código de pessoa tem índice único. As migrations registram as alterações do esquema e são aplicadas na inicialização para simplificar esta amostra local. Não há seed: o banco começa vazio.

## Decisões

- SQLite demonstra persistência relacional em um arquivo local, sem servidor externo.
- EF Core faz o mapeamento entre a entidade C# e a tabela; esse é o significado de ORM (Object-Relational Mapper).
- A senha é transformada pelo `PasswordHasher<Usuario>` antes de persistir.
- `PUT` substitui os campos editáveis e exige nova senha; `PATCH` atualiza somente os campos recebidos.
- A amostra mantém controller, modelo, DTO e contexto em um único projeto para não criar camadas sem necessidade.

# Escopo e critérios de aceite

## Objetivo

Manter uma amostra pequena de API para demonstrar ASP.NET Core, Entity Framework Core e persistência relacional em SQLite. O foco é leitura fácil de um CRUD acadêmico, sem infraestrutura de nuvem.

## Usuário e casos de uso

O usuário da amostra é uma pessoa desenvolvedora que executa a API localmente e usa Swagger ou um cliente HTTP para:

1. cadastrar um usuário;
2. listar e consultar cadastros;
3. substituir ou alterar parcialmente um cadastro;
4. remover um cadastro.

## Requisitos funcionais

- **RF-01:** oferecer `POST`, `GET` (lista e e-mail), `PUT`, `PATCH` e `DELETE` em `/api/usuarios`.
- **RF-02:** normalizar e-mail com espaços removidos e letras minúsculas; e-mail é chave primária.
- **RF-03:** impedir duplicidade de e-mail e de código de pessoa.
- **RF-04:** validar os campos do cadastro e devolver `400` quando a entrada não atender ao contrato.
- **RF-05:** persistir cadastros em SQLite por meio do EF Core.
- **RF-06:** criar e atualizar o hash de senha no servidor; nunca retornar senha ou hash.
- **RF-07:** aplicar as migrations do projeto ao iniciar a API.
- **RF-08:** exibir Swagger somente em desenvolvimento.

## Requisitos não funcionais e limites

- **RNF-01:** executar localmente com .NET 10 LTS e dependências sem serviço pago.
- **RNF-02:** manter armazenamento, inicialização e exemplos reproduzíveis a partir de um clone limpo.
- **RNF-03:** ignorar o arquivo de banco local e seus arquivos auxiliares no Git.
- **RNF-04:** compilar a solução em CI para pull requests e alterações na branch principal.
- **Limite:** não há autenticação, autorização, recuperação de conta, paginação ou hospedagem.
- **Limite:** os dados são fictícios; o projeto não deve receber dados pessoais reais.

## Critérios de aceite

- A solução restaura e compila com o SDK .NET 10.
- Uma execução local cria o esquema SQLite a partir das migrations, sem popular dados pessoais.
- A API oferece as seis operações descritas no README e responde `404` para cadastro inexistente.
- A resposta HTTP não contém os campos `senha` ou `senhaHash`.
- A tentativa de repetir e-mail ou código de pessoa é rejeitada.
- O workflow de CI conclui a compilação da solução.
- O repositório apresenta documentação e PNG do diagrama de implantação, com fonte JSON correspondente.

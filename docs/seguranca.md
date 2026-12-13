# Segurança e limites

- A senha recebida é processada com o `PasswordHasher<Usuario>` do ASP.NET Core; o banco guarda apenas o resultado derivado.
- Os endpoints serializam `UsuarioResponse`, não a entidade EF. Senha e hash não fazem parte das respostas.
- O antigo campo de lembrete de senha foi removido. Dicas de recuperação expõem informação e não substituem um fluxo seguro de recuperação.
- Swagger fica restrito ao ambiente `Development`.
- O exemplo não autentica nem autoriza chamadas. O hasher protege o dado persistido, mas não transforma o CRUD em um sistema de identidade.
- Use senhas e dados sintéticos que não sejam usados em outras contas.
- Esta revisão retira do branch atual o relatório manual antigo, que continha dados pessoais. Ela não reescreve commits anteriores do repositório público; cópias antigas podem continuar no histórico. Se uma senha usada naquele material tiver sido reutilizada em algum serviço, troque-a nesse serviço. A remoção completa do histórico Git exigiria uma alteração separada e coordenada.

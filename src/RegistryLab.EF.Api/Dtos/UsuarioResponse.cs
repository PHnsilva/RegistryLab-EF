namespace RegistryLab.EF.Api.Dtos;

public sealed record UsuarioResponse(
    string Email,
    string Nome,
    string CodigoPessoa,
    int Idade,
    string Sexo);

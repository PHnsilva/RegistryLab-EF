using System.ComponentModel.DataAnnotations;

namespace RegistryLab.EF.Api.Dtos;

public class UsuarioCreateRequest
{
    [Required, StringLength(120, MinimumLength = 1)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Senha { get; set; } = string.Empty;

    [Required, StringLength(60, MinimumLength = 1)]
    public string CodigoPessoa { get; set; } = string.Empty;

    [Range(0, 150)]
    public int Idade { get; set; }

    [Required, StringLength(20, MinimumLength = 1)]
    public string Sexo { get; set; } = string.Empty;
}

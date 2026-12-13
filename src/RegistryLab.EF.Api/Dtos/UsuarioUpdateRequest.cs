using System.ComponentModel.DataAnnotations;

namespace RegistryLab.EF.Api.Dtos;

public class UsuarioUpdateRequest
{
    [StringLength(120, MinimumLength = 1)]
    public string? Nome { get; set; }

    [StringLength(128, MinimumLength = 8)]
    public string? Senha { get; set; }

    [StringLength(60, MinimumLength = 1)]
    public string? CodigoPessoa { get; set; }

    [Range(0, 150)]
    public int? Idade { get; set; }

    [StringLength(20, MinimumLength = 1)]
    public string? Sexo { get; set; }
}

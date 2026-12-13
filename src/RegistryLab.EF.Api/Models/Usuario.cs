using System.ComponentModel.DataAnnotations;

namespace RegistryLab.EF.Api.Models;

public class Usuario
{
    [Key]
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [StringLength(512)]
    public string SenhaHash { get; set; } = string.Empty;

    [Required]
    [StringLength(60)]
    public string CodigoPessoa { get; set; } = string.Empty;

    [Range(0, 150)]
    public int Idade { get; set; }

    [Required]
    [StringLength(20)]
    public string Sexo { get; set; } = string.Empty;
}

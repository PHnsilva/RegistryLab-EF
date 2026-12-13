using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistryLab.EF.Api.Data;
using RegistryLab.EF.Api.Dtos;
using RegistryLab.EF.Api.Models;

namespace RegistryLab.EF.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController(
    AppDbContext db,
    IPasswordHasher<Usuario> passwordHasher) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioResponse>> Create(UsuarioCreateRequest request)
    {
        var email = NormalizarEmail(request.Email);
        var codigo = request.CodigoPessoa.Trim();

        if (await db.Usuarios.AnyAsync(usuario => usuario.Email == email))
            return Conflict(new { message = "E-mail já cadastrado." });

        if (await db.Usuarios.AnyAsync(usuario => usuario.CodigoPessoa == codigo))
            return Conflict(new { message = "Código de pessoa já cadastrado." });

        var usuario = new Usuario
        {
            Email = email,
            Nome = request.Nome.Trim(),
            CodigoPessoa = codigo,
            Idade = request.Idade,
            Sexo = request.Sexo.Trim()
        };
        usuario.SenhaHash = passwordHasher.HashPassword(usuario, request.Senha);

        db.Usuarios.Add(usuario);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            return Conflict(new { message = "E-mail ou código de pessoa já cadastrado." });
        }

        return CreatedAtAction(nameof(GetByEmail), new { email }, ToResponse(usuario));
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<UsuarioResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<UsuarioResponse>>> GetAll()
    {
        var usuarios = await db.Usuarios
            .OrderBy(usuario => usuario.Nome)
            .Select(usuario => new UsuarioResponse(
                usuario.Email,
                usuario.Nome,
                usuario.CodigoPessoa,
                usuario.Idade,
                usuario.Sexo))
            .ToListAsync();

        return Ok(usuarios);
    }

    [HttpGet("{email}")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioResponse>> GetByEmail(string email)
    {
        var usuario = await db.Usuarios.FindAsync(NormalizarEmail(email));
        return usuario is null ? NotFound() : Ok(ToResponse(usuario));
    }

    [HttpPut("{email}")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioResponse>> Replace(
        string email,
        UsuarioReplaceRequest request)
    {
        var usuario = await db.Usuarios.FindAsync(NormalizarEmail(email));
        if (usuario is null)
            return NotFound(new { message = "Usuário não encontrado." });

        var codigo = request.CodigoPessoa.Trim();
        if (await db.Usuarios.AnyAsync(item => item.Email != usuario.Email && item.CodigoPessoa == codigo))
            return Conflict(new { message = "Código de pessoa já cadastrado." });

        usuario.Nome = request.Nome.Trim();
        usuario.CodigoPessoa = codigo;
        usuario.Idade = request.Idade;
        usuario.Sexo = request.Sexo.Trim();
        usuario.SenhaHash = passwordHasher.HashPassword(usuario, request.Senha);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            return Conflict(new { message = "Código de pessoa já cadastrado." });
        }

        return Ok(ToResponse(usuario));
    }

    [HttpPatch("{email}")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioResponse>> Patch(
        string email,
        UsuarioUpdateRequest request)
    {
        var usuario = await db.Usuarios.FindAsync(NormalizarEmail(email));
        if (usuario is null)
            return NotFound(new { message = "Usuário não encontrado." });

        var codigo = request.CodigoPessoa?.Trim();
        if (codigo is not null && await db.Usuarios.AnyAsync(
                item => item.Email != usuario.Email && item.CodigoPessoa == codigo))
            return Conflict(new { message = "Código de pessoa já cadastrado." });

        if (request.Nome is not null) usuario.Nome = request.Nome.Trim();
        if (codigo is not null) usuario.CodigoPessoa = codigo;
        if (request.Idade.HasValue) usuario.Idade = request.Idade.Value;
        if (request.Sexo is not null) usuario.Sexo = request.Sexo.Trim();
        if (request.Senha is not null)
            usuario.SenhaHash = passwordHasher.HashPassword(usuario, request.Senha);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            return Conflict(new { message = "Código de pessoa já cadastrado." });
        }

        return Ok(ToResponse(usuario));
    }

    [HttpDelete("{email}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string email)
    {
        var usuario = await db.Usuarios.FindAsync(NormalizarEmail(email));
        if (usuario is null)
            return NotFound(new { message = "Usuário não encontrado." });

        db.Usuarios.Remove(usuario);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
        => exception.GetBaseException() is SqliteException { SqliteErrorCode: 19 };

    private static UsuarioResponse ToResponse(Usuario usuario) => new(
        usuario.Email,
        usuario.Nome,
        usuario.CodigoPessoa,
        usuario.Idade,
        usuario.Sexo);
}

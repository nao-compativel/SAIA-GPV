using Microsoft.AspNetCore.Identity;
using VulnManager.Web.Data.Entities;

namespace VulnManager.Web.Services;

// Servico simples pra nao salvar senha em texto puro no banco (usa PBKDF2 do proprio ASP.NET)
public class PasswordService
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string HashPassword(Usuario usuario, string plainPassword)
    {
        return _hasher.HashPassword(usuario, plainPassword);
    }

    public bool VerifyPassword(Usuario usuario, string plainPassword)
    {
        var result = _hasher.VerifyHashedPassword(usuario, usuario.Senha, plainPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}

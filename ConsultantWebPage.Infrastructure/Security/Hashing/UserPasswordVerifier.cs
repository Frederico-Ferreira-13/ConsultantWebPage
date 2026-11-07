using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Security.Hashing;

/// <summary>
/// Criei este serviço para verificar
/// as passwords armazenadas na base de dados.
///
/// Utilizo o ApplicationDbContext para obter
/// o hash através da propriedade shadow
/// PasswordHash já existente no mapeamento.
///
/// Delego a comparação criptográfica
/// ao IPasswordHasherService.
///
/// Desta forma, mantenho os detalhes
/// de persistência das credenciais
/// fora da entidade Users.
/// </summary>
public sealed class UserPasswordVerifier : IUserPasswordVerifier
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasherService _passwordHasher;

    public UserPasswordVerifier(
        ApplicationDbContext context,
        IPasswordHasherService passwordHasher)
    {
        _context = context
            ?? throw new ArgumentNullException(nameof(context));

        _passwordHasher = passwordHasher
            ?? throw new ArgumentNullException(nameof(passwordHasher));
    }

    /// <summary>
    /// Defini este método para procurar
    /// o hash do utilizador e verificar
    /// a password recebida.
    ///
    /// Não devolvo o hash à Application.
    /// Devolvo apenas o resultado da verificação.
    /// </summary>
    public async Task<bool> VerifyAsync(
        int userId,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0 ||
            string.IsNullOrEmpty(password))
        {
            return false;
        }

        string? storedHash = await _context.Users
            .AsNoTracking()
            .Where(user => user.Id == userId)
            .Select(user =>
                EF.Property<string>(
                    user,
                    "PasswordHash"))
            .SingleOrDefaultAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(storedHash))
        {
            return false;
        }

        return _passwordHasher.VerifyPassword(
            storedHash,
            password);
    }
}

using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ConsultantWebPage.Infrastructure.Persistence.Seeding;

/// <summary>
/// Cria a primeira conta administrativa
/// exclusivamente para desenvolvimento.
///
/// Reutiliza:
/// - Users.Create()
/// - ContactInfo.Create()
/// - IPasswordHasherService
/// - Users.SetPassword()
/// - Users.Approve()
///
/// Não modifica contas já existentes.
/// </summary>
public sealed class DevelopmentAdminSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IConfiguration _configuration;

    public DevelopmentAdminSeeder(
        ApplicationDbContext context,
        IPasswordHasherService passwordHasher,
        IConfiguration configuration)
    {
        _context = context
            ?? throw new ArgumentNullException(nameof(context));

        _passwordHasher = passwordHasher
            ?? throw new ArgumentNullException(nameof(passwordHasher));

        _configuration = configuration
            ?? throw new ArgumentNullException(nameof(configuration));
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        // ==========================================
        // 1. VALIDAR BASE DE DADOS
        // ==========================================

        string databaseName =
            _context.Database.GetDbConnection().Database;

        if (!string.Equals(
            databaseName,
            "ConsultantWebPage",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "O seeder administrativo só está autorizado " +
                "na base de desenvolvimento ConsultantWebPage.");
        }

        // ==========================================
        // 2. OBTER CONFIGURAÇÕES
        // ==========================================

        string fullName =
            _configuration["DevelopmentAdmin:FullName"]
            ?? "Administrador";

        string userName =
            _configuration["DevelopmentAdmin:UserName"]
            ?? "admin";

        string email =
            _configuration["DevelopmentAdmin:Email"]
            ?? throw new InvalidOperationException(
                "O email do administrador não foi configurado.");

        string phone =
            _configuration["DevelopmentAdmin:PhoneNumber"]
            ?? throw new InvalidOperationException(
                "O telefone do administrador não foi configurado.");

        string password =
            _configuration["DevelopmentAdmin:Password"]
            ?? throw new InvalidOperationException(
                "A password do administrador não foi configurada.");

        if (password.Length < 12)
        {
            throw new InvalidOperationException(
                "A password inicial deve ter pelo menos 12 caracteres.");
        }

        // ==========================================
        // 3. LOCALIZAR PAPEL ADMINISTRADOR
        // ==========================================

        UsersRole? adminRole = await _context.UsersRoles
            .SingleOrDefaultAsync(
                role => role.RoleName == AppRoles.Admin,
                cancellationToken);

        if (adminRole is null)
        {
            throw new InvalidOperationException(
                "O papel ADMINISTRADOR não existe na base de dados.");
        }

        // ==========================================
        // 4. IMPEDIR CONTAS DUPLICADAS
        // ==========================================

        bool adminExists = await _context.Users
            .AnyAsync(
                user => user.UsersRoleId == adminRole.Id,
                cancellationToken);

        if (adminExists)
        {
            return;
        }

        bool emailExists = await _context.Users
            .AnyAsync(
                user => user.Contact.Email == email.Trim().ToLower(),
                cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "O email configurado já pertence a outro utilizador.");
        }

        bool userNameExists = await _context.Users
            .AnyAsync(
                user => user.UserName == userName,
                cancellationToken);

        if (userNameExists)
        {
            throw new InvalidOperationException(
                "O nome de utilizador configurado já existe.");
        }

        // ==========================================
        // 5. CRIAR CONTACTO
        // ==========================================

        var contactResult = ContactInfo.Create(
            email,
            phone);

        if (!contactResult.IsSuccessful)
        {
            throw new InvalidOperationException(
                $"Contactos inválidos: {contactResult.Error.Message}");
        }

        // ==========================================
        // 6. CRIAR ENTIDADE USERS
        // ==========================================

        var createResult = Users.Create(
            fullName,
            userName,
            contactResult.Value!,
            adminRole.Id);

        if (!createResult.IsSuccessful)
        {
            throw new InvalidOperationException(
                $"Não foi possível criar o administrador: " +
                createResult.Error.Message);
        }

        Users admin = createResult.Value!;

        // ==========================================
        // 7. GERAR HASH BCrypt
        // ==========================================

        string salt = _passwordHasher.GenerateSalt();

        var hashResult = _passwordHasher.HashPassword(
            password,
            salt);

        if (!hashResult.IsSuccessful)
        {
            throw new InvalidOperationException(
                "Não foi possível gerar as credenciais.");
        }

        var passwordResult = admin.SetPassword(
            hashResult.Value!.Hash,
            salt);

        if (!passwordResult.IsSuccessful)
        {
            throw new InvalidOperationException(
                "Não foi possível atribuir as credenciais.");
        }

        // ==========================================
        // 8. APROVAR A CONTA
        // ==========================================

        var approvalResult = admin.Approve();

        if (!approvalResult.IsSuccessful)
        {
            throw new InvalidOperationException(
                "Não foi possível aprovar a conta administrativa.");
        }

        // ==========================================
        // 9. GUARDAR NO SQL SERVER
        // ==========================================

        _context.Users.Add(admin);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
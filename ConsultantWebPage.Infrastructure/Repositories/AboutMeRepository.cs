using System;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência dos perfis
/// profissionais dos consultores imobiliários.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IAboutMeRepository para disponibilizar
/// as consultas específicas da entidade AboutMe.
///
/// Utilizo ApplicationDbContext para comunicar
/// com a base de dados através do Entity Framework Core.
///
/// A confirmação das alterações será realizada
/// pelo Unit of Work.
/// </summary>
public class AboutMeRepository
    : GenericRepository<AboutMe>, IAboutMeRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor da classe base
    /// GenericRepository.
    /// </summary>
    public AboutMeRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// o perfil profissional de um utilizador.
    ///
    /// Utilizo UserId para localizar
    /// o registo associado ao consultor.
    ///
    /// Não utilizo AsNoTracking porque
    /// este método também é utilizado
    /// para atualizar os dados do perfil.
    ///
    /// Quando o perfil não existe,
    /// devolvo um Result com erro NotFound.
    /// </summary>
    public async Task<Result<AboutMe>> GetByUserIdAsync(
        int userId)
    {
        // Valido o identificador recebido.
        if (userId <= 0)
        {
            return Result<AboutMe>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do utilizador é inválido."
                )
            );
        }

        // Procuro o perfil associado ao utilizador.
        // A entidade fica acompanhada pelo EF Core.
        AboutMe? profile = await _context.AboutMe
            .SingleOrDefaultAsync(
                a => a.UserId == userId);

        // Devolvo NotFound quando não existe perfil.
        if (profile is null)
        {
            return Result<AboutMe>.Failure(
                Error.NotFound(
                    "ABOUTME.NOT_FOUND",
                    "Biografia não encontrada."
                )
            );
        }

        // Devolvo o perfil encontrado.
        return Result<AboutMe>.Success(profile);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se um utilizador já possui
    /// um perfil profissional registado.
    ///
    /// Utilizo AnyAsync para executar
    /// a verificação na base de dados
    /// sem carregar a entidade completa.
    ///
    /// Devolvo false quando o identificador
    /// é inválido ou quando não existe perfil.
    ///
    /// Este método ajuda a evitar
    /// a criação de perfis duplicados.
    /// </summary>
    public async Task<bool> ExistsByUserIdAsync(
        int userId)
    {
        // Identificadores inválidos
        // não correspondem a utilizadores.
        if (userId <= 0)
        {
            return false;
        }

        // Verifico se já existe
        // um perfil associado ao utilizador.
        return await _context.AboutMe
            .AnyAsync(a => a.UserId == userId);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência dos leads.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei ILeadRepository para consultar leads
/// por consultor, imóvel e estado de acompanhamento.
///
/// Acrescentei consultas para identificar contactos
/// anteriores e contactos recebidos recentemente.
///
/// Utilizo o ApplicationDbContext para executar
/// as consultas através do Entity Framework Core.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class LeadsRepository
    : GenericRepository<Lead>, ILeadRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    /// </summary>
    public LeadsRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter todos
    /// os leads atribuídos a um consultor.
    ///
    /// Utilizo ConsultantId para filtrar
    /// os contactos do consultor indicado.
    ///
    /// Ordeno os leads pelos mais recentes
    /// e utilizo AsNoTracking por ser
    /// uma consulta de leitura.
    ///
    /// Quando não existem leads,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Lead>>>
        GetByConsultantIdAsync(int consultantId)
    {
        if (consultantId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do consultor é inválido."
            );
        }

        List<Lead> leads = await _dbSet
            .AsNoTracking()
            .Where(l => l.ConsultantId == consultantId)
            .OrderByDescending(l => l.CreatedAt)
            .ThenByDescending(l => l.Id)
            .ToListAsync();

        return Result<IEnumerable<Lead>>.Success(leads);
    }

    /// <summary>
    /// Criei este método para obter os leads
    /// associados a determinado imóvel.
    ///
    /// Utilizo RealEstateId para localizar
    /// os pedidos de contacto recebidos.
    ///
    /// Ordeno os resultados pelos mais recentes.
    ///
    /// A Application deverá verificar
    /// se o utilizador tem autorização
    /// para consultar os leads deste imóvel.
    ///
    /// Quando não existem resultados,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Lead>>>
        GetByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        List<Lead> leads = await _dbSet
            .AsNoTracking()
            .Where(l => l.RealEstateId == realEstateId)
            .OrderByDescending(l => l.CreatedAt)
            .ThenByDescending(l => l.Id)
            .ToListAsync();

        return Result<IEnumerable<Lead>>.Success(leads);
    }

    /// <summary>
    /// Criei este método para contar
    /// os leads associados a um imóvel.
    ///
    /// Utilizo CountAsync para obter
    /// a quantidade diretamente na base de dados.
    ///
    /// Quando não existem leads,
    /// devolvo Success(0).
    /// </summary>
    public async Task<Result<int>>
        GetCountByRealEstateIdAsync(int realEstateId)
    {
        if (realEstateId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        int count = await _dbSet
            .CountAsync(l =>
                l.RealEstateId == realEstateId);

        return Result<int>.Success(count);
    }

    /// <summary>
    /// Criei este método para obter os leads
    /// de um consultor com determinado estado.
    ///
    /// Utilizo o Value Object LeadStatus
    /// para receber um estado válido.
    ///
    /// Na consulta utilizo StatusValue,
    /// porque é esta propriedade que é
    /// persistida na base de dados.
    ///
    /// Filtro também por ConsultantId
    /// para não misturar os contactos
    /// de diferentes consultores.
    ///
    /// Quando não existem correspondências,
    /// devolvo uma coleção vazia.
    /// </summary>
    public async Task<Result<IEnumerable<Lead>>>
        GetByConsultantIdAndStatusAsync(
            int consultantId,
            LeadStatus status)
    {
        if (consultantId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do consultor é inválido."
            );
        }

        if (status is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O estado do lead é inválido."
            );
        }

        string statusValue = status.Value;

        List<Lead> leads = await _dbSet
            .AsNoTracking()
            .Where(l =>
                l.ConsultantId == consultantId &&
                l.StatusValue == statusValue)
            .OrderByDescending(l => l.CreatedAt)
            .ThenByDescending(l => l.Id)
            .ToListAsync();

        return Result<IEnumerable<Lead>>.Success(leads);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se determinado email enviou
    /// um contacto recentemente.
    ///
    /// Utilizo sinceUtc para limitar
    /// a pesquisa aos contactos criados
    /// a partir da data indicada.
    ///
    /// O período considerado recente
    /// será definido pela Application,
    /// de acordo com as regras de negócio.
    ///
    /// Permito RealEstateId null para consultar
    /// contactos gerais sem imóvel associado.
    ///
    /// Devolvo Success(true) quando encontro
    /// pelo menos um contacto correspondente.
    /// </summary>
    public async Task<Result<bool>> HasRecentByEmailAsync(
        string email,
        int? realEstateId,
        DateTime sinceUtc)
    {
        string normalizedEmail =
            email?.Trim().ToLowerInvariant()
            ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O email é obrigatório."
            );
        }

        if (normalizedEmail.Length > 255)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O email não pode exceder 255 caracteres."
            );
        }

        if (realEstateId.HasValue &&
            realEstateId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        if (sinceUtc == default ||
            sinceUtc.Kind != DateTimeKind.Utc)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A data inicial deve ser uma data UTC válida."
            );
        }

        bool hasRecentLead = await _dbSet
            .AnyAsync(l =>
                l.Contact.Email == normalizedEmail &&
                l.RealEstateId == realEstateId &&
                l.CreatedAt >= sinceUtc);

        return Result<bool>.Success(hasRecentLead);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se já existe um lead com determinado
    /// email associado a um imóvel.
    ///
    /// Ao contrário de HasRecentByEmailAsync,
    /// não aplico qualquer filtro por data.
    ///
    /// Permito RealEstateId null para pesquisar
    /// contactos gerais sem imóvel associado.
    ///
    /// Utilizo AnyAsync para verificar
    /// a existência sem carregar a entidade.
    ///
    /// Devolvo Success(true) quando existe
    /// um contacto correspondente
    /// e Success(false) caso contrário.
    /// </summary>
    public async Task<Result<bool>>
        ExistsByEmailAndRealEstateAsync(
            string email,
            int? realEstateId)
    {
        string normalizedEmail =
            email?.Trim().ToLowerInvariant()
            ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O email é obrigatório."
            );
        }

        if (normalizedEmail.Length > 255)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O email não pode exceder 255 caracteres."
            );
        }

        if (realEstateId.HasValue &&
            realEstateId.Value <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        bool exists = await _dbSet
            .AnyAsync(l =>
                l.Contact.Email == normalizedEmail &&
                l.RealEstateId == realEstateId);

        return Result<bool>.Success(exists);
    }
}

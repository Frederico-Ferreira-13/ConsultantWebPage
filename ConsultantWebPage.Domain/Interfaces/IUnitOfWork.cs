
using System;
using System.Threading.Tasks;

namespace ConsultantWebPage.Domain.Interfaces;

/// <summary>
/// Criei esta interface para centralizar o acesso
/// aos repositórios utilizados pela aplicação.
///
/// O objetivo é permitir que diferentes operações
/// de persistência sejam coordenadas através
/// de uma única unidade de trabalho.
///
/// Também defini métodos para iniciar, confirmar
/// e reverter transações.
///
/// A implementação concreta ficará na Infrastructure,
/// utilizando o Entity Framework Core.
///
/// Mantenho IDisposable porque a implementação atual
/// gere recursos associados às transações.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IUsersRepository Users { get; }

    IUsersRoleRepository UsersRole { get; }

    IUserSettingRepository UserSettings { get; }

    IAboutMeRepository AboutMe { get; }

    IRealEstateRepository RealEstates { get; }

    IRealEstateTypeRepository RealEstatesTypes { get; }

    ICityRepository Cities { get; }

    ICategoryRepository Categories { get; }

    ICategoryTypeRepository CategoryTypes { get; }

    IRealEstateCategoryRepository RealEstatesCategories
    {
        get;
    }

    IRealEstateMediaRepository RealEstatesMedia { get; }


    ILeadAssignmentHistoryRepository LeadAssignmentHistories { get; }


    ILeadRepository Leads { get; }

    IPropertyEvaluationRepository PropertiesEvaluations
    {
        get;
    }

    IFavoriteRepository Favorites { get; }

    ICommentRepository Comments { get; }

    IConsultantInvitationRepository ConsultantInvitations { get; }

    IInvitationOutboxRepository InvitationOutbox { get; }

    INotificationRepository Notifications { get; }

    IRatingRepository Rating { get; }

    IPostRepository Posts { get; }

    IPropertyVisitRepository PropertyVisits { get; }

    ITestimonialsRepository Testimonials { get; }


    /// <summary>
    /// Defini este método para iniciar
    /// uma transação de persistência.
    ///
    /// Utilizo-o quando uma operação necessita
    /// de coordenar várias alterações.
    ///
    /// A implementação deverá impedir
    /// o início de transações incompatíveis.
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Defini este método para guardar
    /// as alterações pendentes na base de dados.
    ///
    /// Na implementação atual, também confirma
    /// a transação quando existe uma transação ativa.
    ///
    /// O valor devolvido representa o número
    /// de entradas afetadas pelo SaveChangesAsync,
    /// não o número de transações confirmadas.
    /// </summary>
    Task<int> CommitAsync();

    /// <summary>
    /// Defini este método para reverter
    /// uma transação ativa.
    ///
    /// Utilizo-o quando uma operação falha
    /// antes de a transação ser confirmada.
    ///
    /// A implementação atual deverá libertar
    /// os recursos associados à transação.
    /// </summary>
    void Rollback();

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

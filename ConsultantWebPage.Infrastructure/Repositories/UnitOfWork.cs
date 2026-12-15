using System;
using System.Data;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ConsultantWebPage.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly ApplicationDbContext _context;

    private IDbContextTransaction? _transaction;

    private bool _disposed;

    public IUsersRepository Users { get; }

    public IUsersRoleRepository UsersRole { get; }

    public IUserSettingRepository UserSettings { get; }

    public IAboutMeRepository AboutMe { get; }

    public IRealEstateRepository RealEstates { get; }

    public IRealEstateTypeRepository RealEstatesTypes { get; }

    public ICityRepository Cities { get; }

    public ICategoryRepository Categories { get; }

    public ICategoryTypeRepository CategoryTypes { get; }

    public IRealEstateCategoryRepository RealEstatesCategories
    {
        get;
    }

    public IRealEstateMediaRepository RealEstatesMedia { get; }

    public ILeadAssignmentHistoryRepository LeadAssignmentHistories { get; }

    public ILeadRepository Leads { get; }

    public IPropertyEvaluationRepository PropertiesEvaluations
    {
        get;
    }

    /// <summary>
    /// Disponibiliza o repositório responsável
    /// pelas notificações da plataforma.
    /// </summary>
    public INotificationRepository Notifications { get; }

    public IFavoriteRepository Favorites { get; }

    public ICommentRepository Comments { get; }

    public IConsultantInvitationRepository ConsultantInvitations { get; }

    public IInvitationOutboxRepository InvitationOutbox { get; }

    public IRatingRepository Rating { get; }

    public IPostRepository Posts { get; }

    public IPropertyVisitRepository PropertyVisits { get; }

    public ITestimonialsRepository Testimonials { get; }

    public UnitOfWork(
        ApplicationDbContext context,
        IAboutMeRepository aboutMe,
        ICategoryRepository categories,
        ICategoryTypeRepository categoryTypes,
        ICityRepository cities,
        ICommentRepository comments,
        IFavoriteRepository favorites,
        ILeadRepository leads,
        ILeadAssignmentHistoryRepository leadAssignmentHistories,
        INotificationRepository notifications,
        IPostRepository posts,
        IPropertyEvaluationRepository propertiesEvaluations,
        IRatingRepository rating,
        IRealEstateRepository realEstates,
        IRealEstateCategoryRepository realEstatesCategories,
        IRealEstateMediaRepository realEstatesMedia,
        IRealEstateTypeRepository realEstatesTypes,
        ITestimonialsRepository testimonials,
        IUsersRepository users,
        IUserSettingRepository userSettings,
        IUsersRoleRepository usersRole,
        IPropertyVisitRepository propertyVisits,
        IInvitationOutboxRepository invitationOutbox,
        IConsultantInvitationRepository consultantInvitations)
    {
        _context = context
            ?? throw new ArgumentNullException(nameof(context));

        AboutMe = aboutMe;
        Categories = categories;
        CategoryTypes = categoryTypes;
        Cities = cities;
        Comments = comments;
        Favorites = favorites;
        Leads = leads;
        LeadAssignmentHistories = leadAssignmentHistories;
        Notifications = notifications
            ?? throw new ArgumentNullException(nameof(notifications));
        Posts = posts;
        PropertiesEvaluations = propertiesEvaluations;
        Rating = rating;
        RealEstates = realEstates;
        RealEstatesCategories = realEstatesCategories;
        RealEstatesMedia = realEstatesMedia;
        RealEstatesTypes = realEstatesTypes;
        Testimonials = testimonials;
        Users = users;
        UserSettings = userSettings;
        UsersRole = usersRole;
        PropertyVisits = propertyVisits;
        ConsultantInvitations = consultantInvitations;
        InvitationOutbox = invitationOutbox;
    }

    public async Task BeginTransactionAsync()
    {
        ThrowIfDisposed();

        if (_transaction is not null ||
            _context.Database.CurrentTransaction is not null)
        {
            throw new InvalidOperationException(
                "Já existe uma transação ativa.");
        }

        _transaction = await _context.Database
            .BeginTransactionAsync(
                IsolationLevel.ReadCommitted);
    }

    public async Task<int> CommitAsync()
    {
        ThrowIfDisposed();

        if (_transaction is null)
        {
            return await _context.SaveChangesAsync();
        }

        IDbContextTransaction transaction = _transaction;

        try
        {
            // Guardo as alterações realizadas
            // pelos repositórios.
            int affectedRows =
                await _context.SaveChangesAsync();

            // Confirmo a transação apenas
            // depois de guardar os dados.
            await transaction.CommitAsync();

            return affectedRows;
        }
        catch
        {
            // Se a persistência ou confirmação falhar,
            // tento reverter a transação.
            try
            {
                await transaction.RollbackAsync();
            }
            catch
            {
                // Preservo a exceção original.
                // O registo destas falhas será tratado
                // através do sistema de logging.
            }

            throw;
        }
        finally
        {
            // Liberto a transação, mesmo que
            // a operação tenha terminado com erro.
            _transaction = null;

            await transaction.DisposeAsync();
        }
    }

    public void Rollback()
    {
        if (_transaction is null)
        {
            return;
        }

        IDbContextTransaction transaction = _transaction;

        try
        {
            transaction.Rollback();
        }
        finally
        {
            // Liberto sempre a referência
            // à transação utilizada.
            _transaction = null;

            transaction.Dispose();
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        try
        {
            _transaction?.Dispose();
        }
        finally
        {
            _transaction = null;
            _disposed = true;
        }

        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(
                nameof(UnitOfWork));
        }
    }

    /// <summary>
    /// Guarda as alterações pendentes sem confirmar
    /// a transação atualmente ativa.
    ///
    /// Permite obter identificadores gerados
    /// pela base de dados antes do CommitAsync.
    /// </summary>
    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (_transaction is null)
        {
            throw new InvalidOperationException(
                "SaveChangesAsync requer uma transação ativa.");
        }

        return await _context.SaveChangesAsync(
            cancellationToken);
    }
}
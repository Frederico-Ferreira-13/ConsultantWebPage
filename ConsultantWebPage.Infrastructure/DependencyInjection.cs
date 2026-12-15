using System;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Application.Services;
using ConsultantWebPage.Domain.Interfaces;
using ConsultantWebPage.Infrastructure.Auth;
using ConsultantWebPage.Infrastructure.Cloud;
using ConsultantWebPage.Infrastructure.Import;
using ConsultantWebPage.Infrastructure.Repositories;
using ConsultantWebPage.Infrastructure.Security.Hashing;
using ConsultantWebPage.Infrastructure.Persistence.Seeding;
using ConsultantWebPage.Infrastructure.Email;
using ConsultantWebPage.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ConsultantWebPage.Infrastructure;

/// <summary>
/// Criei esta classe para centralizar o registo
/// das dependências da camada Infrastructure.
///
/// Registo o DbContext, os repositórios,
/// o UnitOfWork e os serviços externos.
///
/// Desta forma, mantenho o Program.cs da API
/// independente das implementações concretas.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Criei este método para adicionar os serviços
    /// da Infrastructure ao sistema de injeção
    /// de dependências do ASP.NET Core.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        // ==========================================
        // PROTEÇÃO DOS TOKENS DE CONVITES
        // ==========================================

        services.AddDataProtection()
            .SetApplicationName("ConsultantWebPage");

        services.AddScoped<
            IInvitationTokenProtector,
            InvitationTokenProtector>();

        // ==========================================
        // CONFIGURAÇÃO DO SERVIÇO DE EMAIL
        // ==========================================

        var smtpSettings = configuration
            .GetSection("Email:Smtp")
            .Get<SmtpEmailSettings>()
            ?? new SmtpEmailSettings();

        services.AddSingleton(smtpSettings);

        services.AddScoped<
            IConsultantInvitationEmailSender,
            ConsultantInvitationEmailSender>();

        // Configuro a ligação ao SQL Server.
        string connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "A connection string DefaultConnection " +
                "não foi configurada.");

        services.AddDbContext<ApplicationDbContext>(
            options => options.UseSqlServer(connectionString));

        services.AddScoped<DatabaseSeeder>();
        services.AddScoped<DevelopmentAdminSeeder>();

        // Registo os repositórios com ciclo de vida Scoped.
        services.AddScoped<
            IAboutMeRepository,
            AboutMeRepository>();

        services.AddScoped<
            ICategoryRepository,
            CategoryRepository>();

        services.AddScoped<
            ICategoryTypeRepository,
            CategoryTypeRepository>();

        services.AddScoped<
            ICityRepository,
            CitiesRepository>();

        services.AddScoped<
            ICommentRepository,
            CommentsRepository>();

        services.AddScoped<
            IConsultantInvitationRepository,
            ConsultantInvitationRepository>();

        services.AddScoped<
            IInvitationOutboxRepository,
            InvitationOutboxRepository>();

        services.AddScoped<
            INotificationRepository,
            NotificationRepository>();

        services.AddScoped<
            IFavoriteRepository,
            FavoritesRepository>();

        services.AddScoped<
            ILeadRepository,
            LeadsRepository>();

        services.AddScoped<
            ILeadAssignmentHistoryRepository,
            LeadAssignmentHistoryRepository>();

        services.AddScoped<
            IPostRepository,
            PostsRepository>();

        services.AddScoped<
            IPropertyEvaluationRepository,
            PropertyEvaluationRepository>();

        services.AddScoped<
            IPropertyVisitRepository,
            PropertyVisitRepository>();

        services.AddScoped<
            IRatingRepository,
            RatingsRepository>();

        services.AddScoped<
            IRealEstateRepository,
            RealEstateRepository>();

        services.AddScoped<
            IRealEstateCategoryRepository,
            RealEstateCategoriesRepository>();

        services.AddScoped<
            IRealEstateMediaRepository,
            RealEstateMediaRepository>();

        services.AddScoped<
            IRealEstateTypeRepository,
            RealEstateTypeRepository>();

        services.AddScoped<
            ITestimonialsRepository,
            TestimonialsRepository>();

        services.AddScoped<
            IUsersRepository,
            UsersRepository>();

        services.AddScoped<
            IUserSettingRepository,
            UserSettingRepository>();

        services.AddScoped<
            IUsersRoleRepository,
            UsersRoleRepository>();


        services.AddScoped<
            IUnitOfWork,
            UnitOfWork>();


        JwtSettings jwtSettings =
            configuration.GetSection("JwtSettings")
                .Get<JwtSettings>()
            ?? throw new InvalidOperationException(
                "A secção JwtSettings não foi configurada.");

        jwtSettings.Validate();

        services.AddSingleton(jwtSettings);


        // Serviço responsável pela criação
        // e verificação dos hashes BCrypt.
        services.AddScoped<
            IPasswordHasherService,
            PasswordHasherService>();

        // Serviço utilizado pelo LoginCommandHandler
        // para verificar as credenciais guardadas.
        services.AddScoped<
            IUserPasswordVerifier,
            UserPasswordVerifier>();

        // Serviço responsável pela geração de tokens JWT.
        services.AddScoped<
            ITokenService,
            TokenService>();

        // Registo o serviço responsável pelo envio
        // de imagens e vídeos para o Cloudinary.
        //
        // É utilizado pelos handlers:
        // - UploadImageCommandHandler
        // - UploadVideoCommandHandler
        services.AddScoped<
            ICloudService,
            CloudService>();

        // Mantenho o provider de demonstração
        // para compatibilidade com o projeto atual.
        services.AddScoped<
            IPropertyImportProvider,
            MockImportProvider>();

        // Serviço de importação de imóveis.
        services.AddScoped<
            IPropertyImportService,
            PropertyImportService>();

        
        // ==========================================
        // PROCESSADOR DE CONVITES - OUTBOX
        // ==========================================

        bool outboxEnabled = configuration.GetValue<bool>(
            "ConsultantInvitations:OutboxEnabled");

        if (outboxEnabled)
        {
            string acceptUrl = configuration[
                "ConsultantInvitations:AcceptUrl"]
                ?? throw new InvalidOperationException(
                    "O endereço de aceitação não foi configurado.");

            // Validar o endereço de aceitação.
            if (!Uri.TryCreate(
                    acceptUrl,
                    UriKind.Absolute,
                    out Uri? uri) ||
                (uri.Scheme != Uri.UriSchemeHttps &&
                 !(uri.Scheme == Uri.UriSchemeHttp &&
                   uri.IsLoopback)) ||
                !string.IsNullOrEmpty(uri.Fragment))
            {
                throw new InvalidOperationException(
                    "O endereço de aceitação deve utilizar HTTPS " +
                    "ou HTTP local, sem fragmentos.");
            }

            services.AddHostedService(provider =>
                new InvitationOutboxWorker(
                    provider.GetRequiredService<IServiceScopeFactory>(),
                    provider.GetRequiredService<
                        ILogger<InvitationOutboxWorker>>(),
                    acceptUrl));
        }

        return services;
    }
}

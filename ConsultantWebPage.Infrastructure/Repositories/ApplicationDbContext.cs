using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este contexto para configurar a persistência
/// das entidades do Domain através do Entity Framework Core.
///
/// Centralizei o mapeamento das tabelas, colunas,
/// chaves primárias, relações e Value Objects.
///
/// Nesta fase, preservo os nomes das colunas existentes
/// para facilitar a transição da arquitetura antiga.
///
/// As migrações e alterações efetivas à base de dados
/// serão revistas separadamente.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<RealEstate> RealEstates => Set<RealEstate>();

    public DbSet<RealEstateType> RealEstateTypes =>
        Set<RealEstateType>();

    public DbSet<RealEstateMedia> RealEstateMedia =>
        Set<RealEstateMedia>();

    public DbSet<RealEstateCategory> RealEstateCategories =>
        Set<RealEstateCategory>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<CategoryType> CategoryTypes =>
        Set<CategoryType>();

    public DbSet<City> Cities => Set<City>();

    public DbSet<AboutMe> AboutMe => Set<AboutMe>();

    public DbSet<LeadAssignmentHistory> LeadAssignmentHistories =>
        Set<LeadAssignmentHistory>();

    public DbSet<Lead> Leads => Set<Lead>();

    public DbSet<Notification> Notifications
        => Set<Notification>();

    public DbSet<PropertyEvaluations> PropertyEvaluations =>
        Set<PropertyEvaluations>();

    public DbSet<PropertyVisit> PropertyVisits =>
        Set<PropertyVisit>();

    public DbSet<Testimonials> Testimonials =>
        Set<Testimonials>();

    public DbSet<Post> Posts => Set<Post>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<ConsultantInvitation> ConsultantInvitations
        => Set<ConsultantInvitation>();

    public DbSet<InvitationOutboxMessage> InvitationOutboxMessages
        => Set<InvitationOutboxMessage>();

    public DbSet<Favorite> Favorites => Set<Favorite>();

    public DbSet<Rating> Ratings => Set<Rating>();

    public DbSet<Users> Users => Set<Users>();

    public DbSet<UsersRole> UsersRoles => Set<UsersRole>();

    public DbSet<UserSettings> UserSettings =>
        Set<UserSettings>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ConsultantInvitation>(entity =>
        {
            entity.ToTable("ConsultantInvitations");

            // Chave primária herdada de Entity.
            MapEntityId(entity, "InvitationId");

            // InvitationId é apenas um alias de Id.
            entity.Ignore(i => i.InvitationId);

            // Administrador que criou o convite.
            entity.Property(i => i.InvitedByUserId)
                .IsRequired();

            // Identificação do consultor.
            entity.Property(i => i.FullName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(i => i.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(i => i.PhoneNumber)
                .HasMaxLength(50)
                .IsRequired(false);

            // Apenas guardamos o hash do token.
            entity.Property(i => i.TokenHash)
                .IsRequired()
                .HasMaxLength(64)
                .IsUnicode(false);

            // Datas do ciclo de vida do convite.
            entity.Property(i => i.CreatedAtUtc)
                .IsRequired()
                .HasColumnType("datetime2");

            entity.Property(i => i.ExpiresAtUtc)
                .IsRequired()
                .HasColumnType("datetime2");

            entity.Property(i => i.AcceptedAtUtc)
                .IsRequired(false)
                .HasColumnType("datetime2");

            entity.Property(i => i.RevokedAtUtc)
                .IsRequired(false)
                .HasColumnType("datetime2");

            entity.Property(i => i.AcceptedUserId)
                .IsRequired(false);

            // Relação com o proprietário que convidou.
            entity.HasOne<Users>()
                .WithMany()
                .HasForeignKey(i => i.InvitedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relação com a conta criada após aceitação.
            entity.HasOne<Users>()
                .WithMany()
                .HasForeignKey(i => i.AcceptedUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Um token não pode identificar dois convites.
            entity.HasIndex(i => i.TokenHash)
                .IsUnique();

            // Facilita a pesquisa de convites por email.
            entity.HasIndex(i => new
            {
                i.Email,
                i.ExpiresAtUtc
            });

            // Facilita a listagem administrativa.
            entity.HasIndex(i => new
            {
                i.InvitedByUserId,
                i.CreatedAtUtc
            });
        });

        modelBuilder.Entity<InvitationOutboxMessage>(entity =>
        {
            // Nome da tabela no SQL Server.
            entity.ToTable("InvitationOutboxMessages");

            // Chave primária herdada de Entity.
            MapEntityId(entity, "OutboxMessageId");

            // OutboxMessageId é apenas um alias de Id.
            entity.Ignore(m => m.OutboxMessageId);

            // Hash que identifica o convite associado.
            entity.Property(m => m.InvitationTokenHash)
                .IsRequired()
                .HasMaxLength(64)
                .IsUnicode(false);

            entity.Property(m => m.LeaseId)
                .HasColumnType("uniqueidentifier")
                .IsRequired(false);

            entity.Property(m => m.LeaseUntilUtc)
                .HasColumnType("datetime2")
                .IsRequired(false);

            entity.HasIndex(m => new
            {
                m.SentAtUtc,
                m.NextAttemptAtUtc,
                m.LeaseUntilUtc
            });

            // Dados do destinatário.
            entity.Property(m => m.RecipientEmail)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(m => m.RecipientName)
                .IsRequired()
                .HasMaxLength(255);

            // Token encriptado.
            // Deve ser protegido antes de chegar
            // ao repositório.
            entity.Property(m => m.ProtectedToken)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            // Data de criação em UTC.
            entity.Property(m => m.CreatedAtUtc)
                .IsRequired()
                .HasColumnType("datetime2");

            // Data em que o email foi enviado.
            entity.Property(m => m.SentAtUtc)
                .IsRequired(false)
                .HasColumnType("datetime2");

            // Próxima tentativa de envio.
            entity.Property(m => m.NextAttemptAtUtc)
                .IsRequired(false)
                .HasColumnType("datetime2");

            // Número de tentativas realizadas.
            entity.Property(m => m.AttemptCount)
                .IsRequired()
                .HasDefaultValue(0);

            // Último erro de envio.
            entity.Property(m => m.LastError)
                .HasMaxLength(500)
                .IsRequired(false);

            // Relação com ConsultantInvitations.
            entity.HasOne<ConsultantInvitation>()
                .WithMany()
                .HasPrincipalKey(i => i.TokenHash)
                .HasForeignKey(m => m.InvitationTokenHash)
                .OnDelete(DeleteBehavior.Restrict);

            // Uma mensagem por convite.
            entity.HasIndex(m => m.InvitationTokenHash)
                .IsUnique();

            // Facilita a pesquisa dos envios pendentes.
            entity.HasIndex(m => new
            {
                m.SentAtUtc,
                m.NextAttemptAtUtc,
                m.CreatedAtUtc
            });
        });

        modelBuilder.Entity<UsersRole>(entity =>
        {
            entity.ToTable("UserRoles");

            MapEntityId(entity, "UsersRoleId");
            entity.Ignore(r => r.UsersRoleId);

            entity.Property(r => r.RoleName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(r => r.RoleName)
                .IsUnique();
        });

        modelBuilder.Entity<Users>(entity =>
        {
            entity.ToTable("Users");

            MapEntityId(entity, "UserId");

            entity.Ignore(u => u.UserId);

            // IsDeleted é calculado através de DeletedAt.
            entity.Ignore(u => u.IsDeleted);

            entity.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(u => u.UserName)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasIndex(u => u.UserName)
                .IsUnique();

            // Configurei ContactInfo como Value Object.
            entity.OwnsOne(u => u.Contact, contact =>
            {
                contact.Property(c => c.Email)
                    .HasColumnName("Email")
                    .IsRequired()
                    .HasMaxLength(255);

                contact.Property(c => c.PhoneNumber)
                    .HasColumnName("Phone")
                    .HasMaxLength(50)
                    .IsRequired(false);

                contact.HasIndex(c => c.Email)
                    .IsUnique();
            });

            entity.Navigation(u => u.Contact)
                .IsRequired();

            entity.Property(u => u.IsActive)
                .HasDefaultValue(true);

            entity.Property(u => u.IsApproved)
                .HasDefaultValue(false);

            entity.Property(u => u.UsersRoleId)
                .HasColumnName("UserRoleId");

            entity.Property(u => u.PasswordHash)
                .HasColumnName("PasswordHash")
                .IsRequired();

            entity.Property(u => u.Salt)
                .HasColumnName("Salt")
                .IsRequired();

            entity.HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.UsersRoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserSettings>(entity =>
        {
            entity.ToTable("UserSettings");

            MapEntityId(entity, "UserSettingsId");

            entity.Ignore(s => s.UserSettingsId);

            entity.HasIndex(s => s.UserId)
                .IsUnique();

            // Preservo temporariamente os defaults da BD.
            entity.Property(s => s.Theme)
                .HasMaxLength(50)
                .HasDefaultValue("Light");

            entity.Property(s => s.Language)
                .HasMaxLength(10)
                .HasDefaultValue("pt-PT");

            // A BD antiga tem default true.
            // ValueGeneratedNever permite enviar false
            // explicitamente, conforme o Domain atual.
            entity.Property(s => s.ReceiveNotifications)
                .HasDefaultValue(true)
                .ValueGeneratedNever();

            entity.HasOne(s => s.User)
                .WithOne()
                .HasForeignKey<UserSettings>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CategoryType>(entity =>
        {
            entity.ToTable("CategoryType");

            MapEntityId(entity, "CategoryTypeId");

            // A propriedade Name corresponde
            // à coluna histórica TypeName.
            entity.Property(ct => ct.Name)
                .HasColumnName("TypeName")
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(ct => ct.Name)
                .IsUnique();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category");

            MapEntityId(entity, "CategoriesId");

            entity.Property(c => c.Name)
                .HasColumnName("CategoryName")
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.CategoryType)
                .WithMany()
                .HasForeignKey(c => c.CategoryTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable("Cities");

            MapEntityId(entity, "CityId");

            entity.Ignore(c => c.CityId);

            entity.Property(c => c.CityName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.DistrictName)
                .IsRequired()
                .HasMaxLength(100)
                .HasDefaultValue(string.Empty);
        });

        modelBuilder.Entity<RealEstateType>(entity =>
        {
            entity.ToTable("RealEstateType");

            MapEntityId(entity, "RealEstateTypeId");

            entity.Ignore(t => t.RealEstateTypeId);

            entity.Property(t => t.TypeName)
                .IsRequired()
                .HasMaxLength(100);
        });

        modelBuilder.Entity<RealEstate>(entity =>
        {
            entity.ToTable("RealEstate");

            MapEntityId(entity, "RealEstateId");

            entity.Ignore(r => r.RealEstateId);

            entity.Property(r => r.Title)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(r => r.ExternalReferenceId)
                .HasMaxLength(100);

            // Mantenho o default histórico da BD
            // até normalizarmos os estados existentes.
           entity.Property(r => r.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("Available");

            entity.Property(r => r.IsFeatured)
                .HasDefaultValue(false);

            // Configurei Address como Value Object.
            entity.OwnsOne(r => r.Address, address =>
            {
                address.Property(a => a.Street)
                    .HasColumnName("Address")
                    .IsRequired()
                    .HasMaxLength(100);

                address.Property(a => a.Number)
                    .HasColumnName("Address_Number")
                    .IsRequired()
                    .HasMaxLength(10);

                address.Property(a => a.City)
                    .HasColumnName("Address_City")
                    .IsRequired()
                    .HasMaxLength(50);

                address.Property(a => a.PostalCode)
                    .HasColumnName("PostalCode")
                    .IsRequired()
                    .HasMaxLength(20);

                address.Property(a => a.Country)
                    .HasColumnName("Address_Country")
                    .IsRequired()
                    .HasMaxLength(50);

                address.Property(a => a.Complement)
                    .HasColumnName("Address_Complement")
                    .IsRequired(false)
                    .HasMaxLength(50);
            });

            entity.Navigation(r => r.Address)
                .IsRequired();

            // Configurei Money como Value Object.
            entity.OwnsOne(r => r.Price, price =>
            {
                price.Property(p => p.Amount)
                    .HasColumnName("Price")
                    .HasColumnType("decimal(18,2)");

                price.Property(p => p.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(10)
                    .HasDefaultValue("EUR");
            });

            entity.Navigation(r => r.Price)
                .IsRequired();

            entity.HasOne(r => r.RealEstateType)
                .WithMany(t => t.RealEstates)
                .HasForeignKey(r => r.RealEstateTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Consultant)
                .WithMany()
                .HasForeignKey(r => r.ConsultantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.City)
                .WithMany(c => c.RealEstates)
                .HasForeignKey(r => r.CityId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RealEstateCategory>(entity =>
        {
            entity.ToTable("RealEstateCategories");

            // Esta associação possui chave composta.
            // Ignoro o Id herdado temporariamente.
            entity.Ignore(rc => rc.Id);

            entity.HasKey(rc => new
            {
                rc.RealEstateId,
                rc.CategoriesId
            });

            entity.HasOne(rc => rc.RealEstate)
                .WithMany(r => r.RealEstateCategories)
                .HasForeignKey(rc => rc.RealEstateId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rc => rc.Category)
                .WithMany()
                .HasForeignKey(rc => rc.CategoriesId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RealEstateMedia>(entity =>
        {
            entity.ToTable("RealEstateMedia");

            MapEntityId(entity, "MediaId");

            entity.Ignore(m => m.MediaId);

            entity.Property(m => m.MediaUrl)
                .IsRequired();

            entity.Property(m => m.MediaType)
                .HasMaxLength(50)
                .HasDefaultValue("image");

            entity.Property(m => m.IsMain)
                .HasDefaultValue(false);

            entity.HasOne(m => m.RealEstate)
                .WithMany()
                .HasForeignKey(m => m.RealEstateId)
                .OnDelete(DeleteBehavior.Cascade);
        });


    modelBuilder.Entity<LeadAssignmentHistory>(entity =>
    {
        entity.ToTable("LeadAssignmentHistories");

        MapEntityId(
            entity,
            "LeadAssignmentHistoryId"
        );

        // Propriedade de conveniência:
        // a chave real é herdada de Entity.
        entity.Ignore(h => h.LeadAssignmentHistoryId);

        entity.Property(h => h.LeadId)
            .IsRequired();

        entity.Property(h => h.PreviousConsultantId)
            .IsRequired(false);

        entity.Property(h => h.NewConsultantId)
            .IsRequired();

        entity.Property(h => h.AssignedByUserId)
            .IsRequired();

        entity.Property(h => h.AssignedAtUtc)
            .IsRequired();

        // Uma Lead pode ter várias atribuições
        // ao longo do tempo.
        //
        // Impedimos eliminações em cascata para
        // preservar o histórico comercial.

        entity.HasOne<Lead>()
            .WithMany()
            .HasForeignKey(h => h.LeadId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<Users>()
            .WithMany()
            .HasForeignKey(h => h.PreviousConsultantId)
            .OnDelete(DeleteBehavior.NoAction);

        entity.HasOne<Users>()
            .WithMany()
            .HasForeignKey(h => h.NewConsultantId)
            .OnDelete(DeleteBehavior.NoAction);

        entity.HasOne<Users>()
            .WithMany()
            .HasForeignKey(h => h.AssignedByUserId)
            .OnDelete(DeleteBehavior.NoAction);

        // Facilita a consulta cronológica
        // do histórico de cada Lead.

        entity.HasIndex(h => new
        {
            h.LeadId,
            h.AssignedAtUtc
        });

        entity.HasIndex(h => h.NewConsultantId);
    });


        modelBuilder.Entity<Lead>(entity =>
        {
            entity.ToTable("Leads");

            MapEntityId(entity, "InquiryId");

            entity.Ignore(l => l.LeadId);

            // Status é calculado a partir de StatusValue.
            entity.Ignore(l => l.Status);

            entity.Property(l => l.ClientName)
                .IsRequired()
                .HasMaxLength(255);

            // Preservo a coluna Status existente.
            entity.Property(l => l.StatusValue)
                .HasColumnName("Status")
                .HasMaxLength(50)
                .HasDefaultValue("Novo");

            entity.OwnsOne(l => l.Contact, contact =>
            {
                contact.Property(c => c.Email)
                    .HasColumnName("ClientEmail")
                    .IsRequired()
                    .HasMaxLength(255);

                contact.Property(c => c.PhoneNumber)
                    .HasColumnName("ClientPhone")
                    .HasMaxLength(50)
                    .IsRequired();
            });

            entity.Navigation(l => l.Contact)
                .IsRequired();

            entity.HasOne(l => l.RealEstate)
                .WithMany()
                .HasForeignKey(l => l.RealEstateId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Users>()
                .WithMany()
                .HasForeignKey(l => l.ConsultantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.ToTable("Favorites");

            MapEntityId(entity, "FavoritesId");

            entity.Ignore(f => f.FavoriteId);

            entity.HasIndex(f => new
            {
                f.UserId,
                f.RealEstateId
            }).IsUnique();

            entity.HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.RealEstate)
                .WithMany()
                .HasForeignKey(f => f.RealEstateId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.ToTable("Ratings");

            MapEntityId(entity, "RatingsId");

            entity.Ignore(r => r.RatingsId);

            entity.HasIndex(r => new
            {
                r.UserId,
                r.RealEstateId
            }).IsUnique();

            // Converto StarRating em inteiro para guardar
            // o valor na coluna RatingValue.
            entity.Property(r => r.RatingValue)
                .HasConversion(
                    value => value.Value,
                    value => StarRating.Create(value).Value!)
                .HasColumnName("RatingValue")
                .IsRequired();

            entity.HasOne(r => r.RealEstate)
                .WithMany()
                .HasForeignKey(r => r.RealEstateId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.ToTable("Comments");

            MapEntityId(entity, "CommentsId");

            entity.Ignore(c => c.CommentId);

            entity.HasOne(c => c.RealEstate)
                .WithMany()
                .HasForeignKey(c => c.RealEstateId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne<Comment>()
                .WithMany()
                .HasForeignKey(c => c.ParentCommentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Testimonials>(entity =>
        {
            entity.ToTable("Testimonials");

            MapEntityId(entity, "TestimonialId");

            entity.Ignore(t => t.TestimonialId);

            entity.Property(t => t.ClientName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(t => t.IsVisible)
                .HasDefaultValue(false);

            entity.HasOne(t => t.Consultant)
                .WithMany()
                .HasForeignKey(t => t.ConsultantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.ToTable("Posts");

            MapEntityId(entity, "PostId");

            entity.Ignore(p => p.PostId);

            entity.Property(p => p.Title)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(p => p.Slug)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(p => p.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Draft");

            entity.Property(p => p.IsPublished)
                .HasDefaultValue(false);

            entity.Property(p => p.ViewCount)
                .HasDefaultValue(0);

            entity.Property(p => p.Summary)
                .HasMaxLength(500);            

            // Preservo por enquanto os índices globais
            // que já existem no modelo anterior.
            entity.HasIndex(p => p.Title)
                .IsUnique();

            entity.HasIndex(p => p.Slug)
                .IsUnique();

            entity.HasOne(p => p.Author)
                .WithMany()
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne<Category>()
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });


        modelBuilder.Entity<PropertyVisit>(entity =>
        {
            // Nome da tabela no SQL Server.
            entity.ToTable("PropertyVisits");

            // A entidade herda Id de Entity.
            // Mantemos o mesmo padrão de mapeamento
            // utilizado nas restantes entidades.
            MapEntityId(entity, "PropertyVisitId");

            // PropertyVisitId é apenas um alias de Id.
            // Não deve originar outra coluna.
            entity.Ignore(v => v.PropertyVisitId);

            // Imóvel associado ao pedido.
            entity.Property(v => v.RealEstateId)
                .IsRequired();

            // Utilizador que solicita a visita.
            entity.Property(v => v.UserId)
                .IsRequired();

            // Data pretendida para a visita.
            entity.Property(v => v.PreferredDate)
                .IsRequired()
                .HasColumnType("datetime2");

            // Estado inicial: Pending.
            entity.Property(v => v.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Pending");

            // Data de criação do pedido.
            entity.Property(v => v.CreatedAt)
                .IsRequired()
                .HasColumnType("datetime2");

            // Um imóvel pode ter várias solicitações.
            entity.HasOne<RealEstate>()
                .WithMany()
                .HasForeignKey(v => v.RealEstateId)
                .OnDelete(DeleteBehavior.Restrict);

            // Um utilizador pode solicitar várias visitas.
            entity.HasOne<Users>()
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Facilita a pesquisa de visitas
            // de um determinado imóvel.
            entity.HasIndex(v => v.RealEstateId);

            // Facilita a pesquisa de visitas
            // de um determinado utilizador.
            entity.HasIndex(v => v.UserId);

            // Facilita a consulta dos pedidos pendentes.
            entity.HasIndex(v => new
            {
                v.Status,
                v.PreferredDate
            });
        });


        modelBuilder.Entity<PropertyEvaluations>(entity =>
        {
            entity.ToTable("PropertyEvaluations");

            MapEntityId(entity, "EvaluationId");

            entity.Ignore(e => e.EvaluationId);

            // Status é um Value Object calculado.
            entity.Ignore(e => e.Status);

            entity.Property(e => e.ClientContact)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.ClientName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.PropertyType)
                .HasMaxLength(100);

            entity.Property(e => e.Typology)
                .HasMaxLength(50);

            entity.Property(e => e.Condition)
                .HasMaxLength(100);

            entity.Property(e => e.Area)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.StatusValue)
                .HasColumnName("Status")
                .HasMaxLength(50)
                .HasDefaultValue("Pending");

            entity.HasOne(e => e.Consultant)
                .WithMany()
                .HasForeignKey(e => e.ConsultantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Requester)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // ============================================
        // NOTIFICATIONS
        // ============================================

        modelBuilder.Entity<Notification>(entity =>
        {
            // Nome da tabela.
            entity.ToTable("Notifications");

            // Configuro a chave primária herdada
            // de Entity, seguindo o padrão existente.
            MapEntityId(entity, "NotificationId");

            // NotificationId é apenas um alias de Id.
            // Não deverá originar uma segunda coluna.
            entity.Ignore(n => n.NotificationId);

            // IsRead é calculado a partir de ReadAtUtc.
            entity.Ignore(n => n.IsRead);

            // Identificador do utilizador destinatário.
            entity.Property(n => n.RecipientUserId)
                .IsRequired();

            // Título apresentado no Dashboard.
            entity.Property(n => n.Title)
                .IsRequired()
                .HasMaxLength(150);

            // Mensagem apresentada na notificação.
            entity.Property(n => n.Message)
                .IsRequired()
                .HasMaxLength(1000);

            // Tipo de acontecimento.
            entity.Property(n => n.Type)
                .HasConversion<int>()
                .IsRequired();

            // Identificador da entidade relacionada.
            // Pode representar uma avaliação,
            // visita, lead ou perfil DISC.
            entity.Property(n => n.RelatedEntityId)
                .IsRequired(false);

            // Data de criação em UTC.
            entity.Property(n => n.CreatedAtUtc)
                .IsRequired()
                .HasColumnType("datetime2");

            // Data de leitura opcional.
            entity.Property(n => n.ReadAtUtc)
                .IsRequired(false)
                .HasColumnType("datetime2");

            // Relação com o utilizador destinatário.
            // Restrict impede a eliminação automática
            // das notificações quando um utilizador
            // é eliminado fisicamente.
            entity.HasOne<Users>()
                .WithMany()
                .HasForeignKey(n => n.RecipientUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Índice para consultar notificações
            // não lidas de um utilizador.
            entity.HasIndex(n => new
            {
                n.RecipientUserId,
                n.ReadAtUtc
            });

            // Índice para consultar o histórico
            // das notificações por data.
            entity.HasIndex(n => new
            {
                n.RecipientUserId,
                n.CreatedAtUtc
            });
        });

        modelBuilder.Entity<AboutMe>(entity =>
        {
            entity.ToTable("AboutMe");

            MapEntityId(entity, "AboutMeId");

            entity.HasIndex(a => a.UserId)
                .IsUnique();

            // Preservo os nomes criados pela migração
            // FixForeignKeys.
            entity.Property(a => a.LinkedInUrl)
                .HasColumnName("SocialURL_LinkedIn");

            entity.Property(a => a.InstagramUrl)
                .HasColumnName("SocialURL_Instagram");

            entity.Property(a => a.XUrl)
                .HasColumnName("SocialURL_X");

            entity.Property(a => a.FacebookUrl)
                .HasColumnName("SocialURL_Facebook");

            entity.HasOne(a => a.User)
                .WithOne()
                .HasForeignKey<AboutMe>(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    /// <summary>
    /// Criei este método privado para configurar
    /// a chave primária das entidades que herdam
    /// da classe base Entity.
    ///
    /// Utilizo sempre Id como identidade do Domain,
    /// mas preservo os nomes históricos das colunas.
    ///
    /// Desta forma, evito repetir a configuração
    /// da chave primária em cada entidade.
    /// </summary>
    private static void MapEntityId<TEntity>(
        EntityTypeBuilder<TEntity> entity,
        string columnName)
        where TEntity : Entity
    {
        entity.HasKey(e => e.Id);

        entity.Property(e => e.Id)
            .HasColumnName(columnName)
            .ValueGeneratedOnAdd();
    }
}

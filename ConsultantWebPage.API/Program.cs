using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using ConsultantWebPage.API.Middleware;
using ConsultantWebPage.Application;
using ConsultantWebPage.Application.Common.Website;
using ConsultantWebPage.Infrastructure;
using ConsultantWebPage.Infrastructure.Auth;
using ConsultantWebPage.Infrastructure.Persistence.Seeding;
using ConsultantWebPage.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

// ======================================================
// 1. CONFIGURAÇÃO INICIAL
// ======================================================

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<WebsiteOwnerSettings>(
    builder.Configuration.GetSection("Website"));

// Registo dos serviços da camada Application.
builder.Services.AddApplication();

// Registo dos serviços da camada Infrastructure.
// Inclui DbContext, UnitOfWork, repositórios e segurança.
builder.Services.AddInfrastructure(builder.Configuration);

// Permite aceder ao utilizador autenticado
// através do contexto HTTP.
builder.Services.AddHttpContextAccessor();


// ======================================================
// 2. CONFIGURAÇÃO JWT
// ======================================================

JwtSettings jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "A configuração JwtSettings não foi encontrada.");

jwtSettings.Validate();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                // Valida o emissor do token.
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                // Valida a aplicação destinatária.
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,

                // Verifica a validade temporal.
                ValidateLifetime = true,

                // Valida a assinatura.
                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            jwtSettings.SecurityKey)),

                // Identifica o utilizador e o perfil.
                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role,

                // Tolerância de cinco minutos.
                ClockSkew = TimeSpan.FromMinutes(5)
            };
    });

builder.Services.AddAuthorization();


// ======================================================
// 3. CONFIGURAÇÃO CORS
// ======================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


// ======================================================
// 4. CONTROLLERS E SERIALIZAÇÃO JSON
// ======================================================

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Proteção temporária contra ciclos.
        //
        // Quando todos os Controllers devolverem
        // apenas DTOs, poderemos remover isto.
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });


// ======================================================
// 5. SWAGGER / OPENAPI
// ======================================================

builder.Services.AddEndpointsApiExplorer();

const string SecuritySchemeId = "Bearer";

builder.Services.AddSwaggerGen(options =>
{
    // Autenticação JWT no Swagger.
    options.AddSecurityDefinition(
        SecuritySchemeId,
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description =
                "Introduz o token JWT para autenticação."
        });

    // Aplica o esquema de segurança
    // aos endpoints documentados.
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [
                new OpenApiSecuritySchemeReference(
                    SecuritySchemeId,
                    document)
            ] = new List<string>()
        });
});


// ======================================================
// 6. CONSTRUIR A APLICAÇÃO
// ======================================================

var app = builder.Build();


// ======================================================
// 7. INICIALIZAÇÃO DA BASE DE DADOS
//    APENAS EM DESENVOLVIMENTO
// ======================================================

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    // ==============================================
    // 7.1. IDENTIFICAR BASE DE DADOS
    // ==============================================

    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    Console.WriteLine(
        $"[DEV] Base de dados utilizada: " +
        $"{db.Database.GetDbConnection().Database}");

    // ==============================================
    // 7.2. SEED DOS DADOS DE REFERÊNCIA
    // ==============================================

    if (app.Configuration.GetValue<bool>(
        "DatabaseSeeding:Enabled"))
    {
        var databaseSeeder = scope.ServiceProvider
            .GetRequiredService<DatabaseSeeder>();

        await databaseSeeder.SeedAsync();

        Console.WriteLine(
            "[SEED] Dados de referência inicializados.");
    }

    // ==============================================
    // 7.3. SEED DO ADMINISTRADOR INICIAL
    // ==============================================

    if (app.Configuration.GetValue<bool>(
        "DevelopmentAdmin:Enabled"))
    {
        var adminSeeder = scope.ServiceProvider
            .GetRequiredService<DevelopmentAdminSeeder>();

        await adminSeeder.SeedAsync();

        Console.WriteLine(
            "[SEED] Inicialização do administrador concluída.");
    }
}


// ======================================================
// 8. TRATAMENTO GLOBAL DE EXCEÇÕES
// ======================================================

app.UseMiddleware<ExceptionHandlingMiddleware>();


// ======================================================
// 9. SWAGGER EM DESENVOLVIMENTO
// ======================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// ======================================================
// 10. PIPELINE HTTP
// ======================================================

// Redirecionamento para HTTPS.
app.UseHttpsRedirection();

// Política CORS.
app.UseCors("FrontendPolicy");

// Autenticação JWT.
app.UseAuthentication();

// Autorização por perfis/permissões.
app.UseAuthorization();

// Mapeamento dos Controllers.
app.MapControllers();


// ======================================================
// 11. INICIAR A API
// ======================================================

app.Run();
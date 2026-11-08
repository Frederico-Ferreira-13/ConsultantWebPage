using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using ConsultantWebPage.Application;
using ConsultantWebPage.Infrastructure;
using ConsultantWebPage.Infrastructure.Auth;
using ConsultantWebPage.API.Middleware;
using ConsultantWebPage.Infrastructure.Persistence.Seeding;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHttpContextAccessor();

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
                // Confirmo que o token foi emitido
                // pela entidade esperada.
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                // Confirmo que o token se destina
                // à nossa aplicação.
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,

                // Confirmo a validade temporal.
                ValidateLifetime = true,

                // Confirmo a assinatura do token.
                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            jwtSettings.SecurityKey)),

                // Identifico o utilizador e o seu perfil
                // através dos claims criados no TokenService.
                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role,

                // Mantenho a tolerância atual
                // de cinco minutos.
                ClockSkew = TimeSpan.FromMinutes(5)
            };
    });

builder.Services.AddAuthorization();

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

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Mantenho temporariamente esta proteção
        // enquanto existem Controllers que ainda
        // devolvem entidades do Domain.
        //
        // Quando todos utilizarem DTOs,
        // poderemos eliminar esta configuração.
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });


// ======================================================
// 7. SWAGGER / OPENAPI
// ======================================================

// Permito a documentação dos endpoints.
builder.Services.AddEndpointsApiExplorer();

const string SecuritySchemeId = "Bearer";

builder.Services.AddSwaggerGen(options =>
{
    // Defino o esquema de autenticação JWT
    // utilizado nos pedidos do Swagger.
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

    // Associo o esquema de segurança
    // à documentação dos endpoints.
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
// 8. BUILD
// ======================================================

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<
            ConsultantWebPage.Infrastructure.Repositories.ApplicationDbContext>();

    Console.WriteLine(
        $"[DEBUG] Base de dados utilizada: {db.Database.GetDbConnection().Database}");
}

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("DatabaseSeeding:Enabled"))
{
    using var scope = app.Services.CreateScope();

    var seeder = scope.ServiceProvider
        .GetRequiredService<DatabaseSeeder>();

    await seeder.SeedAsync();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();


// ======================================================
// 9. MIDDLEWARE
// ======================================================

// Disponibilizo Swagger apenas em desenvolvimento.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redireciono pedidos HTTP para HTTPS.
app.UseHttpsRedirection();

// Aplico a política CORS antes da autenticação.
app.UseCors("FrontendPolicy");

// Verifico a identidade do utilizador.
app.UseAuthentication();

// Aplico as regras de autorização.
app.UseAuthorization();

// Disponibilizo os endpoints dos Controllers.
app.MapControllers();


// ======================================================
// 10. START APPLICATION
// ======================================================

app.Run();

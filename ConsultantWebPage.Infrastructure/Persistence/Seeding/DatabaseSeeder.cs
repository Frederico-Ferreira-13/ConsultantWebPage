using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Persistence.Seeding;

/// <summary>
/// Inicializa os dados de referência necessários
/// para o funcionamento da aplicação.
///
/// Utilizo os métodos Create das entidades para
/// respeitar as regras de negócio do Domain.
///
/// O processo é idempotente: evita inserir novamente
/// os dados que já existem.
/// </summary>

public sealed class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;

    public DatabaseSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        string databaseName = 
            _context.Database.GetDbConnection().Database;

        if (!string.Equals(
            databaseName,
            "ConsultantWebPage",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "O seeding está autorizado apenas na base " +
                "ConsultantWebPage.");
        }

        if (!await _context.Database.CanConnectAsync(
            cancellationToken))
        {
            throw new InvalidOperationException(
                "Não foi possível ligar à base de dados");    
        }
        
        await SeedRolesAsync(cancellationToken);
        await SeedRealEstateTypesAsync(cancellationToken);
        await SeedCategoriesAsync(cancellationToken);
        await SeedCitiesAsync(cancellationToken);
    }

    private async Task SeedRolesAsync(
        CancellationToken cancellationToken)
    {
        foreach (string roleName in AppRoles.All)
        {
            // A entidade UsersRole normaliza o nome
            // para maiúsculas durante a criação.
            string normalizedRoleName =
                roleName.Trim().ToUpperInvariant();

            // Verifico se o perfil já existe.
            bool exists = await _context
                .Set<UsersRole>()
                .AnyAsync(
                    x => x.RoleName == normalizedRoleName,
                    cancellationToken);

            if (exists)
                continue;

            // Respeito as validações do Domain.
            var result = UsersRole.Create(roleName);

            if (!result.IsSuccessful)
            {
                throw new InvalidOperationException(
                    $"Não foi possível criar o perfil '{roleName}'.");
            }

            _context.Set<UsersRole>().Add(result.Value!);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedRealEstateTypesAsync(
        CancellationToken cancellationToken)
    {
        string[] typeNames =
        [
            "Apartamento",
            "Moradia",
            "Terreno",
            "Loja",
            "Escritório",
            "Armazém",
            "Garagem",
            "Prédio"
        ];

        foreach (string typeName in typeNames)
        {
            bool exists = await _context
                .Set<RealEstateType>()
                .AnyAsync(
                    x => x.TypeName == typeName,
                    cancellationToken);

            if (exists)
                continue;

            var result = RealEstateType.Create(typeName);

            if (!result.IsSuccessful)
            {
                throw new InvalidOperationException(
                    $"Não foi possível criar o tipo '{typeName}'.");
            }

            _context.Set<RealEstateType>().Add(result.Value!);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

     private async Task SeedCategoriesAsync(
        CancellationToken cancellationToken)
    {
        var initialCategories =
            new Dictionary<string, string[]>
            {
                ["Características"] =
                [
                    "Varanda",
                    "Terraço",
                    "Jardim",
                    "Piscina",
                    "Garagem",
                    "Elevador"
                ],

                ["Comodidades"] =
                [
                    "Ar condicionado",
                    "Aquecimento central",
                    "Painéis solares",
                    "Lareira",
                    "Arrecadação"
                ]
            };

        foreach (var group in initialCategories)
        {
            CategoryType? categoryType =
                await _context.Set<CategoryType>()
                    .FirstOrDefaultAsync(
                        x => x.Name == group.Key,
                        cancellationToken);

            if (categoryType is null)
            {
                var typeResult =
                    CategoryType.Create(group.Key);

                if (!typeResult.IsSuccessful)
                {
                    throw new InvalidOperationException(
                        $"Não foi possível criar '{group.Key}'.");
                }

                categoryType = typeResult.Value;

                _context.Set<CategoryType>().Add(categoryType!);

                // Precisamos do ID gerado pelo SQL Server.
                await _context.SaveChangesAsync(
                    cancellationToken);
            }

            foreach (string categoryName in group.Value)
            {
                bool exists = await _context
                    .Set<Category>()
                    .AnyAsync(
                        x => x.Name == categoryName &&
                             x.CategoryTypeId == categoryType!.Id &&
                             x.ParentCategoryId == null,
                        cancellationToken);

                if (exists)
                    continue;

                var categoryResult = Category.Create(
                    categoryName,
                    categoryType!.Id);

                if (!categoryResult.IsSuccessful)
                {
                    throw new InvalidOperationException(
                        $"Não foi possível criar '{categoryName}'.");
                }

                _context.Set<Category>().Add(
                    categoryResult.Value!);
            }

            await _context.SaveChangesAsync(
                cancellationToken);
        }
    }

    private async Task SeedCitiesAsync(
        CancellationToken cancellationToken)
    {
        // Cidades iniciais para desenvolvimento.
        // Podemos ampliar esta lista posteriormente.
        var initialCities = new (string Name, string District)[]
        {
            ("Almada", "Setúbal"),
            ("Seixal", "Setúbal"),
            ("Setúbal", "Setúbal"),
            ("Lisboa", "Lisboa"),
            ("Sintra", "Lisboa"),
            ("Cascais", "Lisboa"),
            ("Oeiras", "Lisboa"),
            ("Amadora", "Lisboa"),
            ("Odivelas", "Lisboa"),
            ("Loures", "Lisboa")
        };

        foreach (var (name, district) in initialCities)
        {
            // Evito duplicar a mesma cidade no distrito.
            bool exists = await _context
                .Set<City>()
                .AnyAsync(
                    city => city.CityName == name &&
                            city.DistrictName == district,
                    cancellationToken);

            if (exists)
                continue;

            // Crio a cidade utilizando o Domain.
            var result = City.Create(name, district);

            if (!result.IsSuccessful)
            {
                throw new InvalidOperationException(
                    $"Não foi possível criar a cidade '{name}'.");
            }

            _context.Set<City>().Add(result.Value!);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}

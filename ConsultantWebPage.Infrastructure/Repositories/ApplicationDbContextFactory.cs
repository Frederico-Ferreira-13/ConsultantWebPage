
using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei esta classe para permitir que as ferramentas
/// do Entity Framework Core criem uma instância
/// do ApplicationDbContext durante o desenvolvimento.
///
/// Utilizo esta factory para operações como
/// consultar o modelo e gerir migrações.
///
/// Carrego as configurações a partir do projeto API,
/// incluindo os User Secrets em ambiente Development.
///
/// Mantenho a configuração do SQL Server,
/// que é o provider atualmente utilizado.
/// </summary>
public class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    private const string UserSecretsId =
        "02f7e285-24cf-483d-9c59-cb1cc60ec3d3";

    /// <summary>
    /// Criei este método para construir
    /// o ApplicationDbContext em design-time.
    ///
    /// Primeiro localizo a pasta da API.
    /// Depois carrego os ficheiros de configuração
    /// e os segredos do ambiente de desenvolvimento.
    ///
    /// Valido a connection string antes
    /// de configurar o Entity Framework Core.
    /// </summary>
    public ApplicationDbContext CreateDbContext(
        string[] args)
    {
        // Identifico a pasta do projeto API.
        string apiDirectory = FindApiDirectory();

        // Identifico o ambiente utilizado.
        // Por defeito, utilizo Development.
        string environment =
            Environment.GetEnvironmentVariable(
                "ASPNETCORE_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable(
                "DOTNET_ENVIRONMENT")
            ?? "Development";

        // Carrego as configurações da API.
        var configurationBuilder = new ConfigurationBuilder()
            .SetBasePath(apiDirectory)
            .AddJsonFile(
                "appsettings.json",
                optional: false)
            .AddJsonFile(
                $"appsettings.{environment}.json",
                optional: true);

        // Em desenvolvimento, carrego os User Secrets.
        if (environment.Equals(
            "Development",
            StringComparison.OrdinalIgnoreCase))
        {
            // Corrigi a chamada para utilizar
            // a sobrecarga que recebe uma string.
            configurationBuilder.AddUserSecrets(
                UserSecretsId);
        }

        IConfiguration configuration =
            configurationBuilder.Build();

        // Obtenho a connection string da API.
        string? connectionString =
            configuration.GetConnectionString(
                "DefaultConnection");

        // Verifico se foi configurada corretamente.
        if (string.IsNullOrWhiteSpace(connectionString)
            || connectionString.Equals(
                "CONFIGURAR_NOS_USER_SECRETS",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "A connection string 'DefaultConnection' " +
                "não está configurada. " +
                "Verifica as configurações da API " +
                "e os User Secrets.");
        }

        // Configuro o SQL Server.
        var optionsBuilder =
            new DbContextOptionsBuilder<ApplicationDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        // Devolvo o contexto configurado.
        return new ApplicationDbContext(
            optionsBuilder.Options);
    }

    /// <summary>
    /// Criei este método para localizar
    /// a pasta do projeto ConsultantWebPage.API.
    ///
    /// Procuro na pasta atual
    /// e nas respetivas pastas superiores.
    /// </summary>
    private static string FindApiDirectory()
    {
        DirectoryInfo? currentDirectory =
            new DirectoryInfo(
                Directory.GetCurrentDirectory());

        while (currentDirectory is not null)
        {
            // Verifico se estou dentro da pasta API.
            if (currentDirectory.Name.Equals(
                "ConsultantWebPage.API",
                StringComparison.OrdinalIgnoreCase))
            {
                string appSettingsPath = Path.Combine(
                    currentDirectory.FullName,
                    "appsettings.json");

                if (File.Exists(appSettingsPath))
                {
                    return currentDirectory.FullName;
                }
            }

            // Procuro a API como subpasta.
            string apiDirectory = Path.Combine(
                currentDirectory.FullName,
                "ConsultantWebPage.API");

            string configurationPath = Path.Combine(
                apiDirectory,
                "appsettings.json");

            if (File.Exists(configurationPath))
            {
                return apiDirectory;
            }

            // Subo um nível na estrutura de pastas.
            currentDirectory = currentDirectory.Parent;
        }

        throw new DirectoryNotFoundException(
            "Não foi possível localizar a pasta " +
            "'ConsultantWebPage.API'. " +
            "Executa o comando a partir da pasta " +
            "da solução ou de um dos projetos.");
    }
}

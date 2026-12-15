using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.Common.Services;
using ConsultantWebPage.Application.Common.Website;

namespace ConsultantWebPage.Application;

/// <summary>
/// Criei esta classe para centralizar
/// o registo das dependências da camada Application.
///
/// Registo os Commands, Queries, Handlers
/// e serviços que pertencem a esta camada.
///
/// Desta forma, evito colocar todos
/// os registos diretamente no Program.cs da API.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Defini este método de extensão para
    /// registar os serviços da Application.
    ///
    /// Utilizo AddScoped para criar instâncias
    /// por âmbito de execução, compatíveis
    /// com a utilização de DbContext e UnitOfWork.
    /// </summary>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // ==========================================
        // UTILIZADOR AUTENTICADO
        // ==========================================

        services.TryAddScoped<
            ICurrentUserService,
            CurrentUserService>();

        // ==========================================
        // PROPRIETÁRIO DO WEBSITE
        // ==========================================

        services.TryAddScoped<
            IWebsiteOwnerResolver,
            WebsiteOwnerResolver>();

        // ==========================================
        // COMMANDS E QUERIES
        // ==========================================

        RegisterHandlers(services);

        return services;
    }

    private static void RegisterHandlers(
        IServiceCollection services)
    {
        // Defino os contratos genéricos
        // que quero identificar.
        var handlerInterfaces = new HashSet<Type>
        {
            typeof(ICommandHandler<,>),
            typeof(IQueryHandler<,>)
        };

        // Obtenho todos os tipos da assembly
        // onde se encontra a Application.
        var assembly = typeof(DependencyInjection).Assembly;

        var registrations = assembly
            .GetTypes()

            // Ignoro interfaces, classes abstratas
            // e tipos genéricos ainda não fechados.
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                !type.ContainsGenericParameters)

            // Procuro as interfaces implementadas
            // por cada classe concreta.
            .SelectMany(implementationType =>
                implementationType.GetInterfaces()

                    // Aceito apenas os contratos
                    // de Command e Query.
                    .Where(serviceType =>
                        serviceType.IsGenericType &&
                        handlerInterfaces.Contains(
                            serviceType.GetGenericTypeDefinition()))

                    // Associo o contrato
                    // à respetiva implementação.
                    .Select(serviceType => new
                    {
                        ServiceType = serviceType,
                        ImplementationType = implementationType
                    }))

            .ToList();

        // Confirmo que não existem dois handlers
        // diferentes para o mesmo contrato.
        var duplicate = registrations
            .GroupBy(registration =>
                registration.ServiceType)
            .FirstOrDefault(group =>
                group.Select(registration =>
                    registration.ImplementationType)
                    .Distinct()
                    .Count() > 1);

        if (duplicate is not null)
        {
            string implementations = string.Join(
                ", ",
                duplicate.Select(registration =>
                    registration.ImplementationType.Name));

            throw new InvalidOperationException(
                $"Foram encontrados vários handlers " +
                $"para o contrato {duplicate.Key.Name}: " +
                $"{implementations}.");
        }

        // Registo cada handler com Scoped.
        foreach (var registration in registrations)
        {
            services.TryAddScoped(
                registration.ServiceType,
                registration.ImplementationType);
        }
    }
}

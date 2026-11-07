using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ConsultantWebPage.Application.DTOs;
using ConsultantWebPage.Application.interfaces;

namespace ConsultantWebPage.Application.Services;

/// <summary>
/// Criei este serviço para coordenar
/// a importação de imóveis a partir de URLs.
///
/// Utilizo os providers disponíveis
/// para identificar a origem do anúncio
/// e obter os respetivos dados.
///
/// Mantenho a lógica de seleção
/// independente da API e da Infrastructure.
/// </summary>
public sealed class PropertyImportService : IPropertyImportService
{
    private readonly IReadOnlyList<IPropertyImportProvider> _providers;

    public PropertyImportService(
        IEnumerable<IPropertyImportProvider> providers)
    {
        ArgumentNullException.ThrowIfNull(providers);

        _providers = providers.ToList();
    }

    /// <summary>
    /// Defini este método para selecionar
    /// o provider adequado ao URL recebido.
///
/// Se nenhum provider especializado
/// reconhecer o URL, utilizo o provider
/// Mock/Demo para testes.
///
/// Os dados demonstrativos devem ser
/// identificados claramente como fictícios.
/// </summary>
    public async Task<ImportedPropertyData> ImportFromUrlAsync(
        string url)
    {
        string normalizedUrl = url?.Trim() ?? string.Empty;

        if (!Uri.TryCreate(
                normalizedUrl,
                UriKind.Absolute,
                out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps)
        {
            return new ImportedPropertyData
            {
                Success = false,
                SourceUrl = normalizedUrl,
                Warnings =
                {
                    "É necessário indicar um URL HTTPS válido."
                }
            };
        }

        var provider = _providers.FirstOrDefault(
            p => p.CanHandle(normalizedUrl));

        // Fallback demonstrativo utilizado
        // enquanto não existem integrações reais.
        provider ??= _providers.FirstOrDefault(
            p => p.ProviderName == "Mock/Demo");

        if (provider is null)
        {
            return new ImportedPropertyData
            {
                Success = false,
                SourceUrl = normalizedUrl,
                Warnings =
                {
                    "Nenhum provider está disponível " +
                    "para importar este anúncio."
                }
            };
        }

        return await provider.ImportFromUrlAsync(
            normalizedUrl);
    }
}

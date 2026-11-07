using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.DTOs;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Application.UseCases.RealEstate.Queries.ImportFromUrl;

/// <summary>
/// Criei este handler para coordenar
/// a consulta de dados de imóveis externos.
///
/// Valido o URL e delego a importação
/// ao IPropertyImportService.
///
/// Devolvo os dados importados
/// sem criar qualquer imóvel
/// na base de dados.
/// </summary>
public sealed class ImportFromUrlQueryHandler
    : IQueryHandler<
        ImportFromUrlQuery,
        Result<ImportedPropertyData>>
{
    private readonly IPropertyImportService _importService;

    public ImportFromUrlQueryHandler(
        IPropertyImportService importService)
    {
        _importService = importService
            ?? throw new ArgumentNullException(
                nameof(importService));
    }

    public async Task<Result<ImportedPropertyData>> HandleAsync(
        ImportFromUrlQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(query.Url))
        {
            return Result<ImportedPropertyData>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O URL do anúncio é obrigatório."));
        }

        if (!Uri.TryCreate(
                query.Url.Trim(),
                UriKind.Absolute,
                out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps)
        {
            return Result<ImportedPropertyData>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O URL indicado é inválido."));
        }

        var importedData =
            await _importService.ImportFromUrlAsync(
                query.Url.Trim());

        if (!importedData.Success)
        {
            string message = importedData.Warnings.Any()
                ? string.Join(" ", importedData.Warnings)
                : "Não foi possível importar o anúncio.";

            return Result<ImportedPropertyData>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    message));
        }

        return Result<ImportedPropertyData>.Success(
            importedData);
    }
}

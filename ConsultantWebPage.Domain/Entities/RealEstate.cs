using System;
using System.Collections.Generic;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os imóveis
/// registados na plataforma imobiliária.
///
/// O objetivo é guardar as informações necessárias
/// para identificar, apresentar e comercializar imóveis.
///
/// Cada imóvel pertence a um consultor, possui um tipo,
/// uma localização e um preço.
///
/// Utilizo os Value Objects Money e Address para
/// garantir a consistência dos valores monetários
/// e das moradas.
///
/// Centralizei as validações para proteger
/// os dados durante a criação e atualização.
/// </summary>
public class RealEstate : Entity
{
    private const int MaxTitleLength = 255;
    private const int MaxExternalReferenceLength = 100;

    private const string AvailableStatus = "Available";
    private const string InactiveStatus = "Inactive";
    private const string LegacyAvailableStatus = "Disponível";

    public int RealEstateId => Id;

    public int RealEstateTypeId { get; private set; }

    public int ConsultantId { get; private set; }

    public int CityId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public string? ThumbnailUrl { get; private set; }

    public string? ExternalSourceUrl { get; private set; }

    public string? ExternalReferenceId { get; private set; }

    public Money Price { get; private set; } = null!;

    public Address Address { get; private set; } = null!;

    public string Status { get; private set; } = AvailableStatus;

    public bool IsFeatured { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime LastCheckDate { get; private set; }

    public virtual RealEstateType? RealEstateType { get; private set; }

    public virtual Users? Consultant { get; private set; }

    public virtual City? City { get; private set; }

    /// <summary>
    /// Contém as associações entre o imóvel
    /// e as categorias que lhe foram atribuídas.
    ///
    /// Mantive ICollection nesta fase para preservar
    /// a compatibilidade com o mapeamento existente.
    /// </summary>
    public virtual ICollection<RealEstateCategory> RealEstateCategories
    {
        get;
        private set;
    } = new List<RealEstateCategory>();

    private RealEstate()
    {
    }

    private RealEstate(int realEstateTypeId, int consultantId, int cityId, string title,
        string? description, string? thumbnailUrl, string? externalSourceUrl, string? externalReferenceId,
        Money price, Address address, string status, bool isFeatured)
    {
        RealEstateTypeId = realEstateTypeId;
        ConsultantId = consultantId;
        CityId = cityId;

        Title = title;
        Description = description;
        ThumbnailUrl = thumbnailUrl;
        ExternalSourceUrl = externalSourceUrl;
        ExternalReferenceId = externalReferenceId;

        Price = price;
        Address = address;

        Status = status;
        IsFeatured = isFeatured;

        DateTime now = DateTime.UtcNow;

        CreatedAt = now;
        LastCheckDate = now;
    }

    public static Result<RealEstate> Create(int realEstateTypeId, int consultantId,
        int cityId, string? title, string? description, string? thumbnailUrl, string? externalSourceUrl,
        string? externalReferenceId, Money? price, Address? address, string? status, bool isFeatured)
    {
        // Normalizo os textos recebidos.
        string normalizedTitle =
            title?.Trim() ?? string.Empty;

        string? normalizedDescription =
            NormalizeOptionalText(description);

        string? normalizedThumbnail =
            NormalizeOptionalText(thumbnailUrl);

        string? normalizedExternalSource =
            NormalizeOptionalText(externalSourceUrl);

        string? normalizedExternalReference =
            NormalizeOptionalText(externalReferenceId);

        string? normalizedStatus =
            NormalizeStatus(status);

        // Verifico as regras de negócio locais.
        Error? error = Validate(
            realEstateTypeId,
            consultantId,
            cityId,
            normalizedTitle,
            normalizedExternalReference,
            price,
            address,
            status
        );

        if (error is not null)
        {
            return Result<RealEstate>.Failure(error.Value);
        }

        // Crio o imóvel apenas depois
        // de validar os dados recebidos.
        var realEstate = new RealEstate(
            realEstateTypeId,
            consultantId,
            cityId,
            normalizedTitle,
            normalizedDescription,
            normalizedThumbnail,
            normalizedExternalSource,
            normalizedExternalReference,
            price!,
            address!,
            normalizedStatus!,
            isFeatured
        );

        return Result<RealEstate>.Success(realEstate);
    }

    public Result Update(int realEstateTypeId, int consultantId, int cityId, string? title,
        string? description, string? thumbnailUrl, string? externalSourceUrl, string? externalReferenceId, Money? price,
        Address? address, string? status, bool isFeatured)
    {
        string normalizedTitle =
            title?.Trim() ?? string.Empty;

        string? normalizedDescription =
            NormalizeOptionalText(description);

        string? normalizedThumbnail =
            NormalizeOptionalText(thumbnailUrl);

        string? normalizedExternalSource =
            NormalizeOptionalText(externalSourceUrl);

        string? normalizedExternalReference =
            NormalizeOptionalText(externalReferenceId);

        string? normalizedStatus =
            NormalizeStatus(status);

        // Valido antes de modificar a entidade.
        Error? error = Validate(
            realEstateTypeId,
            consultantId,
            cityId,
            normalizedTitle,
            normalizedExternalReference,
            price,
            address,
            status
        );

        if (error is not null)
        {
            return Result.Failure(error.Value);
        }

        // Atualizo os dados após a validação.
        RealEstateTypeId = realEstateTypeId;
        ConsultantId = consultantId;
        CityId = cityId;

        Title = normalizedTitle;
        Description = normalizedDescription;
        ThumbnailUrl = normalizedThumbnail;
        ExternalSourceUrl = normalizedExternalSource;
        ExternalReferenceId = normalizedExternalReference;

        Price = price!;
        Address = address!;

        Status = normalizedStatus!;
        IsFeatured = isFeatured;

        LastCheckDate = DateTime.UtcNow;

        return Result.Success();
    }

    public Result ChangeStatus(bool isActive)
    {
        string newStatus = isActive
            ? AvailableStatus
            : InactiveStatus;

        if (Status == newStatus)
        {
            return Result.Success(
                "O imóvel já possui o estado pretendido.");
        }

        Status = newStatus;
        LastCheckDate = DateTime.UtcNow;

        return Result.Success(
            "Estado do imóvel atualizado com sucesso.");
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static string? NormalizeStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        string normalized = status.Trim();

        if (normalized.Equals(
                AvailableStatus,
                StringComparison.OrdinalIgnoreCase) ||
            normalized.Equals(
                LegacyAvailableStatus,
                StringComparison.OrdinalIgnoreCase))
        {
            return AvailableStatus;
        }

        if (normalized.Equals(
            InactiveStatus,
            StringComparison.OrdinalIgnoreCase))
        {
            return InactiveStatus;
        }

        return null;
    }

    private static Error? Validate(int realEstateTypeId, int consultantId, int cityId, string title,
        string? externalReferenceId, Money? price, Address? address, string? status)
    {
        // Verifico o identificador do tipo de imóvel.
        if (realEstateTypeId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O tipo de imóvel é inválido."
            );
        }

        // Verifico o identificador do consultor.
        if (consultantId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do consultor é inválido."
            );
        }

        // Verifico o identificador da cidade.
        if (cityId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador da cidade é inválido."
            );
        }

        // Valido o título do imóvel.
        if (string.IsNullOrWhiteSpace(title))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O título do imóvel é obrigatório."
            );
        }

        if (title.Length > MaxTitleLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O título não pode exceder {MaxTitleLength} caracteres."
            );
        }

        // O imóvel deve possuir um preço positivo.
        if (price is null || price.Amount <= 0m)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O preço do imóvel deve ser superior a zero."
            );
        }

        // A morada deve ter sido criada e validada
        // através de Address.Create().
        if (address is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "A morada do imóvel é obrigatória."
            );
        }

        // Verifico o comprimento da referência externa,
        // quando foi indicada.
        if (externalReferenceId is not null &&
            externalReferenceId.Length > MaxExternalReferenceLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"A referência externa não pode exceder {MaxExternalReferenceLength} caracteres."
            );
        }

        // Verifico se foi indicado um estado.
        if (string.IsNullOrWhiteSpace(status))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O estado do imóvel é obrigatório."
            );
        }

        // Não permito guardar estados desconhecidos.
        if (NormalizeStatus(status) is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O estado do imóvel deve ser Available ou Inactive."
            );
        }

        return null;
    }

    public bool GetIsActive()
    {
        return Status.Equals(
                   AvailableStatus,
                   StringComparison.OrdinalIgnoreCase) ||
               Status.Equals(
                   LegacyAvailableStatus,
                   StringComparison.OrdinalIgnoreCase);
    }
}

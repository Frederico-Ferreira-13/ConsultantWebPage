using System.Collections.Generic;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar as cidades
/// utilizadas na localização dos imóveis.
///
/// O objetivo é organizar as cidades e os respetivos
/// distritos, permitindo associar os imóveis
/// a uma localização geográfica.
///
/// A identidade da cidade é herdada de Entity.
/// Centralizei as validações para garantir que
/// os dados são válidos na criação e atualização.
/// </summary>
public class City : Entity
{
    private const int MaxCityNameLength = 100;
    private const int MaxDistrictNameLength = 100;

    public int CityId => Id;

    public string CityName { get; private set; } = string.Empty;

    public string DistrictName { get; private set; } = string.Empty;

    public virtual ICollection<RealEstate> RealEstates
    {
        get;
        private set;
    } = new List<RealEstate>();

    private City() { }

    private City(string name, string districtName)
    {
        CityName = name;
        DistrictName = districtName;
    }

    public static Result<City> Create(string name, string districtName)
    {
        string normalizedName =
            name?.Trim() ?? string.Empty;

        string normalizedDistrict =
            districtName?.Trim() ?? string.Empty;

        Error? validationError = Validate(
            normalizedName,
            normalizedDistrict
        );

        if (validationError is not null)
        {
            return Result<City>.Failure(
                validationError.Value
            );
        }

        var city = new City(
            normalizedName,
            normalizedDistrict
        );

        return Result<City>.Success(city);
    }

    public Result Update(string name, string districtName)
    {
        string normalizedName =
            name?.Trim() ?? string.Empty;

        string normalizedDistrict =
            districtName?.Trim() ?? string.Empty;

        Error? validationError = Validate(
            normalizedName,
            normalizedDistrict
        );

        if (validationError is not null)
        {
            return Result.Failure(
                validationError.Value
            );
        }

        CityName = normalizedName;
        DistrictName = normalizedDistrict;

        return Result.Success();
    }

    private static Error? Validate(string name, string districtName)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome da cidade é obrigatório."
            );
        }

        if (name.Length > MaxCityNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome da cidade não pode exceder {MaxCityNameLength} caracteres."
            );
        }

        if (string.IsNullOrWhiteSpace(districtName))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome do distrito é obrigatório."
            );
        }

        if (districtName.Length > MaxDistrictNameLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome do distrito não pode exceder {MaxDistrictNameLength} caracteres."
            );
        }

        return null;
    }
}


using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities.ValueObjects;

/// <summary>
/// Criei este Value Object para representar uma morada
/// completa dentro do domínio imobiliário.
///
/// O objetivo é garantir que os dados de uma morada
/// são válidos e consistentes desde a sua criação.
///
/// Uma morada não possui identidade própria, sendo
/// comparada através dos valores das suas propriedades.
///
/// Sempre que necessitar de alterar uma morada,
/// crio uma nova instância em vez de modificar a existente.
/// </summary>
public sealed class Address : ValueObject
{
    private const int MaxStreetLength = 100;
    private const int MaxNumberLength = 10;
    private const int MaxCityLength = 50;
    private const int MaxPostalCodeLength = 20;
    private const int MaxCountryLength = 50;
    private const int MaxComplementLength = 50;

    private static readonly Regex PortugalPostalCodeRegex = new(
        @"^[0-9]{4}-[0-9]{3}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant
    );

    public string Street { get; }
    public string Number { get; }
    public string City { get; }
    public string PostalCode { get; }
    public string Country { get; }
    public string? Complement { get; }

    /// <summary>
    /// Mantive este construtor privado para permitir
    /// a materialização através do Entity Framework Core.
    ///
    /// A criação normal de moradas deve utilizar
    /// exclusivamente o método Create.
    /// </summary>
    private Address()
    {
        Street = null!;
        Number = null!;
        City = null!;
        PostalCode = null!;
        Country = null!;
    }

    /// <summary>
    /// Criei este construtor para inicializar uma morada
    /// depois de todos os seus valores serem validados.
    /// </summary>
    private Address(
        string street,
        string number,
        string city,
        string postalCode,
        string country,
        string? complement)
    {
        Street = street;
        Number = number;
        City = city;
        PostalCode = postalCode;
        Country = country;
        Complement = complement;
    }

    /// <summary>
    /// Criei este método para centralizar a criação
    /// e validação de todas as moradas.
    ///
    /// Antes de construir o objeto, normalizo os valores
    /// e verifico se respeitam as regras definidas.
    ///
    /// Se existir algum problema, devolvo um Result
    /// de falha em vez de criar uma morada inválida.
    /// </summary>
    public static Result<Address> Create(
        string? street,
        string? number,
        string? city,
        string? postalCode,
        string? country,
        string? complement = null)
    {
        string normalizedStreet = street?.Trim() ?? string.Empty;
        string normalizedNumber = number?.Trim() ?? string.Empty;
        string normalizedCity = city?.Trim() ?? string.Empty;
        string normalizedPostalCode = postalCode?.Trim() ?? string.Empty;
        string normalizedCountry = country?.Trim() ?? string.Empty;

        string? normalizedComplement =
            string.IsNullOrWhiteSpace(complement)
                ? null
                : complement.Trim();

        if (string.IsNullOrWhiteSpace(normalizedStreet))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O nome da rua é obrigatório."
            );
        }

        if (normalizedStreet.Length > MaxStreetLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O nome da rua não pode exceder {MaxStreetLength} caracteres."
            );
        }

        if (string.IsNullOrWhiteSpace(normalizedNumber))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O número de porta é obrigatório."
            );
        }

        if (normalizedNumber.Length > MaxNumberLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O número de porta não pode exceder {MaxNumberLength} caracteres."
            );
        }

        if (string.IsNullOrWhiteSpace(normalizedCity))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "A cidade é obrigatória."
            );
        }

        if (normalizedCity.Length > MaxCityLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"A cidade não pode exceder {MaxCityLength} caracteres."
            );
        }

        if (string.IsNullOrWhiteSpace(normalizedCountry))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O país é obrigatório."
            );
        }

        if (normalizedCountry.Length > MaxCountryLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O país não pode exceder {MaxCountryLength} caracteres."
            );
        }

        if (normalizedCountry.Equals(
            "PT",
            StringComparison.OrdinalIgnoreCase))
        {
            normalizedCountry = "Portugal";
        }

        if (string.IsNullOrWhiteSpace(normalizedPostalCode))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O código postal é obrigatório."
            );
        }

        if (normalizedPostalCode.Length > MaxPostalCodeLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O código postal não pode exceder {MaxPostalCodeLength} caracteres."
            );
        }

        if (IsPortugal(normalizedCountry) &&
            !PortugalPostalCodeRegex.IsMatch(normalizedPostalCode))
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O código postal português deve ter o formato 0000-000."
            );
        }

        if (normalizedComplement is not null &&
            normalizedComplement.Length > MaxComplementLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O complemento não pode exceder {MaxComplementLength} caracteres."
            );
        }

        var address = new Address(
            normalizedStreet,
            normalizedNumber,
            normalizedCity,
            normalizedPostalCode,
            normalizedCountry,
            normalizedComplement
        );

        return Result<Address>.Success(address);
    }

    /// <summary>
    /// Criei este método para identificar moradas portuguesas,
    /// permitindo aplicar regras específicas do país.
    /// </summary>
    private static bool IsPortugal(string country)
    {
        return country.Equals(
            "Portugal",
            StringComparison.OrdinalIgnoreCase
        );
    }

    /// <summary>
    /// Criei este método para obter uma nova morada
    /// com um complemento diferente.
    ///
    /// A morada original permanece inalterada.
    ///
    /// Reutilizo o método Create para garantir
    /// que o novo complemento também é validado.
    /// </summary>
    public Result<Address> WithComplement(string? newComplement)
    {
        return Create(
            Street,
            Number,
            City,
            PostalCode,
            Country,
            newComplement
        );
    }

    /// <summary>
    /// Criei este método para obter uma nova morada
    /// com outro número de porta e complemento.
    ///
    /// A alteração passa novamente pelas validações,
    /// impedindo a criação de valores inválidos.
    /// </summary>
    public Result<Address> ChangeNumberAndComplement(
        string? newNumber,
        string? newComplement)
    {
        return Create(
            Street,
            newNumber,
            City,
            PostalCode,
            Country,
            newComplement
        );
    }

    /// <summary>
    /// Defini os componentes utilizados para comparar
    /// duas moradas através dos seus valores.
    ///
    /// Utilizo ToUpperInvariant para evitar diferenças
    /// relacionadas com maiúsculas, minúsculas
    /// e a cultura de execução da aplicação.
    /// </summary>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street.ToUpperInvariant();
        yield return Number.ToUpperInvariant();
        yield return City.ToUpperInvariant();
        yield return PostalCode.ToUpperInvariant();
        yield return Country.ToUpperInvariant();
        yield return Complement?.ToUpperInvariant();
    }

    /// <summary>
    /// Criei este método para apresentar a morada
    /// completa num formato legível.
    /// </summary>
    public override string ToString()
    {
        string complementPart =
            string.IsNullOrWhiteSpace(Complement)
                ? string.Empty
                : $" ({Complement})";

        return $"{Street}, {Number}{complementPart}, " +
               $"{PostalCode} {City}, {Country}";
    }
}

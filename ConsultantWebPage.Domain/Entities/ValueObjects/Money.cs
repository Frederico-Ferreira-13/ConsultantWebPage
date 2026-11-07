using System;
using System.Collections.Generic;
using System.Linq;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities.ValueObjects;

/// <summary>
/// Criei este Value Object para representar valores
/// monetários utilizados no domínio imobiliário.
///
/// O objetivo é garantir que os montantes possuem
/// uma moeda válida e respeitam as regras de negócio.
///
/// Utilizo decimal para evitar os problemas de precisão
/// associados aos tipos float e double.
///
/// Como é um Value Object, os seus valores são imutáveis.
/// As operações aritméticas criam sempre uma nova instância.
/// </summary>
public class Money : ValueObject
{
    private const int DecimalPlaces = 2;

    public decimal Amount { get; }
    public string Currency { get; }

    private Money()
    {
        Amount = 0m;
        Currency = "EUR";
    }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Result<Money> Create(decimal amount, string currency = "EUR")
    {
        if (amount < 0m)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A quantia não pode ser negativa."
            );
        }

        string normalizedCurrency =
            currency?.Trim().ToUpperInvariant()
            ?? string.Empty;

        bool invalidCurrency =
            normalizedCurrency.Length != 3 ||
            normalizedCurrency.Any(character =>
                character < 'A' || character > 'Z');

        if (invalidCurrency)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "A moeda deve conter três letras, como EUR."
            );
        }

        decimal normalizedAmount = Math.Round(
            amount,
            DecimalPlaces,
            MidpointRounding.AwayFromZero
        );

        return Result<Money>.Success(
            new Money(normalizedAmount, normalizedCurrency)
        );
    }

    /// <summary>
    /// Criei este método para obter um valor monetário
    /// igual a zero na moeda indicada.
    ///
    /// Reutilizo a validação de Create para impedir
    /// a criação de moedas com formatos inválidos.
    ///
    /// Mantenho o retorno Money por compatibilidade.
    /// Uma moeda inválida nesta chamada é tratada
    /// como um argumento incorreto do programador.
    /// </summary>
    public static Money Zero(string currency = "EUR")
    {
        var result = Create(0m, currency);

        if (result.IsFailure)
        {
            throw new ArgumentException(
                result.Error.Message,
                nameof(currency)
            );
        }

        return result.Value!;
    }

    /// <summary>
    /// Criei este método para somar dois valores
    /// monetários pertencentes à mesma moeda.
    ///
    /// Não permito operações entre moedas diferentes,
    /// porque seria necessária uma taxa de câmbio.
    ///
    /// A soma produz sempre uma nova instância.
    /// </summary>
    public Result<Money> Add(Money? other)
    {
        if (other is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "É necessário indicar o valor a adicionar."
            );
        }

        if (!Currency.Equals(
            other.Currency,
            StringComparison.OrdinalIgnoreCase))
        {
            return Error.Validation(
                ErrorCodes.Business.InvalidOperation,
                "Não é possível somar valores de moedas diferentes."
            );
        }

        try
        {
            decimal total = Amount + other.Amount;

            return Create(total, Currency);
        }
        catch (OverflowException)
        {
            return Error.Validation(
                ErrorCodes.Business.InvalidOperation,
                "O resultado da soma excede os limites permitidos."
            );
        }
    }

    /// <summary>
    /// Criei este método para subtrair dois valores
    /// monetários da mesma moeda.
    ///
    /// Não permito que a subtração produza
    /// um montante negativo.
    /// </summary>
    public Result<Money> Subtract(Money? other)
    {
        if (other is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "É necessário indicar o valor a subtrair."
            );
        }

        if (!Currency.Equals(
            other.Currency,
            StringComparison.OrdinalIgnoreCase))
        {
            return Error.Validation(
                ErrorCodes.Business.InvalidOperation,
                "Não é possível subtrair valores de moedas diferentes."
            );
        }

        if (other.Amount > Amount)
        {
            return Error.Validation(
                ErrorCodes.Business.RuleViolation,
                "O resultado da subtração não pode ser negativo."
            );
        }

        decimal result = Amount - other.Amount;

        return Create(result, Currency);
    }

    /// <summary>
    /// Criei este método para multiplicar um montante
    /// por um fator numérico.
    ///
    /// Pode ser utilizado em cálculos de proporções,
    /// percentagens ou outros valores derivados.
    ///
    /// Não permito fatores negativos nesta fase.
    /// </summary>
    public Result<Money> Multiply(decimal factor)
    {
        if (factor < 0m)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O fator de multiplicação não pode ser negativo."
            );
        }

        try
        {
            decimal result = Amount * factor;

            return Create(result, Currency);
        }
        catch (OverflowException)
        {
            return Error.Validation(
                ErrorCodes.Business.InvalidOperation,
                "O resultado da multiplicação excede os limites permitidos."
            );
        }
    }

    /// <summary>
    /// Criei este método para dividir um valor monetário
    /// por um divisor positivo.
    ///
    /// Não permito divisões por zero nem por valores
    /// negativos.
    ///
    /// Reutilizo Create para garantir que o resultado
    /// respeita a precisão monetária definida.
    /// </summary>
    public Result<Money> Divide(decimal divisor)
    {
        if (divisor <= 0m)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O divisor deve ser superior a zero."
            );
        }

        try
        {
            decimal result = Amount / divisor;

            return Create(result, Currency);
        }
        catch (OverflowException)
        {
            return Error.Validation(
                ErrorCodes.Business.InvalidOperation,
                "O resultado da divisão excede os limites permitidos."
            );
        }
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString()
    {
        return $"{Amount:N2} {Currency}";
    }
}

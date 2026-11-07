using System;
using System.Text.RegularExpressions;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities.ValueObjects;

/// <summary>
/// Criei este Value Object para representar os dados
/// de contacto utilizados no domínio da aplicação.
///
/// O objetivo é garantir que o email e o número de
/// telefone possuem formatos válidos e consistentes.
///
/// Como é um Value Object, não possui identidade própria
/// e os seus valores não devem ser alterados diretamente.
///
/// Sempre que precisar de outros dados de contacto,
/// deverá ser criada uma nova instância.
/// </summary>
public class ContactInfo : ValueObject
{
    private const int MaxPhoneInputLength = 40;
    private const int MaxEmailLength = 255;

    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant
    );

    private static readonly Regex PhoneCharactersRegex = new(
        @"^\+?[0-9\s().-]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant
    );

    private static readonly Regex InternationalPhoneRegex = new(
        @"^\+[1-9][0-9]{6,14}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant
    );

    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }

    // Construtor privado para o EF e para o Factory Method
    private ContactInfo()
    {
        Email = null!;
        PhoneNumber = null!;
    }

    private ContactInfo(string email, string phoneNumber)
    {
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public static Result<ContactInfo> Create(string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O email é obrigatório."
            );
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O telefone é obrigatório."
            );
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();

        if (normalizedEmail.Length > MaxEmailLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                $"O email não pode exceder {MaxEmailLength} caracteres."
            );
        }

        if (!EmailRegex.IsMatch(normalizedEmail))
        {
            return Error.Validation(
                ErrorCodes.Input.EmailFormat,
                "O formato do email é inválido."
            );
        }

        string phoneInput = phoneNumber.Trim();

        if (phoneInput.Length > MaxPhoneInputLength)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O número de telefone é demasiado longo."
            );
        }

        if (!PhoneCharactersRegex.IsMatch(phoneInput))
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O número de telefone contém caracteres inválidos."
            );
        }

        string? normalizedPhone = NormalizePhoneNumber(phoneInput);

        if (normalizedPhone is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "Introduz um telefone português de 9 dígitos " +
                "ou um número internacional com indicativo."
            );
        }

        return Result<ContactInfo>.Success(
            new ContactInfo(normalizedEmail, normalizedPhone)
        );
    }

    private static string? NormalizePhoneNumber(string phone)
    {
        // Removo apenas os separadores permitidos.
        string normalized = Regex.Replace(
            phone,
            @"[\s().-]",
            string.Empty
        );

        // Converto prefixos internacionais 00 em +.
        if (normalized.StartsWith("00", StringComparison.Ordinal))
        {
            normalized = "+" + normalized[2..];
        }
        else if (!normalized.StartsWith("+", StringComparison.Ordinal))
        {
            if (normalized.Length == 9)
            {
                // Número nacional português.
                normalized = "+351" + normalized;
            }
            else if (
                normalized.Length == 12 &&
                normalized.StartsWith("351", StringComparison.Ordinal)
            )
            {
                // Número português com indicativo,
                // mas sem o sinal +.
                normalized = "+" + normalized;
            }
            else
            {
                return null;
            }
        }

        // Confirmo a estrutura internacional.
        if (!InternationalPhoneRegex.IsMatch(normalized))
        {
            return null;
        }

        return normalized;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Email;
        yield return PhoneNumber;
    }
}

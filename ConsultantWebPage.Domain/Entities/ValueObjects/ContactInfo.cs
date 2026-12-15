
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities.ValueObjects;

/// <summary>
/// Representa e valida os contactos de uma pessoa.
/// O email é obrigatório e o telefone é opcional.
/// Quando fornecido, o telefone é normalizado.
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

    public string? PhoneNumber { get; private set; }

    private ContactInfo()
    {
        Email = null!;
    }

    private ContactInfo(
        string email,
        string? phoneNumber)
    {
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public static Result<ContactInfo> Create(
        string email,
        string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Error.Validation(
                ErrorCodes.Input.Missing,
                "O email é obrigatório."
            );
        }

        string normalizedEmail =
            email.Trim().ToLowerInvariant();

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

        // A ausência de telefone é válida.
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return Result<ContactInfo>.Success(
                new ContactInfo(normalizedEmail, null)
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

        string? normalizedPhone =
            NormalizePhoneNumber(phoneInput);

        if (normalizedPhone is null)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "Introduz um telefone português de 9 dígitos " +
                "ou um número internacional com indicativo."
            );
        }

        return Result<ContactInfo>.Success(
            new ContactInfo(
                normalizedEmail,
                normalizedPhone
            )
        );
    }

    private static string? NormalizePhoneNumber(
        string phone)
    {
        string normalized = Regex.Replace(
            phone,
            @"[\s().-]",
            string.Empty
        );

        if (normalized.StartsWith(
            "00",
            StringComparison.Ordinal))
        {
            normalized = "+" + normalized[2..];
        }
        else if (!normalized.StartsWith(
            "+",
            StringComparison.Ordinal))
        {
            if (normalized.Length == 9)
            {
                normalized = "+351" + normalized;
            }
            else if (
                normalized.Length == 12 &&
                normalized.StartsWith(
                    "351",
                    StringComparison.Ordinal))
            {
                normalized = "+" + normalized;
            }
            else
            {
                return null;
            }
        }

        if (!InternationalPhoneRegex.IsMatch(normalized))
        {
            return null;
        }

        return normalized;
    }

    protected override IEnumerable<object?>
        GetEqualityComponents()
    {
        yield return Email;
        yield return PhoneNumber;
    }
}
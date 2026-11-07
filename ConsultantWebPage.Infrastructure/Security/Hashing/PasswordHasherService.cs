using System;
using ConsultantWebPage.Application.DTOs;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Infrastructure.Security.Hashing;

public class PasswordHasherService : IPasswordHasherService
{
    private const int WorkFactor = 12;

    public string GenerateSalt()
    {
        return BCrypt.Net.BCrypt.GenerateSalt(WorkFactor);
    }

    public Result<HashResult> HashPassword(
        string password,
        string salt)
    {
        // Verifico se a password foi preenchida.
        if (string.IsNullOrWhiteSpace(password))
        {
            return Result<HashResult>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "A password é obrigatória."
                )
            );
        }

        // Verifico se o salt foi fornecido.
        if (string.IsNullOrWhiteSpace(salt))
        {
            return Result<HashResult>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O salt é obrigatório."
                )
            );
        }

        try
        {
            // Gero o hash utilizando BCrypt.
            string hashedPassword =
                BCrypt.Net.BCrypt.HashPassword(
                    password,
                    salt);

            // Crio o resultado com o hash
            // e o salt utilizado.
            var hashResult = new HashResult(
                hashedPassword,
                salt);

            return Result<HashResult>.Success(
                hashResult);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Devolvo um erro de validação
            // quando o salt não tem um formato válido.
            return Result<HashResult>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O salt fornecido é inválido."
                )
            );
        }
        catch (Exception)
        {
            // Não exponho detalhes internos
            // da exceção na resposta.
            return Result<HashResult>.Failure(
                Error.InternalServerError(
                    ErrorCodes.Server.Error,
                    "Não foi possível gerar " +
                    "o hash da password."
                )
            );
        }
    }

     public bool VerifyPassword(
        string storedHash,
        string passwordToVerify)
    {
        // Verifico se os valores foram fornecidos.
        if (string.IsNullOrEmpty(storedHash) ||
            string.IsNullOrEmpty(passwordToVerify))
        {
            return false;
        }

        try
        {
            // Comparo a password recebida
            // com o hash guardado.
            return BCrypt.Net.BCrypt.Verify(
                passwordToVerify,
                storedHash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // O hash guardado possui
            // um formato BCrypt inválido.
            return false;
        }
        catch (ArgumentException)
        {
            // Não considero válido
            // um argumento rejeitado pelo BCrypt.
            return false;
        }
    }
}

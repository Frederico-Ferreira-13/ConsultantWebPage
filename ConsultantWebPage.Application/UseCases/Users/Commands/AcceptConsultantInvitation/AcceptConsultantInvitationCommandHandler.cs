using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;
using UserEntity = ConsultantWebPage.Domain.Entities.Users;

namespace ConsultantWebPage.Application.UseCases.Users.Commands.AcceptConsultantInvitation;

/// <summary>
/// Permite a um consultor aceitar um convite válido
/// e criar a sua conta na plataforma.
///
/// A criação da conta e a aceitação do convite
/// são efetuadas na mesma transação.
/// </summary>
public sealed class AcceptConsultantInvitationCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<AcceptConsultantInvitationCommand, Result>
{
    private readonly IPasswordHasherService _passwordHasher;

    public AcceptConsultantInvitationCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasherService passwordHasher)
        : base(unitOfWork)
    {
        _passwordHasher = passwordHasher
            ?? throw new ArgumentNullException(
                nameof(passwordHasher));
    }

    public async Task<Result> HandleAsync(
        AcceptConsultantInvitationCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. VALIDAR TOKEN
        // ==========================================

        string token = command.Token?.Trim()
            ?? string.Empty;

        // Os tokens gerados pelo nosso sistema
        // são representados por 64 caracteres HEX.
        if (token.Length != 64 ||
            !IsHexadecimal(token))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O convite é inválido."
                )
            );
        }

        // ==========================================
        // 2. VALIDAR PALAVRA-PASSE
        // ==========================================

        if (string.IsNullOrWhiteSpace(command.Password) ||
            command.Password.Length < 8)
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "A palavra-passe deve ter pelo menos 8 caracteres."
                )
            );
        }

        // ==========================================
        // 3. CALCULAR HASH DO TOKEN
        // ==========================================

        string normalizedToken =
            token.ToUpperInvariant();

        byte[] tokenHashBytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(normalizedToken)
        );

        string tokenHash =
            Convert.ToHexString(tokenHashBytes);

        // ==========================================
        // 4. CONSULTAR CONVITE
        // ==========================================

        var invitationResult =
            await _unitOfWork.ConsultantInvitations
                .GetByTokenHashAsync(
                    tokenHash,
                    cancellationToken
                );

        // Não revelamos se um token existe.
        if (!invitationResult.IsSuccessful)
        {
            return InvalidInvitation();
        }

        var invitation = invitationResult.Value!;

        DateTime nowUtc = DateTime.UtcNow;

        if (!invitation.IsPending(nowUtc))
        {
            return InvalidInvitation();
        }

        // ==========================================
        // 5. VERIFICAR CONTA EXISTENTE
        // ==========================================

        var emailExistsResult =
            await _unitOfWork.Users.ExistsByEmailAsync(
                invitation.Email
            );

        if (!emailExistsResult.IsSuccessful)
        {
            return Result.Failure(
                emailExistsResult.Error
            );
        }

        if (emailExistsResult.Value)
        {
            return Result.Failure(
                Error.Conflict(
                    ErrorCodes.Business.InvalidOperation,
                    "Já existe uma conta associada a este email."
                )
            );
        }

        // ==========================================
        // 6. VALIDAR NOME DE UTILIZADOR
        // ==========================================

        string userName =
            command.UserName?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userName))
        {
            return Result.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome de utilizador é obrigatório."
                )
            );
        }

        var userNameResult =
            await _unitOfWork.Users.GetByUserNameAsync(
                userName
            );

        if (userNameResult.IsSuccessful)
        {
            return Result.Failure(
                Error.Conflict(
                    ErrorCodes.Business.InvalidOperation,
                    "O nome de utilizador já está em utilização."
                )
            );
        }

        // Segue o padrão do registo de clientes:
        // NotFound significa que o username está livre.
        // Qualquer outro erro deve ser propagado.
        if (userNameResult.Error.Code !=
            ErrorCodes.User.NotFound)
        {
            return Result.Failure(
                userNameResult.Error
            );
        }

        // ==========================================
        // 7. OBTER PERFIL CONSULTANT
        // ==========================================

        // Nunca recebemos o RoleId do Frontend.
        var roleResult =
            await _unitOfWork.UsersRole.GetByNameAsync(
                AppRoles.Consultant
            );

        if (!roleResult.IsSuccessful)
        {
            return Result.Failure(
                roleResult.Error
            );
        }

        int consultantRoleId =
            roleResult.Value!.UsersRoleId;

        // ==========================================
        // 8. CRIAR CONTACTINFO
        // ==========================================

        var contactResult = ContactInfo.Create(
            invitation.Email,
            invitation.PhoneNumber
        );

        if (!contactResult.IsSuccessful)
        {
            return Result.Failure(
                contactResult.Error
            );
        }

        // ==========================================
        // 9. CRIAR CONTA DO CONSULTOR
        // ==========================================

        var userResult = UserEntity.Create(
            invitation.FullName,
            userName,
            contactResult.Value!,
            consultantRoleId
        );

        if (!userResult.IsSuccessful)
        {
            return Result.Failure(
                userResult.Error
            );
        }

        var user = userResult.Value!;

        // ==========================================
        // 10. GERAR HASH DA PALAVRA-PASSE
        // ==========================================

        string salt = _passwordHasher.GenerateSalt();

        var hashResult = _passwordHasher.HashPassword(
            command.Password,
            salt
        );

        if (!hashResult.IsSuccessful)
        {
            return Result.Failure(
                hashResult.Error
            );
        }

        var passwordResult = user.SetPassword(
            hashResult.Value!.Hash,
            salt
        );

        if (!passwordResult.IsSuccessful)
        {
            return Result.Failure(
                passwordResult.Error
            );
        }

        // Como o consultor aceitou o convite,
        // a conta pode ficar aprovada.
        var approveResult = user.Approve();

        if (!approveResult.IsSuccessful)
        {
            return Result.Failure(
                approveResult.Error
            );
        }

        // ==========================================
        // 11. TRANSAÇÃO ATÓMICA
        // ==========================================

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // ----------------------------------
                // 11.1. ADICIONAR UTILIZADOR
                // ----------------------------------

                var addUserResult =
                    await _unitOfWork.Users.AddAsync(
                        user
                    );

                if (!addUserResult.IsSuccessful)
                {
                    return Result.Failure(
                        addUserResult.Error
                    );
                }

                // ----------------------------------
                // 11.2. OBTER ID GERADO PELO SQL SERVER
                // ----------------------------------

                // Guardamos dentro da transação ativa,
                // sem a confirmar.
                await _unitOfWork.SaveChangesAsync(
                    cancellationToken
                );

                int userId = user.UserId;

                if (userId <= 0)
                {
                    return Result.Failure(
                        Error.Validation(
                            ErrorCodes.Input.Invalid,
                            "Não foi possível gerar o identificador do consultor."
                        )
                    );
                }

                // ----------------------------------
                // 11.3. ACEITAR CONVITE ATOMICAMENTE
                // ----------------------------------

                bool accepted =
                    await _unitOfWork.ConsultantInvitations
                        .TryAcceptAsync(
                            invitation.InvitationId,
                            userId,
                            DateTime.UtcNow,
                            cancellationToken
                        );

                if (!accepted)
                {
                    // O TransactionalHandlerBase deverá
                    // reverter a transação quando recebe
                    // um Result.Failure.
                    return InvalidInvitation();
                }

                // ----------------------------------
                // 11.4. RESULTADO
                // ----------------------------------

                return Result.Success(
                    "Conta de consultor criada com sucesso."
                );
            },
            "Não foi possível aceitar o convite."
        );
    }

    private static Result InvalidInvitation()
    {
        return Result.Failure(
            Error.Conflict(
                ErrorCodes.Business.InvalidOperation,
                "O convite é inválido, expirou ou já foi utilizado."
            )
        );
    }

    private static bool IsHexadecimal(string value)
    {
        foreach (char character in value)
        {
            bool valid =
                character >= '0' && character <= '9' ||
                character >= 'a' && character <= 'f' ||
                character >= 'A' && character <= 'F';

            if (!valid)
            {
                return false;
            }
        }

        return true;
    }
}
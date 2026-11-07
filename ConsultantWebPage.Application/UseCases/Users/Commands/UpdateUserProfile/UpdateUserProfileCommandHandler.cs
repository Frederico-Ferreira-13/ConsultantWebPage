using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Users.Common;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Users.Commands.UpdateUserProfile;

/// <summary>
/// Criei este handler para permitir que um utilizador
/// atualize os seus próprios dados.
///
/// Utilizo a identidade autenticada e os métodos
/// da entidade Users para modificar o perfil.
/// </summary>
public sealed class UpdateUserProfileCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdateUserProfileCommand, Result>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdateUserProfileCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService;
    }

    public async Task<Result> HandleAsync(
        UpdateUserProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        var actorResult = await UserAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
            return Result.Failure(actorResult.Error);

        int userId = actorResult.Value!.UserId;

        var userResult = await _unitOfWork.Users.GetByIdAsync(userId);

        if (!userResult.IsSuccessful)
            return Result.Failure(userResult.Error);

        var user = userResult.Value!;

        // Valido os contactos no Value Object.
        var contactResult = ContactInfo.Create(
            command.Email,
            command.PhoneNumber);

        if (!contactResult.IsSuccessful)
            return Result.Failure(contactResult.Error);

        // Verifico duplicados apenas quando o valor muda.
        if (!string.Equals(
            user.Contact.Email,
            contactResult.Value!.Email,
            StringComparison.OrdinalIgnoreCase))
        {
            var emailResult = await _unitOfWork.Users
                .ExistsByEmailAsync(contactResult.Value.Email);

            if (!emailResult.IsSuccessful)
                return Result.Failure(emailResult.Error);

            if (emailResult.Value)
            {
                return Result.Failure(
                    Error.Conflict(
                        ErrorCodes.Common.AlreadyExists,
                        "Este email já pertence a outra conta."));
            }
        }

        if (!string.Equals(
            user.UserName,
            command.UserName?.Trim(),
            StringComparison.Ordinal))
        {
            if (string.IsNullOrWhiteSpace(command.UserName))
            {
                return Result.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Missing,
                        "O nome de utilizador é obrigatório."));
            }

            var usernameResult = await _unitOfWork.Users
                .GetByUserNameAsync(command.UserName);

            if (usernameResult.IsSuccessful &&
                usernameResult.Value!.UserId != userId)
            {
                return Result.Failure(
                    Error.Conflict(
                        ErrorCodes.Common.AlreadyExists,
                        "Este nome de utilizador já existe."));
            }

            if (!usernameResult.IsSuccessful &&
                usernameResult.Error.Type != ErrorType.NotFound)
            {
                return Result.Failure(usernameResult.Error);
            }
        }

        return await ExecuteInTransactionAsync(
            () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                Result result = user.UpdateFullName(command.FullName);
                if (!result.IsSuccessful)
                    return Task.FromResult(result);

                result = user.UpdateUserName(command.UserName);
                if (!result.IsSuccessful)
                    return Task.FromResult(result);

                result = user.UpdateContact(contactResult.Value);
                if (!result.IsSuccessful)
                    return Task.FromResult(result);

                result = user.UpdateProfilePicture(command.ProfilePicture);
                if (!result.IsSuccessful)
                    return Task.FromResult(result);

                result = user.UpdateSocialLinks(
                    command.FacebookUrl,
                    command.InstagramUrl,
                    command.XUrl);

                if (!result.IsSuccessful)
                    return Task.FromResult(result);

                return Task.FromResult(
                    Result.Success("Perfil atualizado com sucesso."));
            },
            "Erro ao atualizar o perfil.");
    }
}

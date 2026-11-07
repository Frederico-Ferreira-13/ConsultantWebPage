using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.interfaces;
using ConsultantWebPage.Application.UseCases.Users.DTOs;
using ConsultantWebPage.Application.UseCases.Users.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities.ValueObjects;
using ConsultantWebPage.Domain.Interfaces;
using UserEntity = ConsultantWebPage.Domain.Entities.Users;

namespace ConsultantWebPage.Application.UseCases.Users.Commands.RegisterUser;

/// <summary>
/// Criei este handler para registar novas contas
/// de consultores imobiliários.
///
/// Valido os contactos, verifico duplicados,
/// produzo o hash da password e crio a entidade
/// através da factory do Domain.
///
/// Não atribuo privilégios administrativos
/// através do formulário público.
/// </summary>
public sealed class RegisterUserCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<RegisterUserCommand, Result<UserResponseDto>>
{
    private readonly IPasswordHasherService _passwordHasher;

    public RegisterUserCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasherService passwordHasher)
        : base(unitOfWork)
    {
        _passwordHasher = passwordHasher
            ?? throw new ArgumentNullException(nameof(passwordHasher));
    }

    public async Task<Result<UserResponseDto>> HandleAsync(
        RegisterUserCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(command.Password) ||
            command.Password.Length < 8)
        {
            return Result<UserResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.PasswordShort,
                    "A password deve ter pelo menos 8 caracteres."));
        }

        var contactResult = ContactInfo.Create(
            command.Email,
            command.PhoneNumber);

        if (!contactResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(contactResult.Error);

        // Verifico duplicação do email.
        var emailResult = await _unitOfWork.Users
            .ExistsByEmailAsync(contactResult.Value!.Email);

        if (!emailResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(emailResult.Error);

        if (emailResult.Value)
        {
            return Result<UserResponseDto>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Este email já está registado."));
        }

        // Verifico duplicação do nome de utilizador.
        var usernameResult = await _unitOfWork.Users
            .GetByUserNameAsync(command.UserName);

        if (usernameResult.IsSuccessful)
        {
            return Result<UserResponseDto>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Este nome de utilizador já existe."));
        }

        if (usernameResult.Error.Type != ErrorType.NotFound)
            return Result<UserResponseDto>.Failure(usernameResult.Error);

        // Obtenho o ID do perfil CONSULTOR
        // através da base de dados, sem assumir IDs fixos.
        var roleResult = await _unitOfWork.UsersRole
            .GetByNameAsync(AppRoles.Consultant);

        if (!roleResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(roleResult.Error);

        // Crio a entidade. O Domain define
        // a conta como não aprovada.
        var createResult = UserEntity.Create(
            command.FullName,
            command.UserName,
            contactResult.Value,
            roleResult.Value!.UsersRoleId);

        if (!createResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(createResult.Error);

        var user = createResult.Value!;

        // Gero um salt e um hash BCrypt.
        string salt = _passwordHasher.GenerateSalt();

        var hashResult = _passwordHasher.HashPassword(
            command.Password,
            salt);

        if (!hashResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(hashResult.Error);

        var passwordResult = user.SetPassword(
            hashResult.Value!.Hash,
            salt);

        if (!passwordResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(passwordResult.Error);

        var saveResult = await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult = await _unitOfWork.Users.AddAsync(user);

                if (!addResult.IsSuccessful)
                    return Result<UserEntity>.Failure(addResult.Error);

                return Result<UserEntity>.Success(user);
            },
            "Erro ao registar o utilizador.");

        if (!saveResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(saveResult.Error);

        return Result<UserResponseDto>.Success(
            user.ToResponseDto(),
            "Conta criada e pendente de aprovação.");
    }
}

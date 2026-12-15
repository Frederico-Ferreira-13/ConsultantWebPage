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
/// Regista novos clientes através do formulário público.
///
/// Responsabilidades:
/// - Validar a palavra-passe e os contactos.
/// - Impedir emails e usernames duplicados.
/// - Atribuir exclusivamente o perfil Cliente.
/// - Gerar o hash seguro da palavra-passe.
/// - Aprovar automaticamente contas de clientes.
/// - Persistir o utilizador numa transação.
///
/// Consultores e outros membros internos serão
/// criados através de um processo administrativo
/// de convite, separado do registo público.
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
            ?? throw new ArgumentNullException(
                nameof(passwordHasher));
    }

    public async Task<Result<UserResponseDto>> HandleAsync(
        RegisterUserCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        // ======================================
        // 1. VALIDAR PALAVRA-PASSE
        // ======================================

        if (string.IsNullOrWhiteSpace(command.Password) ||
            command.Password.Length < 8)
        {
            return Result<UserResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.PasswordShort,
                    "A palavra-passe deve ter pelo menos 8 caracteres."));
        }

        // ======================================
        // 2. VALIDAR CONTACTOS
        // ======================================

        // O telefone pode ser null.
        // ContactInfo valida-o apenas se for fornecido.
        var contactResult = ContactInfo.Create(
            command.Email,
            command.PhoneNumber);

        if (!contactResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(
                contactResult.Error);

        // ======================================
        // 3. VERIFICAR EMAIL DUPLICADO
        // ======================================

        var emailResult = await _unitOfWork.Users
            .ExistsByEmailAsync(contactResult.Value!.Email);

        if (!emailResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(
                emailResult.Error);

        if (emailResult.Value)
        {
            return Result<UserResponseDto>.Failure(
                Error.Conflict(
                    ErrorCodes.Common.AlreadyExists,
                    "Este email já está registado."));
        }

        // ======================================
        // 4. VERIFICAR USERNAME DUPLICADO
        // ======================================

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
            return Result<UserResponseDto>.Failure(
                usernameResult.Error);

        // ======================================
        // 5. ATRIBUIR PERFIL CLIENTE
        // ======================================

        // O registo público nunca pode atribuir
        // Consultor, Administrador ou Team Leader.
        var roleResult = await _unitOfWork.UsersRole
            .GetByNameAsync(AppRoles.Client);

        if (!roleResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(
                roleResult.Error);

        // ======================================
        // 6. CRIAR ENTIDADE
        // ======================================

        var createResult = UserEntity.Create(
            command.FullName,
            command.UserName,
            contactResult.Value,
            roleResult.Value!.UsersRoleId);

        if (!createResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(
                createResult.Error);

        var user = createResult.Value!;

        // ======================================
        // 7. GERAR CREDENCIAIS
        // ======================================

        string salt = _passwordHasher.GenerateSalt();

        var hashResult = _passwordHasher.HashPassword(
            command.Password,
            salt);

        if (!hashResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(
                hashResult.Error);

        var passwordResult = user.SetPassword(
            hashResult.Value!.Hash,
            salt);

        if (!passwordResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(
                passwordResult.Error);

        // ======================================
        // 8. APROVAR CLIENTE AUTOMATICAMENTE
        // ======================================

        // O Domain continua a criar utilizadores
        // não aprovados por defeito.
        //
        // Apenas este caso de utilização público
        // concede aprovação automática, porque
        // já garantimos que o perfil é Cliente.
        var approvalResult = user.Approve();

        if (!approvalResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(
                approvalResult.Error);

        // ======================================
        // 9. GUARDAR UTILIZADOR
        // ======================================

        var saveResult = await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var addResult = await _unitOfWork.Users
                    .AddAsync(user);

                if (!addResult.IsSuccessful)
                    return Result<UserEntity>.Failure(
                        addResult.Error);

                return Result<UserEntity>.Success(user);
            },
            "Erro ao registar o cliente.");

        if (!saveResult.IsSuccessful)
            return Result<UserResponseDto>.Failure(
                saveResult.Error);

        // ======================================
        // 10. DEVOLVER RESULTADO
        // ======================================

        return Result<UserResponseDto>.Success(
            user.ToResponseDto(),
            "Conta de cliente criada com sucesso.");
    }
}
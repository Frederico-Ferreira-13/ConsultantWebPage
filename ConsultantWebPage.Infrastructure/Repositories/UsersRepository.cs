using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConsultantWebPage.Infrastructure.Repositories;

/// <summary>
/// Criei este repositório para implementar
/// as operações de persistência dos utilizadores.
///
/// Herdei de GenericRepository para reutilizar
/// as operações básicas de persistência.
///
/// Implementei IUsersRepository para permitir
/// pesquisar utilizadores pelo email e username,
/// assim como verificar se um email já existe.
///
/// Utilizo o Value Object ContactInfo
/// para aceder ao email de cada utilizador.
///
/// Não realizo validação de passwords
/// nem geração de tokens neste repositório.
///
/// A confirmação das alterações fica
/// a cargo do Unit of Work.
/// </summary>
public class UsersRepository
    : GenericRepository<Users>, IUsersRepository
{
    /// <summary>
    /// Criei este construtor para receber
    /// o ApplicationDbContext através
    /// da injeção de dependências.
    ///
    /// Reutilizo o construtor da classe base.
    /// </summary>
    public UsersRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Criei este método para obter
    /// um utilizador através do email.
    ///
    /// Normalizo o email recebido,
    /// removendo espaços exteriores
    /// e convertendo-o para minúsculas.
    ///
    /// Aplico a mesma normalização
    /// utilizada pelo Value Object ContactInfo.
    ///
    /// Utilizo SingleOrDefaultAsync porque
    /// o email deve identificar uma única conta.
    ///
    /// Não excluo utilizadores inativos,
    /// porque a existência da conta continua
    /// a ser relevante para a autenticação
    /// e para a prevenção de duplicados.
    ///
    /// Quando não encontro o utilizador,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<Users>> GetByEmailAsync(
        string email)
    {
        // Normalizo o email recebido.
        string normalizedEmail =
            email?.Trim().ToLowerInvariant()
            ?? string.Empty;

        // Valido o preenchimento.
        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            return Result<Users>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O email é obrigatório."
                )
            );
        }

        // Respeito o limite definido
        // no Value Object ContactInfo.
        if (normalizedEmail.Length > 255)
        {
            return Result<Users>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O email não pode exceder 255 caracteres."
                )
            );
        }

        // Procuro o utilizador pelo email.
        // Contact.Email está mapeado pelo EF Core
        // através do Value Object ContactInfo.
        Users? user = await _dbSet
            .Include(u => u.Role)
            .SingleOrDefaultAsync(u =>
                u.Contact.Email == normalizedEmail);

        // Verifico se encontrei a conta.
        if (user is null)
        {
            return Result<Users>.Failure(
                Error.NotFound(
                    "USER.NOT_FOUND",
                    "Utilizador não encontrado."
                )
            );
        }

        return Result<Users>.Success(user);
    }

    /// <summary>
    /// Criei este método para obter
    /// um utilizador através do username.
    ///
    /// Removo espaços exteriores antes
    /// de executar a consulta.
    ///
    /// Utilizo SingleOrDefaultAsync porque
    /// o username deve identificar
    /// uma única conta na plataforma.
    ///
    /// Não excluo contas inativas,
    /// permitindo que a Application
    /// avalie o estado do utilizador.
    ///
    /// Quando não existe uma conta,
    /// devolvo um resultado NotFound.
    /// </summary>
    public async Task<Result<Users>> GetByUserNameAsync(
        string userName)
    {
        // Normalizo o username recebido.
        string normalizedUserName =
            userName?.Trim() ?? string.Empty;

        // Valido o preenchimento.
        if (string.IsNullOrWhiteSpace(normalizedUserName))
        {
            return Result<Users>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O nome de utilizador é obrigatório."
                )
            );
        }

        // Respeito o limite definido
        // na entidade Users.
        if (normalizedUserName.Length > 255)
        {
            return Result<Users>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O nome de utilizador não pode " +
                    "exceder 255 caracteres."
                )
            );
        }

        // Procuro o utilizador pelo username.
        Users? user = await _dbSet
            .Include(u => u.Role)
            .SingleOrDefaultAsync(u =>
                u.UserName == normalizedUserName);

        if (user is null)
        {
            return Result<Users>.Failure(
                Error.NotFound(
                    "USER.NOT_FOUND",
                    "Utilizador não encontrado."
                )
            );
        }

        return Result<Users>.Success(user);
    }

    /// <summary>
    /// Criei este método para verificar
    /// se já existe uma conta registada
    /// com determinado endereço de email.
    ///
    /// Normalizo o email utilizando
    /// as mesmas regras do ContactInfo.
    ///
    /// Utilizo AnyAsync para verificar
    /// a existência diretamente na base de dados,
    /// sem carregar a entidade completa.
    ///
    /// Considero também utilizadores inativos
    /// ou eliminados logicamente,
    /// porque o email continua associado
    /// ao respetivo registo.
    ///
    /// Devolvo Success(true) quando existe
    /// uma conta com esse email.
    ///
    /// Devolvo Success(false) quando
    /// não existe nenhuma correspondência.
    /// </summary>
    public async Task<Result<bool>> ExistsByEmailAsync(
        string email)
    {
        // Normalizo o email recebido.
        string normalizedEmail =
            email?.Trim().ToLowerInvariant()
            ?? string.Empty;

        // Valido o preenchimento.
        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Missing,
                    "O email é obrigatório."
                )
            );
        }

        // Verifico o comprimento máximo.
        if (normalizedEmail.Length > 255)
        {
            return Result<bool>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O email não pode exceder 255 caracteres."
                )
            );
        }

        // Verifico se o email já está associado
        // a alguma conta, incluindo contas inativas.
        bool exists = await _dbSet
            .AnyAsync(u =>
                u.Contact.Email == normalizedEmail);

        return Result<bool>.Success(exists);
    }
}

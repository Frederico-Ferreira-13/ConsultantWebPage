using System.Threading;
using System.Threading.Tasks;

namespace ConsultantWebPage.Application.Common.Interfaces;

/// <summary>
/// Criei esta interface para verificar
/// as passwords dos utilizadores registados.
///
/// Utilizo esta abstração para impedir
/// que os casos de utilização conheçam
/// a localização dos hashes na base de dados.
///
/// A implementação concreta pertence
/// à camada Infrastructure.
/// </summary>
public interface IUserPasswordVerifier
{
    /// <summary>
    /// Defini este método para verificar
    /// se a password recebida corresponde
    /// à credencial armazenada de um utilizador.
    ///
    /// Devolvo false quando a password
    /// não corresponde ou não existe credencial.
    /// </summary>
    Task<bool> VerifyAsync(
        int userId,
        string password,
        CancellationToken cancellationToken = default);
}

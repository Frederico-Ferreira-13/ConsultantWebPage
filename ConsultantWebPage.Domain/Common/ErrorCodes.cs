namespace ConsultantWebPage.Domain.Common;

/// <summary>
/// Criei esta classe para centralizar os códigos de erro
/// utilizados nas diferentes operações da aplicação.
///
/// Desta forma, evito escrever os mesmos códigos diretamente
/// nas entidades, serviços e casos de utilização.
///
/// Cada código identifica um problema específico,
/// independentemente da mensagem apresentada ao utilizador.
///
/// Durante a reestruturação, vou separar os códigos
/// relacionados com o negócio dos códigos técnicos
/// que pertencem às restantes camadas.
/// </summary>
public class ErrorCodes
{
     /// <summary>
    /// Agrupei estes códigos para representar problemas
    /// relacionados com autenticação e autorização.
    ///
    /// Posteriormente, os códigos técnicos de autenticação
    /// serão reorganizados nas camadas apropriadas.
    /// </summary>
    public static class Auth
    {
        public const string Failed = "Auth.Failed";
        public const string Unauthorized = "Auth.Unauthorized";
        public const string Forbidden = "Auth.Forbidden";
        public const string InvalidToken = "Auth.InvalidToken";
        public const string Expired = "Auth.Expired";
        public const string LockedOut = "Auth.LockedOut";
    }

    public static class Input
    {
        public const string Invalid = "Input.Invalid";
        public const string Missing = "Input.Missing";
        public const string EmailFormat = "Input.EmailFormat";
        public const string PasswordShort = "Input.PasswordShort";
    }

    public static class Common
    {
        public const string NotFound = "Common.NotFound";
        public const string BadRequest = "Common.BadRequest";
        public const string Conflict = "Common.Conflict";
        public const string AlreadyExists = "Common.AlreadyExists";
    }

    public static class Business
    {
        public const string InvalidOperation = "Business.InvalidOperation";
        public const string HasDependencies = "Business.HasDependencies";
        public const string RuleViolation = "Business.RuleViolation";
    }

    public static class Database
    {
        public const string Error = "DB.Error";
        public const string Connection = "DB.Connection";
        public const string ForeignKeyViolation = "DB.FKViolation";
    }

    public static class Server
    {
        public const string Error = "Server.Error";
    }

    public static class User
    {
        public const string NotFound = "USER.NOT_FOUND";
    }
}

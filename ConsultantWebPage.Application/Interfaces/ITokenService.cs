using System.Threading.Tasks;
using ConsultantWebPage.Application.DTOs;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Application.interfaces;

public interface ITokenService
{
    TokenResponse GenerateToken(Users user);
    Task<Result<int>> GetUserIdFromContextAsync();
    Task InvalidateTokenAsync();
}

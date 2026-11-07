using ConsultantWebPage.Application.DTOs;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Application.interfaces;

public interface IPasswordHasherService
{
    string GenerateSalt();

    Result<HashResult> HashPassword(
        string password,
        string salt);

    bool VerifyPassword(
        string storedHash,
        string passwordToVerify);
}

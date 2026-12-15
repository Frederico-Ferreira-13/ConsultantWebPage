namespace ConsultantWebPage.Application.UseCases.Users.DTOs;

/// <summary>
/// Representa um utilizador que pode
/// receber leads comerciais.
///
/// Apenas inclui os dados necessários
/// ao seletor de atribuição do Frontend.
/// </summary>
public sealed record AssignableConsultantDto(
    int UserId,
    string FullName
);
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Comments.DTOs;
using ConsultantWebPage.Application.UseCases.Comments.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Comments.Queries.GetPendingComments;

/// <summary>
/// Criei este handler para consultar
/// os comentários pendentes de aprovação.
///
/// Utilizo ICurrentUserService para identificar
/// o utilizador autenticado.
///
/// Verifico através do UnitOfWork
/// se a conta está ativa, aprovada
/// e possui o perfil de Administrador.
///
/// Apenas depois destas verificações
/// consulto os comentários pendentes.
///
/// Converto as entidades em DTOs,
/// evitando expor diretamente
/// os objetos internos do Domain.
/// </summary>
public class GetPendingCommentsQueryHandler
    : IQueryHandler<
        GetPendingCommentsQuery,
        Result<IReadOnlyList<CommentResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetPendingCommentsQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork
            ?? throw new ArgumentNullException(
                nameof(unitOfWork));

        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para obter
    /// os comentários ainda não aprovados.
///
/// Valido primeiro o acesso administrativo.
///
/// Depois utilizo GetPendingApprovalAsync
/// do ICommentRepository.
///
/// Converto os resultados através
/// do CommentMappings.
/// </summary>
    public async Task<Result<IReadOnlyList<CommentResponseDto>>> HandleAsync(
        GetPendingCommentsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        cancellationToken.ThrowIfCancellationRequested();

        // Identifico o utilizador autenticado.
        var currentUserResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!currentUserResult.IsSuccessful ||
            currentUserResult.Value <= 0)
        {
            return Result<IReadOnlyList<CommentResponseDto>>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão."));
        }

        // Confirmo que a conta está ativa
        // e aprovada.
        var userResult = await _unitOfWork.Users.GetByIdAsync(
            currentUserResult.Value);

        if (!userResult.IsSuccessful ||
            userResult.Value is null ||
            !userResult.Value.IsActive ||
            userResult.Value.IsDeleted ||
            !userResult.Value.IsApproved)
        {
            return Result<IReadOnlyList<CommentResponseDto>>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "A conta não tem permissão para consultar a moderação."));
        }

        // Confirmo que o utilizador
        // possui a role de Administrador.
        var roleResult = await _unitOfWork.UsersRole.GetByIdAsync(
            userResult.Value.UsersRoleId);

        if (!roleResult.IsSuccessful ||
            roleResult.Value is null ||
            !string.Equals(
                roleResult.Value.RoleName,
                AppRoles.Admin,
                StringComparison.OrdinalIgnoreCase))
        {
            return Result<IReadOnlyList<CommentResponseDto>>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Apenas administradores podem consultar comentários pendentes."));
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Obtenho os comentários pendentes
        // através do repositório.
        var pendingResult =
            await _unitOfWork.Comments.GetPendingApprovalAsync();

        if (!pendingResult.IsSuccessful)
        {
            return Result<IReadOnlyList<CommentResponseDto>>.Failure(
                pendingResult.Error);
        }

        // Converto as entidades
        // para DTOs de resposta.
        IReadOnlyList<CommentResponseDto> comments =
            pendingResult.Value!.ToResponseDtos();

        return Result<IReadOnlyList<CommentResponseDto>>.Success(
            comments);
    }
}

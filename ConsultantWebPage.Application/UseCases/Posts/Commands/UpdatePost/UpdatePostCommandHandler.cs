using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Posts.Common;
using ConsultantWebPage.Application.UseCases.Posts.DTOs;
using ConsultantWebPage.Application.UseCases.Posts.Mappings;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;
using ConsultantWebPage.Domain.Interfaces;

namespace ConsultantWebPage.Application.UseCases.Posts.Commands.UpdatePost;

/// <summary>
/// Criei este handler para atualizar
/// os artigos existentes.
///
/// Verifico se o utilizador pode gerir
/// o artigo antes de alterar o conteúdo.
///
/// Utilizo Post.UpdatePost para aplicar
/// as validações e as regras de publicação
/// definidas no Domain.
///
/// Confirmo as alterações através
/// do TransactionalHandlerBase.
/// </summary>
public sealed class UpdatePostCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<UpdatePostCommand, Result<PostResponseDto>>
{
    private readonly ICurrentUserService _currentUserService;

    public UpdatePostCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    public async Task<Result<PostResponseDto>> HandleAsync(
        UpdatePostCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        if (command.PostId <= 0)
        {
            return Result<PostResponseDto>.Failure(
                Error.Validation(
                    ErrorCodes.Input.Invalid,
                    "O identificador do artigo é inválido."));
        }

        var actorResult = await PostAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<PostResponseDto>.Failure(
                actorResult.Error);
        }

        var postResult = await _unitOfWork.Posts
            .GetByIdAsync(command.PostId);

        if (!postResult.IsSuccessful)
        {
            return Result<PostResponseDto>.Failure(
                postResult.Error);
        }

        Post post = postResult.Value!;

        // Apenas o autor ou um administrador
        // podem modificar o artigo.
        if (!actorResult.Value!.CanManage(post))
        {
            return Result<PostResponseDto>.Failure(
                Error.Forbidden(
                    ErrorCodes.Auth.Forbidden,
                    "Não tem permissão para editar este artigo."));
        }

        return await ExecuteInTransactionAsync(
            async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Aplico as alterações na entidade
                // acompanhada pelo EF Core.
                Result updateResult = post.UpdatePost(
                    command.Title,
                    command.Slug,
                    command.Content,
                    command.Summary,
                    command.ImageUrl,
                    command.IsPublished);

                if (!updateResult.IsSuccessful)
                {
                    return Result<PostResponseDto>.Failure(
                        updateResult.Error);
                }

                // Solicito a persistência ao repositório.
                var repositoryResult = await _unitOfWork.Posts
                    .UpdateAsync(post);

                if (!repositoryResult.IsSuccessful)
                {
                    return Result<PostResponseDto>.Failure(
                        repositoryResult.Error);
                }

                return Result<PostResponseDto>.Success(
                    post.ToResponseDto());
            },
            "Erro ao atualizar o artigo.");
    }
}

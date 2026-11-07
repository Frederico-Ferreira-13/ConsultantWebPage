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

namespace ConsultantWebPage.Application.UseCases.Posts.Commands.CreatePost;

/// <summary>
/// Criei este handler para registar
/// novos artigos no website imobiliário.
///
/// Verifico a identidade e as permissões do autor,
/// valido a categoria e utilizo o factory method
/// da entidade Post para aplicar as regras do Domain.
///
/// Converto a entidade em DTO apenas depois
/// de confirmar a transação, garantindo que
/// o identificador gerado está disponível.
/// </summary>
public sealed class CreatePostCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<CreatePostCommand, Result<PostResponseDto>>
{
    private readonly ICurrentUserService _currentUserService;

    public CreatePostCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para criar um artigo,
    /// validar as referências e guardar
    /// a entidade numa transação.
///
/// Depois de confirmar a persistência,
/// devolvo os dados através de PostResponseDto.
/// </summary>
    public async Task<Result<PostResponseDto>> HandleAsync(
        CreatePostCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        var actorResult = await PostAccess.ResolveAsync(
            _unitOfWork,
            _currentUserService);

        if (!actorResult.IsSuccessful)
        {
            return Result<PostResponseDto>.Failure(
                actorResult.Error);
        }

        bool categoryExists = await _unitOfWork.Categories
            .ExistsAsync(command.CategoryId);

        if (!categoryExists)
        {
            return Result<PostResponseDto>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "A categoria indicada não existe."));
        }

        var createResult = Post.Create(
            actorResult.Value!.UserId,
            command.CategoryId,
            command.Title,
            command.Slug,
            command.Content,
            command.Summary,
            command.ImageUrl,
            command.Status);

        if (!createResult.IsSuccessful)
        {
            return Result<PostResponseDto>.Failure(
                createResult.Error);
        }

        Post post = createResult.Value!;

        // Primeiro guardo a entidade
        // e confirmo a transação.
        Result<Post> saveResult =
            await ExecuteInTransactionAsync(
                async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var addResult =
                        await _unitOfWork.Posts.AddAsync(post);

                    if (!addResult.IsSuccessful)
                    {
                        return Result<Post>.Failure(
                            addResult.Error);
                    }

                    return Result<Post>.Success(post);
                },
                "Erro ao criar o artigo.");

        if (!saveResult.IsSuccessful)
        {
            return Result<PostResponseDto>.Failure(
                saveResult.Error);
        }

        // Só agora converto o artigo.
        // O PostId gerado pela BD
        // já deverá estar disponível.
        PostResponseDto dto =
            saveResult.Value!.ToResponseDto();

        return Result<PostResponseDto>.Success(dto);
    }
}

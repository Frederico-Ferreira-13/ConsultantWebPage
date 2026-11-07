using System;
using System.Threading;
using System.Threading.Tasks;
using ConsultantWebPage.Application.Common.Behaviors;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Interfaces;
using CommentEntity = ConsultantWebPage.Domain.Entities.Comment;

namespace ConsultantWebPage.Application.UseCases.Comments.Commands.CreateComment;

/// <summary>
/// Criei este handler para gerir
/// a criação de comentários em imóveis.
///
/// Obtenho o identificador do utilizador
/// através de ICurrentUserService,
/// evitando recebê-lo diretamente do cliente.
///
/// Valido a existência do imóvel
/// e, quando aplicável, do comentário pai.
///
/// Utilizo a entidade Comment para aplicar
/// as regras de validação do Domain.
///
/// Os novos comentários ficam pendentes
/// de aprovação, conforme definido
/// na entidade Comment.
/// </summary>
public class CreateCommentCommandHandler
    : TransactionalHandlerBase,
      ICommandHandler<CreateCommentCommand, Result<CommentEntity>>
{
    private readonly ICurrentUserService _currentUserService;

    public CreateCommentCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
        : base(unitOfWork)
    {
        _currentUserService = currentUserService
            ?? throw new ArgumentNullException(
                nameof(currentUserService));
    }

    /// <summary>
    /// Defini este método para criar
    /// um comentário associado a um imóvel.
///
/// Confirmo a identidade do utilizador,
/// valido os dados no Domain e verifico
/// as referências necessárias.
///
/// Apenas depois destas verificações
/// adiciono o comentário numa transação.
/// </summary>
    public async Task<Result<CommentEntity>> HandleAsync(
        CreateCommentCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        cancellationToken.ThrowIfCancellationRequested();

        // Identifico o autor através
        // da sessão autenticada.
        var currentUserResult =
            await _currentUserService.GetCurrentUserIdAsync();

        if (!currentUserResult.IsSuccessful ||
            currentUserResult.Value <= 0)
        {
            return Result<CommentEntity>.Failure(
                Error.Unauthorized(
                    ErrorCodes.Auth.Unauthorized,
                    "É necessário iniciar sessão para comentar."));
        }

        // Utilizo o factory method para validar
        // os identificadores e o texto.
        var createResult = CommentEntity.Create(
            command.RealEstateId,
            currentUserResult.Value,
            command.CommentText,
            command.ParentCommentId);

        if (!createResult.IsSuccessful)
        {
            return Result<CommentEntity>.Failure(
                createResult.Error);
        }

        // Confirmo a existência do imóvel.
        bool propertyExists =
            await _unitOfWork.RealEstates.ExistsAsync(
                command.RealEstateId);

        if (!propertyExists)
        {
            return Result<CommentEntity>.Failure(
                Error.NotFound(
                    ErrorCodes.Common.NotFound,
                    "O imóvel indicado não existe."));
        }

        // Quando é uma resposta, confirmo
        // que o comentário principal existe,
        // pertence ao mesmo imóvel
        // e está visível ao público.
        if (command.ParentCommentId.HasValue)
        {
            var parentResult =
                await _unitOfWork.Comments.GetByIdAsync(
                    command.ParentCommentId.Value);

            if (!parentResult.IsSuccessful)
            {
                return Result<CommentEntity>.Failure(
                    parentResult.Error);
            }

            CommentEntity parent = parentResult.Value!;

            if (parent.IsDeleted || !parent.IsApproved)
            {
                return Result<CommentEntity>.Failure(
                    Error.NotFound(
                        ErrorCodes.Common.NotFound,
                        "O comentário a que pretende responder " +
                        "não está disponível."));
            }

            if (parent.RealEstateId != command.RealEstateId)
            {
                return Result<CommentEntity>.Failure(
                    Error.Validation(
                        ErrorCodes.Input.Invalid,
                        "O comentário principal não pertence " +
                        "ao imóvel indicado."));
            }
        }

        CommentEntity comment = createResult.Value!;

        return await ExecuteInTransactionAsync(
            async () =>
            {
                var addResult =
                    await _unitOfWork.Comments.AddAsync(comment);

                if (!addResult.IsSuccessful)
                {
                    return Result<CommentEntity>.Failure(
                        addResult.Error);
                }

                return Result<CommentEntity>.Success(
                    comment,
                    "Comentário enviado e pendente de aprovação.");
            },
            "Erro ao criar o comentário.");
    }
}

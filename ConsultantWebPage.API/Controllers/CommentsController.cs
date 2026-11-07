using ConsultantWebPage.API.Contracts.Requests.Comments;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.Comments.Commands.CreateComment;
using ConsultantWebPage.Application.UseCases.Comments.Commands.UpdateComment;
using ConsultantWebPage.Application.UseCases.Comments.Commands.DeleteComment;
using ConsultantWebPage.Application.UseCases.Comments.Commands.ApproveComment;
using ConsultantWebPage.Application.UseCases.Comments.Queries.GetCommentById;
using ConsultantWebPage.Application.UseCases.Comments.Queries.GetCommentsByRealEstate;
using ConsultantWebPage.Application.UseCases.Comments.Queries.GetPendingComments;
using ConsultantWebPage.Application.UseCases.Comments.DTOs;
using ConsultantWebPage.Application.UseCases.Comments.Mappings;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using CommentEntity = ConsultantWebPage.Domain.Entities.Comment;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir os comentários
/// publicados pelos utilizadores nos imóveis.
///
/// Utilizo Commands para criar, atualizar,
/// eliminar e aprovar comentários.
///
/// Utilizo Queries para consultar comentários
/// públicos e comentários pendentes de moderação.
///
/// Delego as regras de negócio e as verificações
/// de autoria aos handlers da Application.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class CommentsController : ControllerBase
{
    private readonly ICommandHandler<
        CreateCommentCommand,
        Result<CommentEntity>> _createComment;

    private readonly ICommandHandler<
        UpdateCommentCommand,
        Result> _updateComment;

    private readonly ICommandHandler<
        DeleteCommentCommand,
        Result> _deleteComment;

    private readonly ICommandHandler<
        ApproveCommentCommand,
        Result> _approveComment;

    private readonly IQueryHandler<
        GetCommentByIdQuery,
        Result<CommentEntity>> _getById;

    private readonly IQueryHandler<
        GetCommentsByRealEstateQuery,
        Result<IEnumerable<CommentEntity>>> _getByRealEstate;

    private readonly IQueryHandler<
        GetPendingCommentsQuery,
        Result<IReadOnlyList<CommentResponseDto>>> _getPendingComments;

    public CommentsController(
        ICommandHandler<
            CreateCommentCommand,
            Result<CommentEntity>> createComment,

        ICommandHandler<
            UpdateCommentCommand,
            Result> updateComment,

        ICommandHandler<
            DeleteCommentCommand,
            Result> deleteComment,

        ICommandHandler<
            ApproveCommentCommand,
            Result> approveComment,

        IQueryHandler<
            GetCommentByIdQuery,
            Result<CommentEntity>> getById,

        IQueryHandler<
            GetCommentsByRealEstateQuery,
            Result<IEnumerable<CommentEntity>>> getByRealEstate,

        IQueryHandler<
            GetPendingCommentsQuery,
            Result<IReadOnlyList<CommentResponseDto>>> getPendingComments)
    {
        _createComment = createComment
            ?? throw new ArgumentNullException(nameof(createComment));

        _updateComment = updateComment
            ?? throw new ArgumentNullException(nameof(updateComment));

        _deleteComment = deleteComment
            ?? throw new ArgumentNullException(nameof(deleteComment));

        _approveComment = approveComment
            ?? throw new ArgumentNullException(nameof(approveComment));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _getByRealEstate = getByRealEstate
            ?? throw new ArgumentNullException(nameof(getByRealEstate));

        _getPendingComments = getPendingComments
            ?? throw new ArgumentNullException(nameof(getPendingComments));
    }

    /// <summary>
    /// Consulta um comentário aprovado pelo identificador.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetCommentByIdQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDto());
    }

    /// <summary>
    /// Consulta os comentários públicos de um imóvel.
    /// </summary>
    [AllowAnonymous]
    [HttpGet("realestate/{realEstateId:int}")]
    public async Task<IActionResult> GetByRealEstate(
        [FromRoute] int realEstateId,
        CancellationToken cancellationToken)
    {
        var query = new GetCommentsByRealEstateQuery(realEstateId);

        var result = await _getByRealEstate.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value!.ToResponseDtos());
    }

    /// <summary>
    /// Cria um comentário associado ao utilizador autenticado.
    /// O comentário fica pendente de aprovação.
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCommentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCommentCommand(
            request.RealEstateId,
            request.CommentText,
            request.ParentCommentId);

        var result = await _createComment.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!.ToResponseDto();

        // O comentário já existe, mas ainda não é público.
        return StatusCode(
            StatusCodes.Status201Created,
            response);
    }

    /// <summary>
    /// Atualiza um comentário do utilizador autenticado.
    /// O handler confirma a autoria e as regras de edição.
    /// </summary>
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id,
        [FromBody] UpdateCommentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCommentCommand(
            id,
            request.NewCommentText);

        var result = await _updateComment.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(new
        {
            message = result.Message
                ?? "Comentário atualizado com sucesso."
        });
    }

    /// <summary>
    /// Elimina logicamente um comentário.
    /// O handler verifica a identidade do autor.
    /// </summary>
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteCommentCommand(id);

        var result = await _deleteComment.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }

    /// <summary>
    /// Consulta os comentários pendentes de aprovação.
    /// Apenas administradores podem aceder.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpGet("pending")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetPendingComments(
        CancellationToken cancellationToken)
    {
        var query = new GetPendingCommentsQuery();

        var result = await _getPendingComments.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Aprova um comentário pendente de moderação.
    /// Apenas administradores podem executar a operação.
    /// </summary>
    [Authorize(Roles = AppRoles.Admin)]
    [HttpPatch("{id:int}/approve")]
    public async Task<IActionResult> Approve(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var command = new ApproveCommentCommand(id);

        var result = await _approveComment.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return NoContent();
    }
}

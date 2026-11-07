using ConsultantWebPage.API.Contracts.Requests.UserRoles;
using ConsultantWebPage.API.Extensions;
using ConsultantWebPage.Application.Common.Interfaces;
using ConsultantWebPage.Application.UseCases.UserRoles.Commands.CreateUsersRole;
using ConsultantWebPage.Application.UseCases.UserRoles.DTOs;
using ConsultantWebPage.Application.UseCases.UserRoles.Queries.GetAllUsersRoles;
using ConsultantWebPage.Application.UseCases.UserRoles.Queries.GetUsersRoleById;
using ConsultantWebPage.Application.UseCases.UserRoles.Queries.GetUsersRoleByName;
using ConsultantWebPage.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultantWebPage.API.Controllers;

/// <summary>
/// Criei este Controller para gerir os papéis
/// de utilizador disponíveis na plataforma.
///
/// Utilizo Queries para consultar os roles
/// e Commands para criar novos papéis.
///
/// Reservo todas as operações aos administradores,
/// porque os roles determinam as permissões
/// de acesso às funcionalidades da aplicação.
///
/// Delego as regras de negócio à Application
/// e utilizo ResultExtensions para converter
/// os erros em respostas HTTP.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Admin)]
public sealed class UsersRoleController : ControllerBase
{
    private readonly IQueryHandler<
        GetAllUsersRolesQuery,
        Result<IReadOnlyList<UserRoleResponseDto>>> _getAll;

    private readonly IQueryHandler<
        GetUsersRoleByIdQuery,
        Result<UserRoleResponseDto>> _getById;

    private readonly IQueryHandler<
        GetUsersRoleByNameQuery,
        Result<UserRoleResponseDto>> _getByName;

    private readonly ICommandHandler<
        CreateUsersRoleCommand,
        Result<UserRoleResponseDto>> _create;

    /// <summary>
    /// Recebo os handlers através
    /// do sistema de injeção de dependências.
    /// </summary>
    public UsersRoleController(
        IQueryHandler<
            GetAllUsersRolesQuery,
            Result<IReadOnlyList<UserRoleResponseDto>>> getAll,

        IQueryHandler<
            GetUsersRoleByIdQuery,
            Result<UserRoleResponseDto>> getById,

        IQueryHandler<
            GetUsersRoleByNameQuery,
            Result<UserRoleResponseDto>> getByName,

        ICommandHandler<
            CreateUsersRoleCommand,
            Result<UserRoleResponseDto>> create)
    {
        _getAll = getAll
            ?? throw new ArgumentNullException(nameof(getAll));

        _getById = getById
            ?? throw new ArgumentNullException(nameof(getById));

        _getByName = getByName
            ?? throw new ArgumentNullException(nameof(getByName));

        _create = create
            ?? throw new ArgumentNullException(nameof(create));
    }

    /// <summary>
    /// Consulta todos os papéis de utilizador
    /// disponíveis na plataforma.
    ///
    /// Apenas administradores podem executar
    /// esta operação.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var query = new GetAllUsersRolesQuery();

        var result = await _getAll.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Consulta um papel de utilizador
    /// através do respetivo identificador.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetUsersRoleByIdQuery(id);

        var result = await _getById.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Pesquisa um papel de utilizador
    /// através do respetivo nome.
    /// </summary>
    [HttpGet("name/{name}")]
    public async Task<IActionResult> GetByName(
        [FromRoute] string name,
        CancellationToken cancellationToken)
    {
        var query = new GetUsersRoleByNameQuery(name);

        var result = await _getByName.HandleAsync(
            query,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        return Ok(result.Value);
    }

    /// <summary>
    /// Cria um novo papel de utilizador.
    ///
    /// O CommandHandler deve verificar
    /// se já existe um papel com o mesmo nome.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] UsersRoleRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateUsersRoleCommand(
            request.RoleName);

        var result = await _create.HandleAsync(
            command,
            cancellationToken);

        if (!result.IsSuccessful)
            return this.ToHttpError(result);

        var response = result.Value!;

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                id = response.UsersRoleId
            },
            response);
    }
}

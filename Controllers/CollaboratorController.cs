using Apps_ADM.Application.Common.BaseResponse;
using Apps_ADM.Application.Common.Pagination;
using Apps_ADM.Application.Features.Collaborators.Dtos.GraphDtos;
using Apps_ADM.Application.Interfaces.Collaborators;
using Apps_ADM.Domain.Enums.Inventory;
using Apps_ADM.Domain.Enums.Transport;
using Apps_ADM.Infrastructure.Providers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Apps_ADM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CollaboratorController : ControllerBase
{
    private readonly ICollaboratorService _collaboratorService;
    private readonly ITokenService _tokenService;
    public CollaboratorController(ICollaboratorService collaboratorService, ITokenService tokenService)
    {
        _collaboratorService = collaboratorService;
        _tokenService = tokenService;
    }

    [RoleAuthorize("Sudo.All")]
    [HttpGet]
    [SwaggerOperation(
        Summary = "Gets paged Collaborators in the database")]
    public async Task<IActionResult> GetCollaborators([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetPagedCollaborators(query, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }

    [Authorize]
    [HttpPost("refresh-token")]
    [SwaggerOperation(
            Summary = "Obtain a refresh token for the application",
            Description = "Receives a refresh token generated from the frontend to obtain a new access token.")]
    public async Task<IActionResult> Refresh([FromBody] string refreshToken)
    {
        var collaborators = await _tokenService.GetRefreshToken(refreshToken);
        return Ok(BaseResponse.Ok(collaborators));
    }

    [Authorize]
    [HttpGet("search-by-email")]
    [SwaggerOperation(
        Summary = "Get Collaborators by email")]
    public async Task<IActionResult> GetCollaboratorByEmail([FromQuery] string? name)
    {
        var collaborators = await _collaboratorService.FindCollaboratorByEmail(name);
        return Ok(BaseResponse.Ok(collaborators));
    }

    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, AdminDeAreaTrans.ReadWrite, AdminDeArea.ReadWrite")]
    [HttpGet("collaborators-transport-requests")]
    [SwaggerOperation(
        Summary = "Get collaborators with active transport requests")]
    public async Task<IActionResult> GetCollaboratorsWithRequests([FromQuery] string? search, [FromQuery] TransportRequestStatus transportRequestStatus, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetCollaboratorsWithRequests(search, transportRequestStatus, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }


    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, AdminDeAreaTrans.ReadWrite, AdminDeArea.ReadWrite")]
    [HttpGet("departments-transport-requests")]
    [SwaggerOperation(
        Summary = "Get collaborators departments with active transport requests")]
    public async Task<IActionResult> GetDepartmentWithRequests([FromQuery] string? search, [FromQuery] TransportRequestStatus transportRequestStatus, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetDepartmentWithRequests(search, transportRequestStatus, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }

    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, AdminDeAreaTrans.ReadWrite, AdminDeArea.ReadWrite")]
    [HttpGet("collaborators-inventory-requests")]
    [SwaggerOperation(
    Summary = "Get collaborators with active transport requests")]
    public async Task<IActionResult> GetCollaboratorsWithInventoryRequests([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetCollaboratorsWithInventoryRequests(query, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }


    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, AdminDeAreaTrans.ReadWrite, AdminDeArea.ReadWrite")]
    [HttpGet("departments-inventory-requests")]
    [SwaggerOperation(
        Summary = "Get collaborators departments with active transport requests")]
    public async Task<IActionResult> GetCollaboratorsDepartmentsWithInventoryRequests([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetCollaboratorsDepartmentsWithInventoryRequests(query, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }


    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, AdminDeAreaTrans.ReadWrite, AdminDeArea.ReadWrite")]
    [HttpGet("transport-requests/{userOid}")]
    [SwaggerOperation(
        Summary = "Get collaborators assigned transport requests")]
    public async Task<IActionResult> GetCollaboratorTransportRequests([FromRoute] string userOid, [FromQuery] string? criteria,
        [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate,
        [FromQuery] PaginationQuery paginationQuery, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetCollaboratorTransportRequests(paginationQuery, userOid, criteria, startDate, endDate, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }

    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, AdminDeAreaTrans.ReadWrite, AdminDeArea.ReadWrite")]
    [HttpGet("pending-return-transport-requests/{userOid}")]
    [SwaggerOperation(
       Summary = "Get collaborators pending return transport requests")]
    public async Task<IActionResult> GetCollaboratorPendingReturnTransportRequests([FromRoute] string userOid, [FromQuery] string? criteria,
        [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate,
        [FromQuery] PaginationQuery paginationQuery, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetCollaboratorPendingReturnTransportRequests(paginationQuery, userOid, criteria, startDate, endDate, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }


    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpGet("inventory-requests/{userOid}")]
    [SwaggerOperation(
        Summary = "Get collaborators assigned inventory requests")]
    public async Task<IActionResult> GetCollaboratorInventoryRequests([FromRoute] string userOid, [FromQuery] string? criteria,
        [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate,
        [FromQuery] PaginationQuery paginationQuery, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetCollaboratorInventoryRequests(paginationQuery, userOid, criteria, startDate, endDate, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }


    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpGet("adjustment-requests/{userOid}")]
    [SwaggerOperation(
        Summary = "Get collaborators assigned inventory adjustment requests")]
    public async Task<IActionResult> GetCollaboratorAdjustmentRequests([FromRoute] string userOid, [FromQuery] PaginationQuery paginationQuery,
        [FromQuery] string? requestCode, [FromQuery] InventoryAdjustmentStatus? inventoryAdjustmentStatus, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetCollaboratorAdjustmentRequests(paginationQuery, userOid, inventoryAdjustmentStatus, requestCode, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }


    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpGet("discard-requests/{userOid}")]
    [SwaggerOperation(
        Summary = "Get collaborators assigned inventory discard requests")]
    public async Task<IActionResult> GetCollaboratorDiscardRequests([FromRoute] string userOid, [FromQuery] PaginationQuery paginationQuery,
        [FromQuery] string? requestCode, [FromQuery] InventoryDiscardRequestStatus? status, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetCollaboratorDiscardRequests(paginationQuery, userOid, status, requestCode, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }


    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpGet("get-collaborators")]
    [SwaggerOperation(
    Summary = "Get collaborators filtered by names",
    Description = "Returns a list of collaborators filtered by the provided list of names. If no filters are provided, returns all collaborators."
)]
    public async Task<IActionResult> GetCollaboratorsWithFilters([FromQuery] List<string> collaboratorNames, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetCollaboratorsByNames(collaboratorNames, cancellationToken);
        return Ok(collaborators);
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpGet("get-collaborators-department")]
    [SwaggerOperation(
    Summary = "Get collaborators filtered by departments",
    Description = "Returns a list of collaborators filtered by the provided list of departments. If no filters are provided, returns all collaborators."
)]
    public async Task<IActionResult> GetDepartmentWithFilters([FromQuery] List<string> departments, CancellationToken cancellationToken)
    {
        var collaborators = await _collaboratorService.GetDepartmentsWithFilters(departments, cancellationToken);
        return Ok(collaborators);
    }


    [RoleAuthorize("Sudo.All")]
    [HttpGet("roles")]
    [SwaggerOperation(
        Summary = "Gets All Graph User Roles")]
    public async Task<IActionResult> GetAllRoles(CancellationToken cancellationToken)
    {
        var roles = await _collaboratorService.GetAllRoles(cancellationToken);
        return Ok(BaseResponse.Ok(roles));
    }

    [RoleAuthorize("Sudo.All")]
    [SwaggerOperation(
        Summary = "Gets user roles (assigned or unassigned) based on the isAssigned flag.")]
    [HttpGet("role-assignments/{userOid}")]
    public async Task<IActionResult> GetUserRoles(string userOid, [FromQuery] bool isAssigned, CancellationToken cancellationToken)
    {
        var rolesAssignments = await _collaboratorService.GetUserRoleAssignments(userOid, isAssigned, cancellationToken);
        return Ok(BaseResponse.Ok(rolesAssignments));
    }

    [RoleAuthorize("Sudo.All")]
    [HttpPost("roles")]
    [SwaggerOperation(
        Summary = "Add Roles to Users")]
    public async Task<IActionResult> AddRolesToUser([FromBody] AssignRolesToUserDto assignRoleToUserDto, CancellationToken cancellationToken)
    {
        var addedRoles = await _collaboratorService.AddRolesToUser(assignRoleToUserDto, cancellationToken);
        return Ok(BaseResponse.Ok(addedRoles));
    }

    [RoleAuthorize("Sudo.All")]
    [HttpDelete("roles")]
    [SwaggerOperation(
        Summary = "Delete Roles from user")]
    public async Task<IActionResult> DeleteRolesFromUser([FromBody] DeleteRoleFromUserDto assignRoleToUserDto, CancellationToken cancellationToken)
    {
        var deletedRoles = await _collaboratorService.DeleteRolesFromUser(assignRoleToUserDto, cancellationToken);
        return Ok(BaseResponse.Ok(deletedRoles));
    }
}



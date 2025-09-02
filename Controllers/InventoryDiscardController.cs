using Apps_ADM.Application.Common.BaseResponse;
using Apps_ADM.Application.Common.Pagination;
using Apps_ADM.Application.Features.Inventory.InventoryDiscard.Dtos;
using Apps_ADM.Application.Features.Inventory.InventoryItems.Dtos;
using Apps_ADM.Application.Interfaces.Inventory;
using Apps_ADM.Domain.Enums.Inventory;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Apps_ADM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventoryDiscardController : ControllerBase
{
    private readonly IDiscardRequestService _discardRequestService;

    public InventoryDiscardController(IDiscardRequestService discardRequestService) =>
       _discardRequestService = discardRequestService;

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite, Admin.Approval")]
    [HttpGet("paged")]
    [SwaggerOperation(
        Summary = "Gets Discard Requests in the database")]
    public async Task<IActionResult> GetDiscardRequests([FromQuery] PaginationQuery query, [FromQuery] InventoryDiscardRequestStatus? discardRequestStatus, CancellationToken cancellationToken)
    {
        var adjustmentRequests = await _discardRequestService.GetDiscardRequests(query, discardRequestStatus, cancellationToken);
        return Ok(BaseResponse.Ok(adjustmentRequests));
    }


    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Supervisor.Approval, Almacenista.ReadWrite")]
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get Inventory Discard request details")]
    public async Task<IActionResult> GetDiscardRequestDetails([FromRoute] string id, CancellationToken cancellationToken)
    {
        var adjustmentRequest = await _discardRequestService.GetDiscardRequestDetails(id, cancellationToken);
        return Ok(BaseResponse.Ok(adjustmentRequest));
    }


    //[RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    //[HttpPost]
    //[SwaggerOperation(
    //    Summary = "Creates a discard request")]

    //public async Task<IActionResult> AddInventoryAdjustmentRequest([FromBody] CreateInventoryDiscardRequestDto createInventoryDiscard, CancellationToken cancellationToken)
    //{
    //    var result = await _discardRequestService.AddDiscardRequest(createInventoryDiscard, cancellationToken);
    //    return CreatedAtRoute(new { id = result.Id }, BaseResponse.Created(result));
    //}


    //[RoleAuthorize("Sudo.All, Admin.Approval")]
    //[HttpPatch("approve")]
    //[SwaggerOperation(
    // Summary = "Aprobar o Rechazar una Solicitud de Descargo",
    // Description = "Permite a administrativos aprobar o rechazar una solicitud de descargo de inventario. " +
    //               "Solo se pueden procesar solicitudes con estado 'Pendiente de Aprobación'. " +
    //               "Se requiere un rol de Administrativo para realizar esta acción."
    //)]
    //public async Task<IActionResult> ApproveOrRejectRequest([FromBody] ApproveRequestDto approvalDto, CancellationToken cancellationToken)
    //{
    //    var result = await _discardRequestService.ApproveOrRejectDiscardRequest(approvalDto, cancellationToken);
    //    return Ok(BaseResponse.Ok(result));
    //}

}

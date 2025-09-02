using Apps_ADM.Application.Common.BaseResponse;
using Apps_ADM.Application.Common.Pagination;
using Apps_ADM.Application.Features.Inventory.InventoryAdjustment.Dtos;
using Apps_ADM.Application.Features.Inventory.InventoryItems.Dtos;
using Apps_ADM.Application.Interfaces.Inventory;
using Apps_ADM.Domain.Enums.Inventory;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Apps_ADM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventoryAdjustmentController : ControllerBase
{
    private readonly IInventoryAdjustmentRequestService _requestService;

    public InventoryAdjustmentController(IInventoryAdjustmentRequestService requestService) =>
      _requestService = requestService;


    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, Supervisor.Approval, Almacenista.ReadWrite")]
    [HttpGet("paged")]
    [SwaggerOperation(
        Summary = "Gets Adjustment Requests in the database")]
    public async Task<IActionResult> GetAdjustmentRequests([FromQuery] PaginationQuery query, [FromQuery] InventoryAdjustmentStatus? adjustmentStatus, CancellationToken cancellationToken)
    {
        var adjustmentRequests = await _requestService.GetAdjustmentRequests(query, adjustmentStatus, cancellationToken);
        return Ok(BaseResponse.Ok(adjustmentRequests));
    }


    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Supervisor.Approval, Almacenista.ReadWrite")]
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get Inventory Adjusmtent request details")]
    public async Task<IActionResult> GetInventoryAdjustmentDetails([FromRoute] string id, CancellationToken cancellationToken)
    {
        var adjustmentRequest = await _requestService.GetAdjustmentRequestDetails(id, cancellationToken);
        return Ok(BaseResponse.Ok(adjustmentRequest));
    }


    //[RoleAuthorize("Sudo.All, Solicitante.ReadWrite")]
    //[HttpPost]
    //[SwaggerOperation(
    //    Summary = "Creates an adjustment request")]

    //public async Task<IActionResult> AddInventoryAdjustmentRequest([FromBody] InventoryAdjustmentRequestDto adjustmentRequestDto, CancellationToken cancellationToken)
    //{
    //    var result = await _requestService.AddAdjustmentRequest(adjustmentRequestDto, cancellationToken);
    //    return CreatedAtRoute(new { id = result.Id }, BaseResponse.Created(result));
    //}


    //[RoleAuthorize("Sudo.All, Supervisor.Approval")]
    //[HttpPost("supervisor-request")]
    //[SwaggerOperation(
    //    Summary = "Creates a supervisor adjustment request")]

    //public async Task<IActionResult> AddSupervisorAdjustmentRequest([FromBody] InventoryAdjustmentRequestDto adjustmentRequestDto, CancellationToken cancellationToken)
    //{
    //    var result = await _requestService.AddSupervisorAdjustmentRequest(adjustmentRequestDto, cancellationToken);
    //    return CreatedAtRoute(new { id = result.Id }, BaseResponse.Created(result));
    //}


    //[RoleAuthorize("Sudo.All, Supervisor.Approval")]
    //[HttpPatch("approve")]
    //[SwaggerOperation(
    // Summary = "Approve or Reject an Adjustment Request",
    // Description = "Allows supervisors or administrators to approve or reject an adjustment request. " +
    //          "Only requests with a 'Pending Approval' status can be processed. " +
    //          "Supervisors, Administrators, or Sudo roles are required to perform this action."
    //    )]
    //public async Task<IActionResult> ApproveOrRejectRequest([FromBody] ApproveRequestDto approvalDto, CancellationToken cancellationToken)
    //{
    //    var result = await _requestService.ApproveOrRejectAdjusmentRequest(approvalDto, cancellationToken);
    //    return Ok(BaseResponse.Ok(result));
    //}


    //[RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    //[HttpPatch("return/{requestId}")]
    //[SwaggerOperation(
    // Summary = "Return an Adjustment Request",
    //    Description = "Allows a Storekeeper or Area Administrator to return items from an approved adjustment request." +
    //       "This process returns the requested items from inventory stock. " +
    //       "Only requests in 'Pending Return' status can be processed."
    //    )]
    //public async Task<IActionResult> ReturnRequest([FromRoute] string requestId, CancellationToken cancellationToken)
    //{
    //    var result = await _requestService.ReturnAdjustmentRequest(requestId, cancellationToken);
    //    return Ok(BaseResponse.Ok(result));
    //}
}

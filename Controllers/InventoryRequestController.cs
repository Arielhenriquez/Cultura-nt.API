using Apps_ADM.Application.Common.BaseResponse;
using Apps_ADM.Application.Common.ExportToExcel;
using Apps_ADM.Application.Common.Pagination;
using Apps_ADM.Application.Features.Inventory.InventoryItems.Dtos;
using Apps_ADM.Application.Features.Inventory.InventoryRequest.Dtos;
using Apps_ADM.Application.Interfaces.Inventory;
using Apps_ADM.Domain.Constants;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Apps_ADM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventoryRequestController : ControllerBase
{
    private readonly IInventoryRequestService _inventoryRequestService;
    public InventoryRequestController(IInventoryRequestService inventoryRequestService) =>
        _inventoryRequestService = inventoryRequestService;

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Supervisor.Approval, Solicitante.ReadWrite")]
    [HttpGet("paged")]
    [SwaggerOperation(
    Summary = "Get paged Inventory Requests")]
    public async Task<IActionResult> GetPagedInventoryRequests([FromQuery] PaginationQuery paginationQuery, CancellationToken cancellationToken)
    {
        var inventoryRequests = await _inventoryRequestService.GetPagedInventoryRequest(paginationQuery, cancellationToken);
        return Ok(BaseResponse.Ok(inventoryRequests));
    }


    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Supervisor.Approval, Solicitante.ReadWrite,Almacenista.ReadWrite")]
    [HttpGet("user-requests/{userOid}")]
    [SwaggerOperation(
        Summary = "Get paged Inventory Requests by userId")]
    public async Task<IActionResult> GetPagedInventoryRequestByUserId(string userOid, [FromQuery] PaginationQuery paginationQuery, CancellationToken cancellationToken)
    {
        var inventoryRequests = await _inventoryRequestService.GetPagedInventoryRequestByUserId(paginationQuery, userOid, cancellationToken);
        return Ok(BaseResponse.Ok(inventoryRequests));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Supervisor.Approval, Solicitante.ReadWrite")]
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get Inventory Request details")]
    public async Task<IActionResult> GetInventoryRequestDetails([FromRoute] string id, CancellationToken cancellationToken)
    {
        var inventoryRequests = await _inventoryRequestService.GetInventoryRequestDetails(id, cancellationToken);
        return Ok(BaseResponse.Ok(inventoryRequests));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpGet("by-code/{requestCode}")]
    [SwaggerOperation(
    Summary = "Get Inventory Request by request code")]
    public async Task<IActionResult> GetInventoryByCode([FromRoute] string requestCode, CancellationToken cancellationToken)
    {
        var inventoryRequests = await _inventoryRequestService.GetInventoryRequestByCode(requestCode, cancellationToken);
        return Ok(BaseResponse.Ok(inventoryRequests));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Solicitante.ReadWrite")]
    [HttpPost]
    [SwaggerOperation(
        Summary = "Creates an Inventory Request")]
    public async Task<IActionResult> AddInventoryRequest([FromBody] InventoryRequestDto inventoryRequestDto, CancellationToken cancellationToken)
    {
        var result = await _inventoryRequestService.AddInventoryRequest(inventoryRequestDto, cancellationToken);
        return CreatedAtRoute(new { id = result.Id }, BaseResponse.Created(result));
    }


    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Supervisor.Approval")]
    [HttpPost("supervisor-request")]
    [SwaggerOperation(
    Summary = "Creates an Inventory Request")]
    public async Task<IActionResult> CreateSupervisorInventoryRequest([FromBody] InventoryRequestDto inventoryRequestDto, CancellationToken cancellationToken)
    {
        var result = await _inventoryRequestService.CreateSupervisorInventoryRequest(inventoryRequestDto, cancellationToken);
        return CreatedAtRoute(new { id = result.Id }, BaseResponse.Created(result));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Admin.Approval, Supervisor.Approval,Almacenista.ReadWrite ")]
    [HttpPatch("approve")]
    [SwaggerOperation(
        Summary = "Approve or Reject an Inventory Request",
        Description = "Allows supervisors or administrators to approve or reject an inventory request. " +
                      "Only requests with a 'Pending Approval' status can be processed. " +
                      "Supervisors, Administrators, or Sudo roles are required to perform this action."
    )]
    public async Task<IActionResult> ApproveOrRejectRequest([FromBody] ApproveRequestDto approvalDto, CancellationToken cancellationToken)
    {
        var result = await _inventoryRequestService.ApproveOrAuthorizeInventoryRequest(approvalDto, cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }


    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpPatch("edit-request/{requestId}")]
    [SwaggerOperation(
        Summary = "Edit an Inventory Request",
        Description = "Allows an Area Administrator or Storekeeper to modify the requested items " +
                      "and update the requested quantities in an inventory request. " +
                      "Only requests that are in 'Pending Edit' status can be modified."
    )]
    public async Task<IActionResult> EditRequest([FromRoute] string requestId, [FromBody] EditInventoryRequestDto editInventoryRequest, CancellationToken cancellationToken)
    {
        var result = await _inventoryRequestService.EditInventoryRequest(requestId, editInventoryRequest, cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpPatch("dispatch/{requestId}")]
    [SwaggerOperation(
    Summary = "Dispatch an Inventory Request",
    Description = "Allows a Storekeeper or Area Administrator to dispatch an approved inventory request. " +
                  "This process deducts the requested items from inventory stock. " +
                  "Only requests in 'Pending Dispatch' status can be processed."
)]
    public async Task<IActionResult> DispatchRequest([FromRoute] string requestId, CancellationToken cancellationToken)
    {
        var result = await _inventoryRequestService.DispatchInventoryRequest(requestId, cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpPost("export-to-excel")]
    [SwaggerOperation(
    Summary = "Export Inventory Requests to Excel",
    Description = "Generates an Excel file containing all transport request data, including collaborators, inventory requests, and articles. The endpoint returns a downloadable link for the file."
   )]
    public async Task<IActionResult> ExportInventoryRequest([FromBody] InventoryRequestFilters requestFilter, CancellationToken cancellationToken)
    {
        var exportToExcel = new ExportToExcelRequest() { FileName = ExcelConstants.InventoryRequest, SheetName = ExcelConstants.SheetName };
        var transportRequests = await _inventoryRequestService.ExportData(exportToExcel, requestFilter, cancellationToken);
        return File(transportRequests.ExcelData!.ToArray(), transportRequests.ContentType, ExcelConstants.InventoryRequest);
    }
}

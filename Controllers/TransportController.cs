using Apps_ADM.Application.Common.BaseResponse;
using Apps_ADM.Application.Common.ExportToExcel;
using Apps_ADM.Application.Common.Pagination;
using Apps_ADM.Application.Features.Inventory.InventoryItems.Dtos;
using Apps_ADM.Application.Features.Transport.TransportRequest.Dtos;
using Apps_ADM.Application.Interfaces.Transport;
using Apps_ADM.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Apps_ADM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransportRequestController : ControllerBase
{
    private readonly ITransportService _transportService;
    private readonly ITransportFilterService _transportFilterService;

    public TransportRequestController(ITransportService transportService, ITransportFilterService transportFilterService)
    {
        _transportService = transportService;
        _transportFilterService = transportFilterService;
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Solicitante.ReadWrite")]
    [HttpGet("paged")]
    [SwaggerOperation(
        Summary = "Get paged Transport Requests")]
    public async Task<IActionResult> GetPagedTransportRequests([FromQuery] PaginationQuery paginationQuery, CancellationToken cancellationToken)
    {
        var inventoryRequests = await _transportService.GetPagedTransportRequests(paginationQuery, cancellationToken);
        return Ok(BaseResponse.Ok(inventoryRequests));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Solicitante.ReadWrite, Chofer.Read")]
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get Transport Request details")]
    public async Task<IActionResult> GetTransportRequestDetails([FromRoute] string id, CancellationToken cancellationToken)
    {
        var transportRequests = await _transportService.GetTransportRequestDetails(id, cancellationToken);
        return Ok(BaseResponse.Ok(transportRequests));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Tv.Read")]
    [HttpGet("pending-requests")]
    [SwaggerOperation(
        Summary = "Get transport requests with pending and in-process status",
        Description = "Retrieves a list of transport requests that are either in 'Pending' or 'In Process' status. This endpoint is restricted to users with roles: Sudo.All, AdminDeAreaTrans.ReadWrite, or Tv.Read."
    )]
    public async Task<IActionResult> GetTransportRequestDetails(CancellationToken cancellationToken)
    {
        var transportRequests = await _transportService.GetPendingRequests(cancellationToken);
        return Ok(BaseResponse.Ok(transportRequests));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpPost("export-to-excel")]
    [SwaggerOperation(
     Summary = "Export Transport Requests to Excel",
     Description = "Generates an Excel file containing all transport request data, including collaborators, drivers, and vehicles. The endpoint returns a downloadable link for the file."
    )]
    public async Task<IActionResult> ExportTransportRequest([FromBody] TransportRequestFilters requestFilter, CancellationToken cancellationToken)
    {
        var exportToExcel = new ExportToExcelRequest() { FileName = ExcelConstants.TransportRequest, SheetName = ExcelConstants.SheetName };
        var transportRequests = await _transportService.ExportTransportRequestsData(exportToExcel, requestFilter, cancellationToken);
        return File(transportRequests.ExcelData!.ToArray(), transportRequests.ContentType, ExcelConstants.TransportRequest);
    }


    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpPost("export-driver-vehicle-to-excel")]
    [SwaggerOperation(
     Summary = "Export Transport Information to Excel",
     Description = "Generates an Excel file containing transport-related information, including drivers and vehicles. "
                 + "The exported data includes details such as driver license expiration dates, vehicle insurance validity, "
                 + "and other relevant transport details. The endpoint returns a downloadable Excel file."
   )]
    public async Task<IActionResult> ExportTransportInfo([FromBody] TransportInfoFilters transportInfoFilters, CancellationToken cancellationToken)
    {
        var exportToExcel = new ExportToExcelRequest()
        {
            FileName = ExcelConstants.DriversAndVehicles,
            SheetName = ExcelConstants.SheetName
        };

        var transportRequests = await _transportService.ExportDriverAndVehicleData(exportToExcel, transportInfoFilters, cancellationToken);

        return File(transportRequests.ExcelData!.ToArray(), transportRequests.ContentType, ExcelConstants.DriversAndVehicles);
    }


    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpPost("export-all-driver-vehicle-to-excel")]
    [SwaggerOperation(
   Summary = "Export Transport Information to Excel",
   Description = "Generates an Excel file containing all drivers and vehicles information. "
               + "The exported data includes details such as driver license expiration dates, vehicle insurance validity, "
               + "and other relevant transport details. The endpoint returns a downloadable Excel file."
 )]
    public async Task<IActionResult> ExportAllDriverInfo(CancellationToken cancellationToken)
    {
        var exportToExcel = new ExportToExcelRequest()
        {
            FileName = ExcelConstants.DriversAndVehicles,
            SheetName = ExcelConstants.SheetName
        };

        var transportRequests = await _transportService.ExportAllData(exportToExcel, cancellationToken);

        return File(transportRequests.ExcelData!.ToArray(), transportRequests.ContentType, ExcelConstants.DriversAndVehicles);
    }

    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, AdminDeAreaTrans.ReadWrite, Chofer.Read, Supervisor.Approval")]
    [HttpPost]
    [SwaggerOperation(
       Summary = "Creates a Transport Request")]
    public async Task<IActionResult> AddTransportRequest([FromBody] TransportRequestDto transportRequestDto, CancellationToken cancellationToken)
    {
        var result = await _transportService.AddTransportRequest(transportRequestDto, cancellationToken);
        return CreatedAtRoute(new { id = result.Id }, BaseResponse.Created(result));
    }

    [RoleAuthorize("Sudo.All, Solicitante.ReadWrite, AdminDeAreaTrans.ReadWrite")]
    [HttpPut("edit-request")]
    [SwaggerOperation(
        Summary = "Edit a Transport Request")]
    public async Task<IActionResult> EditTransportRequest([FromBody] EditTransportRequestDto editTransportRequestDto, CancellationToken cancellationToken)
    {
        var result = await _transportService.EditTransportRequest(editTransportRequestDto, cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }

    [RoleAuthorize("AdminDeAreaTrans.ReadWrite")]
    [HttpPatch("assign-driver-vehicle/{id}")]
    [SwaggerOperation(
        Summary = "Assigns a driver and vehicle to an existing transport request")]
    public async Task<IActionResult> AssignDriverAndVehicle([FromRoute] string id, [FromBody] AssignDriverVehicleDto assignDriverVehicleDto, CancellationToken cancellationToken)
    {
        await _transportService.AssignDriverAndVehicle(id, assignDriverVehicleDto, cancellationToken);
        return NoContent();
    }

    [Authorize]
    [HttpPost("update-expired")]
    [SwaggerOperation(
    Summary = "Updates the status of expired transport requests",
    Description = "Automatically updates the status of pending transport requests based on their departure date. " +
                  "Requests without an assigned driver or vehicle are rejected, while those with both are marked as completed."
    )]
    public async Task<IActionResult> UpdateExpiredRequestsStatuses(CancellationToken cancellationToken)
    {
        var result = await _transportService.UpdateExpiredTransportRequestsStatus(cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }



    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpPost("urgent-requests")]
    [SwaggerOperation(
   Summary = "Retrieves urgent transport requests that are still unassigned.",
   Description = "This endpoint returns all pending transport requests whose departure time falls within the “urgent” window—today after 16:00 or tomorrow before 09:00—and that have neither a driver nor a vehicle assigned. " +
        "It allows users with the Sudo.All or AdminDeAreaTrans.ReadWrite roles to quickly identify and address high-priority requests that require immediate assignment."
   )]
    public async Task<IActionResult> GetUnassignedRequestsCloseToDeparture(CancellationToken cancellationToken)
    {
        var result = await _transportFilterService.GetUnassignedRequestsCloseToDeparture(cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Chofer.Read")]
    [HttpPatch("complete-trip")]
    [SwaggerOperation(
    Summary = "Completar viaje de ida",
    Description = "Permite a los choferes, supervisores o administradores marcar como completado un viaje de transporte. " +
                  "Solo se puede completar una solicitud si está en estado 'Pendiente' o 'EnProceso'. " +
                  "Se requiere rol Sudo, Administrador de Transporte o Chofer."
)]

    public async Task<IActionResult> CompleteOrDeclineTrip([FromBody] ApproveRequestDto approvalDto, CancellationToken cancellationToken)
    {
        var result = await _transportService.CompleteTrip(approvalDto, cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }


    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Chofer.Read")]
    [HttpPatch("complete-return-trip/{requestId}")]
    [SwaggerOperation(
    Summary = "Completar viaje de regreso",
    Description = "Permite a los choferes, supervisores o administradores marcar como completado el viaje de regreso de una solicitud. " +
                  "Solo se puede completar si la solicitud está en estado 'PendienteVuelta'. " +
                  "Se requiere rol Sudo, Administrador de Transporte o Chofer."
    )]
    public async Task<IActionResult> CompleteReturnTrip([FromRoute] string requestId, CancellationToken cancellationToken)
    {
        var result = await _transportService.CompleteReturnTrip(requestId, cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }
}

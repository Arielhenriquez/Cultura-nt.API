using Apps_ADM.Application.Common.BaseResponse;
using Apps_ADM.Application.Common.ExportToExcel;
using Apps_ADM.Application.Common.Pagination;
using Apps_ADM.Application.Features.AuditLogs.Dtos;
using Apps_ADM.Application.Interfaces;
using Apps_ADM.Domain.Constants;
using Apps_ADM.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Apps_ADM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[RoleAuthorize("Sudo.All, Admin.Approval")]
public class AuditLogController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogController(IAuditLogService auditLogService) => _auditLogService = auditLogService;

    [HttpGet("paged")]
    [SwaggerOperation(
       Summary = "Get audit logs with pagination and filtering",
       Description = "Retrieves a list of audit logs, with optional filters for request type and collaborator's name."
   )]
    public async Task<IActionResult> GetAuditLogs(
       [FromQuery] PaginationQuery paginationQuery,
       [FromQuery] RequestType? requestType,
       CancellationToken cancellationToken)
    {
        var auditLogs = await _auditLogService.GetPagedLogs(paginationQuery, requestType, cancellationToken);

        return Ok(BaseResponse.Ok(auditLogs));
    }


    [HttpGet("{id}")]
    [SwaggerOperation(
    Summary = "Retrieves an audit log entry by its ID",
    Description = "This endpoint retrieves an audit log entry by its ID."
    )]
    public async Task<IActionResult> GetAuditLogById(
    string id,
    CancellationToken cancellationToken)
    {
        var result = await _auditLogService.GetAuditLogById(id, cancellationToken);
        if (result == null)
        {
            return NotFound(BaseResponse.NotFound($"Log con ID: {result.AuditLogId} no encontrado"));
        }
        return Ok(BaseResponse.Ok(result));
    }


    [HttpGet("transport/{auditLogId}")]
    [SwaggerOperation(
   Summary = "Retrieve transport request log details by AuditLog ID",
   Description = "This endpoint retrieves detailed information for a transport request associated with a specific audit log entry."
    )]
    public async Task<IActionResult> GetTransportLogsDetail(string auditLogId, CancellationToken cancellationToken)
    {
        var result = await _auditLogService.GetTransportLogsDetail(auditLogId, cancellationToken);
        if (result == null)
        {
            return NotFound(BaseResponse.NotFound($"No se encontraron detalles para el log con ID: {auditLogId}"));
        }

        return Ok(BaseResponse.Ok(result));
    }

    [HttpGet("inventory/{auditLogId}")]
    [SwaggerOperation(
    Summary = "Retrieve inventory request log details by AuditLog ID",
    Description = "This endpoint retrieves detailed information for a inventory request associated with a specific audit log entry."
    )]
    public async Task<IActionResult> GetInventoryLogDetail(string auditLogId, CancellationToken cancellationToken)
    {
        var result = await _auditLogService.GetInventoryRequestLogDetail(auditLogId, cancellationToken);
        if (result == null)
        {
            return NotFound(BaseResponse.NotFound($"No se encontraron detalles para el log con ID: {auditLogId}"));
        }

        return Ok(BaseResponse.Ok(result));
    }


    [HttpGet("discard/{auditLogId}")]
    [SwaggerOperation(
       Summary = "Retrieve discard request log details by AuditLog ID",
       Description = "This endpoint retrieves detailed information for a discard request associated with a specific audit log entry."
    )]
    public async Task<IActionResult> GetDiscardLogsDetail(string auditLogId, CancellationToken cancellationToken)
    {
        var result = await _auditLogService.GetDiscardLogsDetail(auditLogId, cancellationToken);
        if (result == null)
        {
            return NotFound(BaseResponse.NotFound($"No se encontraron detalles para el log con ID: {auditLogId}"));
        }

        return Ok(BaseResponse.Ok(result));
    }

    [HttpGet("adjustment/{auditLogId}")]
    [SwaggerOperation(
      Summary = "Retrieve adjustment log details by AuditLog ID",
      Description = "This endpoint retrieves detailed information for a adjustment request associated with a specific audit log entry."
    )]
    public async Task<IActionResult> GetAdjustmentLogsDetail(string auditLogId, CancellationToken cancellationToken)
    {
        var result = await _auditLogService.GetAdjustmentLogsDetail(auditLogId, cancellationToken);
        if (result == null)
        {
            return NotFound(BaseResponse.NotFound($"No se encontraron detalles para el log con ID: {auditLogId}"));
        }

        return Ok(BaseResponse.Ok(result));
    }


    [HttpPost("export-to-excel")]
    [SwaggerOperation(
     Summary = "Export Transport Requests to Excel",
     Description = "Generates an Excel file containing all transport request data, including collaborators, drivers, and vehicles. The endpoint returns a downloadable link for the file."
    )]
    public async Task<IActionResult> ExportTransportRequest([FromBody] ApprovedByFilters filters, CancellationToken cancellationToken)
    {
        var exportToExcel = new ExportToExcelRequest() { FileName = ExcelConstants.AllRequests, SheetName = ExcelConstants.SheetName };
        var transportRequests = await _auditLogService.ExportApprovedByRequestsData(exportToExcel, filters, cancellationToken);
        return File(transportRequests.ExcelData!.ToArray(), transportRequests.ContentType, ExcelConstants.AllRequests);
    }

    [HttpPost]
    [SwaggerOperation(
        Summary = "Creates a new audit log entry",
        Description = "This endpoint creates a new audit log entry and returns the created entry as a DTO."
    )]
    public async Task<IActionResult> AddAuditLog(
        [FromBody] CreateAuditLogDto auditLogDto,
        CancellationToken cancellationToken)
    {
        var result = await _auditLogService.AddAuditLog(auditLogDto, cancellationToken);
        return CreatedAtRoute(new { id = result.AuditLogId }, BaseResponse.Created(result));
    }
}

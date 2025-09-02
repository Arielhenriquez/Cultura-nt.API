using Apps_ADM.Application.Common.BaseResponse;
using Apps_ADM.Application.Common.Pagination;
using Apps_ADM.Application.Features.Transport.Drivers.Dtos;
using Apps_ADM.Application.Interfaces.Transport;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Apps_ADM.API.Controllers;

[Route("api/[controller]")]
[ApiController]

public class DriverController : ControllerBase
{
    private readonly IDriverService _driverService;
    private readonly ITransportFilterService _transportFilterService;
    public DriverController(IDriverService driverService, ITransportFilterService transportFilterService)
    {
        _driverService = driverService;
        _transportFilterService = transportFilterService;
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpGet("paged")]
    [SwaggerOperation(
         Summary = "Gets Paged Drivers in the database")]
    public async Task<IActionResult> GetPagedDrivers([FromQuery] PaginationQuery query, [FromQuery] bool isDeleted, CancellationToken cancellationToken)
    {
        var drivers = await _driverService.GetPagedDrivers(query, isDeleted, cancellationToken);
        return Ok(BaseResponse.Ok(drivers));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite,Solicitante.ReadWrite")]
    [HttpGet]
    [SwaggerOperation(
        Summary = "List Drivers in the database")]
    public async Task<IActionResult> ListDrivers()
    {
        var drivers = await _driverService.GetAllAsync();
        return Ok(BaseResponse.Ok(drivers));
    }


    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Solicitante.ReadWrite")]
    [HttpGet("available")]
    [SwaggerOperation(
      Summary = "Get available Drivers in the database")]
    public async Task<IActionResult> GetAvailableDrivers([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        var drivers = await _driverService.GetAvailableDrivers(query, cancellationToken);
        return Ok(BaseResponse.Ok(drivers));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Solicitante.ReadWrite")]
    [HttpGet("assigned-drivers")]
    [SwaggerOperation(
  Summary = "Get drivers assigned to a transport request")]
    public async Task<IActionResult> GetAssignedDrivers([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        var vehicle = await _transportFilterService.GetAssignedDrivers(query, cancellationToken);
        return Ok(BaseResponse.Ok(vehicle));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Chofer.Read")]
    [HttpGet("{userOid}/transport-requests")]
    [SwaggerOperation(
        Summary = "Get Drivers transport requests in the database")]
    public async Task<IActionResult> GetDriversRequests([FromRoute] string userOid, CancellationToken cancellationToken)
    {
        var drivers = await _driverService.GetDriverAssignedRequests(userOid, cancellationToken);
        return Ok(BaseResponse.Ok(drivers));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Chofer.Read")]
    [HttpGet("to-export")]
    [SwaggerOperation(
        Summary = "Get Drivers to export")]
    public async Task<IActionResult> GetDriversToExport([FromQuery] List<string> driverIds, CancellationToken cancellationToken)
    {
        var drivers = await _driverService.GetDriversToExport(driverIds, cancellationToken);
        return Ok(BaseResponse.Ok(drivers));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get a single driver by id")]
    public async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        var driver = await _driverService.GetByIdAsync(id, cancellationToken);
        return Ok(BaseResponse.Ok(driver));
    }


    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpGet("{id}/assigned-requests")]
    [SwaggerOperation(
       Summary = "Get assigned driver by id")]
    public async Task<IActionResult> GetAssignedRequestsForDriver([FromRoute] string id, CancellationToken cancellationToken)
    {
        var vehicle = await _driverService.GetActiveRequestsByDriver(id, cancellationToken);
        return Ok(BaseResponse.Ok(vehicle));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpGet("search-by-name")]
    [SwaggerOperation(
     Summary = "Get Drivers by partial name match")]
    public async Task<IActionResult> GetDriversByName([FromQuery] string? name)
    {
        var inventoryItems = await _driverService.FindDriversByName(name);
        return Ok(BaseResponse.Ok(inventoryItems));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpPost]
    [SwaggerOperation(
       Summary = "Creates a new Driver")]
    public async Task<IActionResult> AddDriver([FromBody] DriverRequestDto driverRequestDto, CancellationToken cancellationToken)
    {
        var result = await _driverService.AddAsync(driverRequestDto, cancellationToken);
        return CreatedAtRoute(new { id = result.Id }, BaseResponse.Created(result));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpPut("{id}")]
    [SwaggerOperation(
        Summary = "Updates an existing Driver")]
    public async Task<IActionResult> Put([FromRoute] string id, [FromBody] DriverRequestDto request, CancellationToken cancellationToken = default)
    {
        await _driverService.UpdateAsync(id, request, cancellationToken);
        return Ok(BaseResponse.Updated(request));
    }

    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite")]
    [HttpDelete("{id}")]
    [SwaggerOperation(
     Summary = "Deletes a driver and logs a comment explaining the reason for deletion",
     Description = "Deletes a driver resource identified by its ID and associates a provided comment as the reason for the deletion. The comment is logged for audit purposes."
     )]

    public async Task<IActionResult> DeleteWithComment([FromRoute] string id, [FromQuery] string comment, CancellationToken cancellationToken)
    {
        var deletedDriver = await _driverService.DeleteWithComment(id, comment, cancellationToken);
        return Ok(BaseResponse.Ok(deletedDriver));
    }
}

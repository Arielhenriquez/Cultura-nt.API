using Apps_ADM.Application.Common.BaseResponse;
using Apps_ADM.Application.Common.Pagination;
using Apps_ADM.Application.Features.Transport.Vehicles.Dtos;
using Apps_ADM.Application.Interfaces.Transport;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Apps_ADM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite,Solicitante.ReadWrite")]
public class VehicleController : ControllerBase
{
    private readonly IVehicleService _vehicleService;
    private readonly ITransportFilterService _transportFilterService;

    public VehicleController(IVehicleService vehicleService, ITransportFilterService transportFilterService)
    {
        _vehicleService = vehicleService;
        _transportFilterService = transportFilterService;
    }

    [HttpGet("paged")]
    [SwaggerOperation(
         Summary = "Gets Paged vehicles in the database")]
    public async Task<IActionResult> GetPagedVehicles([FromQuery] PaginationQuery query, [FromQuery] bool isDeleted, CancellationToken cancellationToken)
    {
        var pagedVehicles = await _vehicleService.GetPagedVehicles(query, isDeleted, cancellationToken);
        return Ok(BaseResponse.Ok(pagedVehicles));
    }
    [HttpGet]
    [SwaggerOperation(
        Summary = "List vehicles in the database")]
    public async Task<IActionResult> ListVehicles()
    {
        var vehicle = await _vehicleService.GetAllAsync();
        return Ok(BaseResponse.Ok(vehicle));
    }

    [HttpGet("assigned-vehicles")]
    [SwaggerOperation(
    Summary = "Get vehicles assigned to a transport request")]
    public async Task<IActionResult> GetAssignedVehicles([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        var vehicle = await _transportFilterService.GetAssignedVechicles(query, cancellationToken);
        return Ok(BaseResponse.Ok(vehicle));
    }

    [HttpGet("{id}/assigned-requests")]
    [SwaggerOperation(
        Summary = "Get assigned vehicle by id")]
    public async Task<IActionResult> GetAssignedRequestsForVehicle([FromRoute] string id, CancellationToken cancellationToken)
    {
        var vehicle = await _vehicleService.GetActiveRequestsByVehicle(id, cancellationToken);
        return Ok(BaseResponse.Ok(vehicle));
    }


    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get a single vehicle by id")]
    public async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        var vehicle = await _vehicleService.GetByIdAsync(id, cancellationToken);
        return Ok(BaseResponse.Ok(vehicle));
    }


    [RoleAuthorize("Sudo.All, AdminDeAreaTrans.ReadWrite, Solicitante.ReadWrite")]
    [HttpGet("available")]
    [SwaggerOperation(
        Summary = "Get available Vehicles in the database")]
    public async Task<IActionResult> GetAvailableVehicles([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        var Vehicles = await _vehicleService.GetAvailableVehicles(query, cancellationToken);
        return Ok(BaseResponse.Ok(Vehicles));
    }

    [HttpPost]
    [SwaggerOperation(
       Summary = "Creates a new Vehicle")]
    public async Task<IActionResult> Post([FromBody] VehicleRequestDto vehicleRequestDto, CancellationToken cancellationToken)
    {
        var result = await _vehicleService.AddAsync(vehicleRequestDto, cancellationToken);
        return CreatedAtRoute(new { id = result.Id }, BaseResponse.Created(result));
    }

    [HttpPut("{id}")]
    [SwaggerOperation(
        Summary = "Updates an existing Vehicle")]
    public async Task<IActionResult> Put([FromRoute] string id, [FromBody] VehicleRequestDto request, CancellationToken cancellationToken = default)
    {
        await _vehicleService.UpdateAsync(id, request, cancellationToken);
        return Ok(BaseResponse.Updated(request));
    }

    [HttpDelete("{id}")]
    [SwaggerOperation(
        Summary = "Deletes a Vehicle and logs a comment explaining the reason for deletion",
        Description = "Deletes a Vehicle resource identified by its ID and associates a provided comment as the reason for the deletion. The comment is logged for audit purposes."
        )]

    public async Task<IActionResult> DeleteWithComment([FromRoute] string id, [FromQuery] string comment, CancellationToken cancellationToken)
    {
        var deletedDriver = await _vehicleService.DeleteWithComment(id, comment, cancellationToken);
        return Ok(BaseResponse.Ok(deletedDriver));
    }
}

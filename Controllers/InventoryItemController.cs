using Apps_ADM.Application.Common;
using Apps_ADM.Application.Common.BaseResponse;
using Apps_ADM.Application.Common.Pagination;
using Apps_ADM.Application.Features.Inventory.InventoryItems.Dtos;
using Apps_ADM.Application.Interfaces.Inventory;
using Apps_ADM.Domain.Enums.Inventory;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Apps_ADM.API.Controllers;

[Route("api/[controller]")]
[ApiController]

public class InventoryItemController : ControllerBase
{
    private readonly IInventoryItemsService _inventoryItemsService;
    public InventoryItemController(IInventoryItemsService inventoryItemsService) =>
        _inventoryItemsService = inventoryItemsService;
    
    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite, Supervisor.Approval, Solicitante.ReadWrite")]
    [HttpGet("paged")]
    [SwaggerOperation(
      Summary = "Gets Paged Inventory items in the database")]
    public async Task<IActionResult> GetInventoryItems([FromQuery] PaginationQuery query, bool isDeleted, [FromQuery] InventoryItemStatus? itemStatus, CancellationToken cancellationToken)
    {
        var collaborators = await _inventoryItemsService.GetPagedInventoryItems(query, isDeleted, itemStatus, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpGet]
    [SwaggerOperation(
     Summary = "List Inventory Items in the database")]
    public async Task<IActionResult> GetInventoryItems()
    {
        var inventoryItems = await _inventoryItemsService.GetAllAsync();
        return Ok(BaseResponse.Ok(inventoryItems));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpGet("assigned-requests")]
    [SwaggerOperation(
        Summary = "List assigned Inventory Items to request")]
    public async Task<IActionResult> GetAssignedInventoryItems([FromQuery] PaginationQuery paginationQuery,  CancellationToken cancellationToken)
    {
        var inventoryItems = await _inventoryItemsService.GetAssignedInventoryItemsWithRequests(paginationQuery, cancellationToken);
        return Ok(BaseResponse.Ok(inventoryItems));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Solicitante.ReadWrite, Supervisor.Approval")]
    [HttpGet("search-by-name")]
    [SwaggerOperation(
     Summary = "Get Inventory Items by partial name match")]
    public async Task<IActionResult> GetInventoryItemByName([FromQuery] string? name)
    {
        var inventoryItems = await _inventoryItemsService.FindInventoryItemByName(name);
        return Ok(BaseResponse.Ok(inventoryItems));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpGet("dispatched-articles")]
    [SwaggerOperation(
        Summary = "Gets Paged Dispatched Inventory items in the database")]
    public async Task<IActionResult> GetPagedDispatchedArticles([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        var collaborators = await _inventoryItemsService.GetPagedDispatchedArticles(query, cancellationToken);
        return Ok(BaseResponse.Ok(collaborators));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite, Solicitante.ReadWrite, Supervisor.Approval")]
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get a single inventory by id")]
    public async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        var result = await _inventoryItemsService.GetByIdAsync(id, cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpPost]
    [SwaggerOperation(
       Summary = "Creates a new inventory item")]
    public async Task<IActionResult> AddInventoryItem([FromBody] InventoryItemRequestDto inventoryItemDto, CancellationToken cancellationToken)
    {
        var result = await _inventoryItemsService.AddAsync(inventoryItemDto, cancellationToken);
        return CreatedAtRoute(new { id = result.Id }, BaseResponse.Created(result));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpPut("{id}")]
    [SwaggerOperation(
        Summary = "Updates existing Inventory item")]
    public async Task<IActionResult> Put([FromRoute] string id, [FromBody] InventoryItemRequestDto request, CancellationToken cancellationToken = default)
    {
        await _inventoryItemsService.UpdateAsync(id, request, cancellationToken);
        return Ok(BaseResponse.Updated(request));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpPut("edit-unit-cost/{id}")]
    [SwaggerOperation(
    Summary = "Updates existing Inventory item quantity and unit cost")]
    public async Task<IActionResult> EditArticleUnitCost([FromRoute] string id, [FromBody] EditArticleUnitCostDto request, CancellationToken cancellationToken = default)
    {
        var result = await _inventoryItemsService.UpdateArticleUnitCost(id, request, cancellationToken);
        return Ok(BaseResponse.Ok(result));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Solicitante.ReadWrite")]
    [HttpPatch("{id}")]
    [SwaggerOperation(
    Summary = "Update the quantity of an inventory item")]
    public async Task<IActionResult> Patch([FromRoute] string id, [FromBody] UpdateArticleQuantityDto request, CancellationToken cancellationToken = default)
    {
        await _inventoryItemsService.UpdateArticleQuantity(id, request, cancellationToken);
        return Ok(BaseResponse.Updated(request));
    }

    [RoleAuthorize("Sudo.All, AdminDeArea.ReadWrite, Almacenista.ReadWrite")]
    [HttpDelete("{id}")]
    [SwaggerOperation(
         Summary = "Deletes an inventory item and logs a comment explaining the reason for deletion",
         Description = "Deletes an inventory item resource identified by its ID and associates a provided comment as the reason for the deletion. The comment is logged for audit purposes."
         )]

    public async Task<IActionResult> DeleteWithComment([FromRoute] string id, [FromQuery] string comment, CancellationToken cancellationToken)
    {
        var deletedDriver = await _inventoryItemsService.DeleteItemWithComment(id, comment, cancellationToken);
        return Ok(BaseResponse.Ok(deletedDriver));
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectArchitectureSetup.Application.DTOs;
using ProjectArchitectureSetup.Application.Services;

namespace ProjectArchitectureSetup.Api.Controllers;

[ApiController]
[Route("api/work-items")]
[Authorize]
public sealed class WorkItemsController(IWorkItemService workItemService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<WorkItemResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var response = await workItemService.ListAsync(cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    // [Authorize(Roles = ApplicationRoles.Contributor)]
    public async Task<ActionResult<WorkItemResponse>> Create(
        [FromBody] CreateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var response = await workItemService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id = response.Id }, response);
    }

    [HttpPatch("{id:guid}/complete")]
    // [Authorize(Roles = ApplicationRoles.Contributor)]
    public async Task<ActionResult<WorkItemResponse>> Complete(Guid id, CancellationToken cancellationToken)
    {
        var response = await workItemService.CompleteAsync(id, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }
}

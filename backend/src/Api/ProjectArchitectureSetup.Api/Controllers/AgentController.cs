using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectArchitectureSetup.Application.DTOs;
using ProjectArchitectureSetup.Application.Services;

namespace ProjectArchitectureSetup.Api.Controllers;

[ApiController]
[Route("api/agent")]
[Authorize]
public sealed class AgentController(IAgentWorkspaceService agentWorkspaceService) : ControllerBase
{
    [HttpGet("overview")]
    public async Task<ActionResult<McpServerOverviewResponse>> GetOverview(CancellationToken cancellationToken)
    {
        var response = await agentWorkspaceService.GetServerOverviewAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("catalog")]
    public async Task<ActionResult<IReadOnlyCollection<McpToolDefinitionResponse>>> GetCatalog(CancellationToken cancellationToken)
    {
        var response = await agentWorkspaceService.GetToolCatalogAsync(cancellationToken);
        return Ok(response);
    }

    [HttpPost("tools/invoke")]
    // [Authorize(Roles = ApplicationRoles.Contributor)]
    public async Task<ActionResult<InvokeToolResponse>> InvokeTool(
        [FromBody] InvokeToolRequest request,
        CancellationToken cancellationToken)
    {
        var response = await agentWorkspaceService.InvokeToolAsync(request, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}

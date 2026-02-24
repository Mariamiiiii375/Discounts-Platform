using Discounts.Application.GlobalSettings;
using Discounts.Application.GlobalSettings.DTOs;
using Discounts.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.API.Controllers;

[ApiController]
[Route("api/settings")]
public class GlobalSettingsController : ControllerBase
{
    private readonly IGlobalSettingsService _globalSettingsService;

    public GlobalSettingsController(IGlobalSettingsService globalSettingsService)
    {
        _globalSettingsService = globalSettingsService;
    }

   
    [HttpGet]
    [Authorize(Roles = nameof(UserRole.Administrator))]
    public async Task<IActionResult> Get(CancellationToken cancellationToken = default)
    {
        var settings = await _globalSettingsService.GetAsync(cancellationToken);
        if (settings == null)
            return NotFound(new { message = "Settings not found." });

        return Ok(settings);
    }

    
    [HttpPut]
    [Authorize(Roles = nameof(UserRole.Administrator))]
    public async Task<IActionResult> Update([FromBody] GlobalSettingsDto dto, CancellationToken cancellationToken = default)
    {
        var success = await _globalSettingsService.UpdateAsync(dto, cancellationToken);
        if (!success)
            return BadRequest(new { message = "Settings not found or invalid data." });

        return NoContent();
    }
}

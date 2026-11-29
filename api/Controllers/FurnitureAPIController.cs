using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;
//TODO bring back after autorization is done (demo 9) --> [Authorize] 
[ApiController]
[Route("api/furniture")]

public class FurnitureAPIController : ControllerBase
{
    // dependency injection - controller looks to interface service files
    private readonly IFurnitureService _furnitureService;
    private readonly ILogger<FurnitureAPIController> _logger;

    public FurnitureAPIController(IFurnitureService furnitureService, ILogger<FurnitureAPIController> logger)
    {
        _furnitureService = furnitureService;
        _logger = logger;
    }

    [HttpGet("scene")]
    public async Task<IActionResult> GetScene()
    {
        if (!int.TryParse(User.FindFirst("studentId")?.Value, out var studentId))
            return Unauthorized();
            
        var scene = await _furnitureService.GetSceneAsync(studentId);
        return Ok(scene);
    }
}
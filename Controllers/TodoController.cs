using Microsoft.AspNetCore.Mvc;
using MySimpleBackend.Services;
using MySimpleBackend.Models;

namespace MySimpleBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly INotionService _notionService;

    // This is dependency injection. System will use NotionService automatically
    public TodoController(INotionService notionService)
    {
        _notionService = notionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<NotionTask>>> GetAll()
    {
        var tasks = await _notionService.ReadDbAsync();

        if (tasks == null || tasks.Count == 0) 
        {
            return NotFound("Currently no data in Notion database");
        }
        return Ok(tasks);
    }
}
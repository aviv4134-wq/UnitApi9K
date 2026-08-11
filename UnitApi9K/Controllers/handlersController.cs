using Microsoft.AspNetCore.Mvc;
using UnitApi9K.Repositores;

namespace UnitApi9K.Controllers;

[ApiController]
[Route("api/[controller]")]
public class handlersController : ControllerBase
{
    private readonly IRepositoryHandler _repo;

    public handlersController(IRepositoryHandler repo)
    {
        _repo = repo;
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteHandler(int id)
    {
        bool isDelted = await _repo.DeleteHandler(id);
        if (isDelted == false) return NotFound();
        return NoContent();
    
    }

}

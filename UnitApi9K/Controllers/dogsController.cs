using Microsoft.AspNetCore.Mvc;

namespace UnitApi9K.Controllers;


[ApiController]
[Route("api/[controller]")]
public class dogsController : ControllerBase
{
    private readonly IRepositoresDogs _repo;

    public dogsController(IRepositoresDogs repo)
    {
        _repo = repo;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DogDetialsOnly>> GetById(int id)
    {
        var dog = await _repo.GetDogByIdAsync(id);
        if (dog == null) return NotFound();
        return Ok(dog);
    }
}

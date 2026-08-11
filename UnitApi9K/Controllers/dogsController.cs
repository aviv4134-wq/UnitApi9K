using Microsoft.AspNetCore.Mvc;
using UnitApi9K.Dto;
using UnitApi9K.excaptions;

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

    [HttpPost]
    public async Task<ActionResult<DogDetialsOnly>> CreateDog(PostDogReq newDog)
    {
        try
        {
            var dog = await _repo.CreateDogAsync(newDog);

            return CreatedAtAction(nameof(GetById), new { id = dog.Id }, dog);
        }
        catch (ExceptionDateTime ex)
        {
            return BadRequest("date time must be in the past");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using UnitApi9K.Dto;
using UnitApi9K.excaptions;
using UnitApi9K.Repositores;

namespace UnitApi9K.Controllers;

[ApiController]
[Route("api/[controller]")]
public class training_sessionsController : ControllerBase
{
    private readonly IRepositoryTrainingSessions _repo;

    public training_sessionsController(IRepositoryTrainingSessions repo)
    {
        _repo = repo;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PostTrainningSessionRespond>> GetById(int id)
    {
        var resoult = await _repo.GetTrainingSessionById(id);
        if (resoult == null) return NotFound();
        return resoult;
    }





    [HttpPost]
    public async Task<ActionResult<PostTrainningSessionRespond>> CreateDog(PostTrainnigSessionReq newTrainingSession)
    {
        try
        {
            var trainingSession = await _repo.CreateTraininigSessionAsync(newTrainingSession);

            return CreatedAtAction(nameof(GetById), new { id = trainingSession.Id }, trainingSession);
        }
        catch (ExceptionDateTime)
        {
            return BadRequest("error date time must be in the past or at prasent");
        }
        catch (ExseptionNotFound)
        {
            return BadRequest("error the dog not found");

        }
        catch (ExseptionDogRetaierd)
        {
            return BadRequest("error the dog is retierd");
        }
    }

    [HttpGet("detailed")]
    public async Task<ActionResult<TrainingSessionDetailsDto>> GetTrainingSessionsDeitails()
    {
        return Ok(await _repo.GetTrainingSessionDetailsAsync());
    }

    [HttpGet("paged")]
    public  async Task<ActionResult<TrainingPagesDto>> GetPageTrainings([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1) return BadRequest();
        if (pageSize < 5 || pageSize > 50) return BadRequest();

        return Ok(await _repo.GetPageAsync(page,pageSize));
    }
}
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

    [HttpPost]
    public async Task<ActionResult<PostTrainningSessionRespond>> CreateDog(PostTrainnigSessionReq newTrainingSession)
    {
        try
        {
            var dog = await _repo.CreateTraininigSessionAsync(newTrainingSession);

            return Ok(dog);
        }
        catch (ExceptionDateTime)
        {
            return BadRequest("date time must be in the past or at prasent");
        }
        catch (ExseptionNotFound)
        {
            return BadRequest("the dog not found");

        }
        catch (ExseptionDogRetaierd)
        {
            return BadRequest(" the dog is retierd");
        }
    }

    [HttpGet("detailed")]
    public async Task<ActionResult<TrainingSessionDetailsDto>> GetTrainingSessionsDeitails()
    {
        return Ok(await _repo.GetTrainingSessionDetailsAsync());
    }
}
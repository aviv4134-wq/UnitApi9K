using Microsoft.EntityFrameworkCore;
using UnitApi9K.Dto;
using UnitApi9K.excaptions;
using UnitApi9K.Models;

namespace UnitApi9K
{
    public class TrainingSessionsRepository : IRepositoryTrainingSessions
    {
        private UnitApplicationContext _context;

        public TrainingSessionsRepository(UnitApplicationContext context)
        {
            _context = context;
        }








        public async Task<PostTrainningSessionRespond> CreateTraininigSessionAsync(PostTrainnigSessionReq newSessionTrainng)
        {
            if (newSessionTrainng.SessionDate > DateTime.UtcNow) throw new ExceptionDateTime();

            var dog = await _context.Dogs.FirstOrDefaultAsync(d => d.Id == newSessionTrainng.dogId);
            if (dog == null) throw new ExseptionNotFound();
            if (dog.Status == "Retired") throw new ExseptionDogRetaierd();

            bool passesd = false;
            if (newSessionTrainng.PerformanceScore >= 75) passesd = true;

            var trainingSession = new TrainingSession
            {
                dogId = newSessionTrainng.dogId,
                DurationMinutes = newSessionTrainng.DurationMinutes,
                SessionDate = newSessionTrainng.SessionDate,
                Evaluator = newSessionTrainng.Evaluator,
                PerformanceScore = newSessionTrainng.PerformanceScore,
                Passed = passesd,
                TrainingType = newSessionTrainng.TrainingType,
            };

            await _context.TrainingSessions.AddAsync(trainingSession);
            await _context.SaveChangesAsync();

            var resoult = new PostTrainningSessionRespond
            {
                Id = trainingSession.Id,
                dogId = newSessionTrainng.dogId,
                DurationMinutes = newSessionTrainng.DurationMinutes,
                SessionDate = newSessionTrainng.SessionDate,
                Evaluator = newSessionTrainng.Evaluator,
                PerformanceScore = newSessionTrainng.PerformanceScore,
                Passed = passesd,
                TrainingType = newSessionTrainng.TrainingType,

            };

            return resoult;
        }


        public async Task<IEnumerable<TrainingSessionDetailsDto>> GetTrainingSessionDetailsAsync()
        {

            var trainingSessions = _context.TrainingSessions.Select(t => new TrainingSessionDetailsDto
            {
                Id = t.Id,
                DurationMinutes = t.DurationMinutes,
                SessionDate = t.SessionDate,
                Evaluator = t.Evaluator,
                Passed = t.Passed,
                TrainingType = t.TrainingType,
                PerformanceScore = t.PerformanceScore,

                DogSpecialty = t.dog.Specialty,
                DogName = t.dog.Name,
                FullNameHandeler = t.dog.Handler.FullName

            });

            return await trainingSessions.ToListAsync();
        }

    }
   
}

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

        public async Task<PostTrainningSessionRespond?> GetTrainingSessionById(int trainingSessionid)
        {
            var trainingSession = await _context.TrainingSessions.FirstOrDefaultAsync(t => t.Id == trainingSessionid);
            if (trainingSession == null) return null;

            var resoult = new PostTrainningSessionRespond
            {
                Id = trainingSession.Id,
                dogId = trainingSession.dogId,
                DurationMinutes = trainingSession.DurationMinutes,
                SessionDate = trainingSession.SessionDate,
                Evaluator = trainingSession.Evaluator,
                Passed = trainingSession.Passed,
                PerformanceScore = trainingSession.PerformanceScore,
                TrainingType = trainingSession.TrainingType
            };

            return resoult;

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

        public async Task<IEnumerable<TrainingPagesDto>> GetPageAsync(int page, int pageSize)
        {


            var totalTrainings = await _context.TrainingSessions.CountAsync();

            var resoult = await _context.TrainingSessions.OrderByDescending(t => t.SessionDate)
                 .Skip((page - 1) * pageSize)
                 .Take(page)
                 .Select(d => new TrainingPagesDto
                 {
                     Id = d.Id,
                     DogName = d.dog.Name,
                     SessionDate = d.SessionDate,
                     PerformanceScore = d.PerformanceScore,

                     totalTrainings = totalTrainings,
                     pageSize = pageSize,
                     currnerPage = page,
                     totalPages = totalTrainings
                 }).ToListAsync();

            return  resoult;
           




        }


    }

}

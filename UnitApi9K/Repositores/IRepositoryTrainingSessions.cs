using UnitApi9K.Dto;

namespace UnitApi9K
{
    public interface IRepositoryTrainingSessions
    {


        public Task<PostTrainningSessionRespond> CreateTraininigSessionAsync(PostTrainnigSessionReq newSessionTrainng);

        public Task<PostTrainningSessionRespond?> GetTrainingSessionById(int trainingSessionid);

        public Task<IEnumerable<TrainingSessionDetailsDto>> GetTrainingSessionDetailsAsync();

        public Task<IEnumerable<TrainingPagesDto>> GetPageAsync(int page, int pageSize);




    }
}

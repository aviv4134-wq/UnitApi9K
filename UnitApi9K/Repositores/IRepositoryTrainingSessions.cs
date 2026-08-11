using UnitApi9K.Dto;

namespace UnitApi9K
{
    public interface IRepositoryTrainingSessions
    {


        public Task<PostTrainningSessionRespond> CreateTraininigSessionAsync(PostTrainnigSessionReq newSessionTrainng);

        public Task<IEnumerable<TrainingSessionDetailsDto>> GetTrainingSessionDetailsAsync();

    }
}

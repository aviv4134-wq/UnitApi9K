using UnitApi9K.Dto;

namespace UnitApi9K
{
    public interface IRepositoryTrainingSessions
    {


        public Task<PostTrainningSessionRespond> CreateTraininigSessionAsync(PostTrainnigSessionReq newSessionTrainng);


    }
}

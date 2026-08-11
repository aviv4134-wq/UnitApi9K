using UnitApi9K.Dto;

namespace UnitApi9K
{
    public interface IRepositoresDogs
    {

        public Task<DogDetialsOnly> CreateDogAsync(PostDogReq newDog);

        public Task<DogDetialsOnly?> GetDogByIdAsync(int dogId);

        public Task<IEnumerable<DogsFilterRes>> GetDogsByFilterAsync(string? specialty, string? status);

        public Task<IEnumerable<DogsHandelerDto>> GetDogsWithHandelerAsync();

        public Task<IEnumerable<PerformanceSummeryDogsDto>> GetPerfoemenceSummery();

        



    }
}

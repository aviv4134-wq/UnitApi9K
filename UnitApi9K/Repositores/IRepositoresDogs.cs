using UnitApi9K.Dto;

namespace UnitApi9K
{
    public interface IRepositoresDogs
    {

        public Task<DogDetialsOnly> CreateDogAsync(PostDogReq newDog);

        public Task<DogDetialsOnly?> GetDogByIdAsync(int dogId);

        public Task<IEnumerable<DogsFilterRes>> GetDogsByFilter(string? specialty, string? status);



    }
}

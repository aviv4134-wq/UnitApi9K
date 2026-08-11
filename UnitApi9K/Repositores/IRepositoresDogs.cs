using UnitApi9K.Dto;

namespace UnitApi9K
{
    public interface IRepositoresDogs
    {

        public Task<DogDetialsOnly> CreateDogAsync(PostDogReq newDog);

        public Task<DogDetialsOnly?> GetDogByIdAsync(int dogId);



    }
}

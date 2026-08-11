namespace UnitApi9K
{
    public interface IRepositoresDogs
    {



        public Task<DogDetialsOnly?> GetDogByIdAsync(int dogId);
    }
}

using Microsoft.EntityFrameworkCore;

namespace UnitApi9K.Repositores
{
    public class DogsRepository : IRepositoresDogs
    {
        private UnitApplicationContext _context;

        public DogsRepository(UnitApplicationContext context)
        {
            _context = context;
        }
        public async Task<DogDetialsOnly?> GetDogByIdAsync(int dogId)
        {
            var dog = await _context.Dogs.FirstOrDefaultAsync(d => d.Id == dogId);
            if (dog == null) return null;

            return new DogDetialsOnly
            {
                Id = dog.Id,
                Name = dog.Name,
                Breed = dog.Breed,
                DateOfBirth = dog.DateOfBirth,
                MicrochipId = dog.MicrochipId,
                Specialty = dog.Specialty,
                Status = dog.Status

            };
        }


    }
}

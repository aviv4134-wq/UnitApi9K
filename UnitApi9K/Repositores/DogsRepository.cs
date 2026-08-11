using Microsoft.EntityFrameworkCore;
using UnitApi9K.Dto;
using UnitApi9K.excaptions;
using UnitApi9K.Models;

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

        public async Task<DogDetialsOnly> CreateDogAsync(PostDogReq newDog)
        {
            if (newDog.DateOfBirth >= DateTime.UtcNow) throw new ExceptionDateTime();

            if (string.IsNullOrEmpty( newDog.Status) || string.IsNullOrWhiteSpace(newDog.Status))
                {
                newDog.Status = "InTraining";

                }

            var dog = new Dog
            {
                Breed = newDog.Breed,
                DateOfBirth = newDog.DateOfBirth,
                MicrochipId = newDog.MicrochipId,
                Name = newDog.Name,
                Specialty = newDog.Specialty,
                Status = newDog.Status,

            };
           await _context.Dogs.AddAsync(dog);
           await _context.SaveChangesAsync();
           return await GetDogByIdAsync(dog.Id);
        }


    }
}

using Microsoft.EntityFrameworkCore;
using System.Collections.Immutable;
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

        public async Task<IEnumerable< DogsFilterRes>> GetDogsByFilterAsync(string? specialty, string? status)
        {
            var dogs =  _context.Dogs.AsQueryable();
            string[] specilies = ["ExplosiveDetection", "NarcoticsDetection", "Tracking", "Attack", "Search"];
            string[] statuses = ["Active", "InTraining", "Retired"];

            if (status != null)
            {
                if (statuses.Contains(status))
                {
                    dogs = dogs.Where(d => d.Status == status);

                }
                else
                {
                    throw new ExceptionStatusNotExists();
                }

            }
            if (specialty != null)
            {
                if (specilies.Contains(specialty))
                {
                    dogs = dogs.Where(d => d.Specialty == specialty);
                }
                else
                {
                    throw new ExceptionSpecieltyNotExists();
                }
                
            }
            var resoult = dogs.Select(d => new DogsFilterRes
            {
                Id = d.Id,
                Breed = d.Breed,
                Name = d.Name,
                Specialty = d.Specialty,
                Status = d.Status
            });
            
            
            return await resoult.ToListAsync();

            
        }

        public async Task<IEnumerable<DogsHandelerDto>> GetDogsWithHandelerAsync()
        {
            var dogs = _context.Dogs.Select( d => new DogsHandelerDto
            {
                Id = d.Id,
                Breed = d.Breed,
                Name = d.Name,
                Specialty = d.Specialty,
                Status = d.Status,
                
                FullNameHandeler = d.Handler.FullName ,
                RankHandeler = d.Handler.Rank
            });

            return await dogs.ToListAsync();

        
        }

        public async Task<IEnumerable<PerformanceSummeryDogsDto>> GetPerfoemenceSummery()
        {
            var dogs = _context.Dogs.Select(d => new PerformanceSummeryDogsDto
            {
                Id = d.Id,
                Name = d.Name,
                Specialty = d.Specialty,
                TrainingSessionsCount = d.TrainingSessions.Count(),
                PerformanceScoreAvrage = d.TrainingSessions.Select(t => t.PerformanceScore).Average()
           

            });

            return await dogs.ToListAsync();
        }


    }
}

using System.ComponentModel.DataAnnotations;

namespace UnitApi9K.Dto
{
    public class TrainingSessionDetailsDto
    {
        public int Id { get; set; }


        public DateTime SessionDate { get; set; }

        

        public int DurationMinutes { get; set; }

        

        public string TrainingType { get; set; } = string.Empty;

        

        public int PerformanceScore { get; set; }


        public bool Passed { get; set; }

       
        public string Evaluator { get; set; } = string.Empty;

        public string DogName { get; set; } = string.Empty;

        public string DogSpecialty { get; set; } = string.Empty;

        public string? FullNameHandeler { get; set; } = string.Empty;
    }
}

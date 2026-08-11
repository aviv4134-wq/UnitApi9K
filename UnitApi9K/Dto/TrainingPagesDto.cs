using System.ComponentModel.DataAnnotations;

namespace UnitApi9K.Dto
{
    public class TrainingPagesDto
    {
        public int Id { get; set; }


        public DateTime SessionDate { get; set; }

        public int PerformanceScore { get; set; }

        public string DogName { get; set; } = string.Empty;

        public int totalTrainings { get; set; }

        public int currnerPage { get; set; }

        public int pageSize { get; set; }

        public int totalPages { get; set; }


    }
}

using System.ComponentModel.DataAnnotations;

namespace UnitApi9K.Dto
{
    public class PostTrainnigSessionReq
    {
        public DateTime SessionDate { get; set; }

        

        public int DurationMinutes { get; set; }

        

        public string TrainingType { get; set; } = string.Empty;

        

        public int PerformanceScore { get; set; }


      
        public string Evaluator { get; set; } = string.Empty;

        public int dogId { get; set; }
    }
}

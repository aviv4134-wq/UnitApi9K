namespace UnitApi9K.Dto
{
    public class PostTrainningSessionRespond
    {
        public int Id { get; set; }
        public DateTime SessionDate { get; set; }



        public int DurationMinutes { get; set; }



        public string TrainingType { get; set; } = string.Empty;



        public int PerformanceScore { get; set; }



        public string Evaluator { get; set; } = string.Empty;

        public int dogId { get; set; }

        public bool Passed { get; set; }
    }
}

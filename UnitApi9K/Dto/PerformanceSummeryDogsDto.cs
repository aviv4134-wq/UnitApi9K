namespace UnitApi9K.Dto
{
    public class PerformanceSummeryDogsDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Specialty { get; set; } = string.Empty;

        public int TrainingSessionsCount { get; set; } = 0;

        public double? PerformanceScoreAvrage { get; set; } = null;
    }
}

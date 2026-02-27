namespace _3_VitourProject.Dtos.ReviewDtos
{
    public class ReviewSummaryDto
    {
        public double OverallAverage { get; set; }
        public double KonforAverage { get; set; }
        public double TemizlikAverage { get; set; }
        public double KonumAverage { get; set; }
        public double FiyatPerformansAverage { get; set; }
        public string AiSummary { get; set; }
        public int TotalReviews { get; set; }
    }
}

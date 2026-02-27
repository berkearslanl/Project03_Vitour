namespace _3_VitourProject.Services.ClaudeAI
{
    public interface IClaudeAIService
    {
        Task<ReviewCategoryScores> AnalyzeReviewAsync(string reviewText, int generalScore);
        Task<string> GenerateReviewSummaryAsync(List<string> reviewTexts);
        
        public class ReviewCategoryScores
        {
            public double KonforScore { get; set; }
            public double TemizlikScore { get; set; }
            public double KonumScore { get; set; }
            public double FiyatPerformansScore { get; set; }
        }
    }

}

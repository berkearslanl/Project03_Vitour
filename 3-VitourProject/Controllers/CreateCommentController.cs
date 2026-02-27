using _3_VitourProject.Dtos.ReviewDtos;
using _3_VitourProject.Services.ClaudeAI;
using _3_VitourProject.Services.ReviewServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.Controllers
{
    public class CreateCommentController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IClaudeAIService _claudeAIService;

        public CreateCommentController(IReviewService reviewService, IClaudeAIService claudeAIService)
        {
            _reviewService = reviewService;
            _claudeAIService = claudeAIService;
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(CreateReviewDto createReviewDto)
        {
            if (ModelState.IsValid)
            {
                createReviewDto.ReviewDate = DateTime.Now;
                createReviewDto.Status = true;

                // Claude AI ile kategori puanlarını otomatik belirle
                try
                {
                    var categoryScores = await _claudeAIService.AnalyzeReviewAsync(
                        createReviewDto.Detail,
                        createReviewDto.Score
                    );

                    createReviewDto.KonforScore = categoryScores.KonforScore;
                    createReviewDto.TemizlikScore = categoryScores.TemizlikScore;
                    createReviewDto.KonumScore = categoryScores.KonumScore;
                    createReviewDto.FiyatPerformansScore = categoryScores.FiyatPerformansScore;
                }
                catch
                {
                    // AI başarısız olursa genel skoru kullan
                    createReviewDto.KonforScore = createReviewDto.Score;
                    createReviewDto.TemizlikScore = createReviewDto.Score;
                    createReviewDto.KonumScore = createReviewDto.Score;
                    createReviewDto.FiyatPerformansScore = createReviewDto.Score;
                }

                await _reviewService.CreateReviewAsync(createReviewDto);
                return RedirectToAction("TourDetail", "Tour", new { id = createReviewDto.TourId });
            }

            return RedirectToAction("TourDetail", "Tour", new { id = createReviewDto.TourId });
        }

    }
}

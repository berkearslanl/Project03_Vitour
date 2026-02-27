using _3_VitourProject.Dtos.ReviewDtos;
using _3_VitourProject.Services.ReviewServices;
using _3_VitourProject.Services.TourServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.Controllers
{
    public class AdminCommentController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly ITourService _tourService;

        public AdminCommentController(IReviewService reviewService, ITourService tourService)
        {
            _reviewService = reviewService;
            _tourService = tourService;
        }

        public async Task<IActionResult> CommentList()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            var tours = await _tourService.GetAllTourAsync(); // mevcut tour servisi

            var tourDict = tours.ToDictionary(t => t.TourId, t => t.Title);

            foreach (var r in reviews)
            {
                r.TourName = !string.IsNullOrWhiteSpace(r.TourId) && tourDict.ContainsKey(r.TourId)
                    ? tourDict[r.TourId]
                    : "—";
            }

            return View(reviews);
        }
        [HttpGet]
        public IActionResult AddReview()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddReview(CreateReviewDto createReviewDto)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            return View();
        }

    }
}

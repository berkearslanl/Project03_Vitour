using _3_VitourProject.Services.ReviewServices;
using _3_VitourProject.Services.TourServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.Controllers
{
    public class TourController : Controller
    {
        private readonly ITourService _tourService;
        private readonly IReviewService _reviewService;

        public TourController(ITourService tourService, IReviewService reviewService)
        {
            _tourService = tourService;
            _reviewService = reviewService;
        }

        public IActionResult TourList()
        {
            return View();
        }
        public async Task<IActionResult> TourDetail(string id)
        {
            var values =await _tourService.GetTourByIdAsync(id);
            var reviewSummary = await _reviewService.GetReviewSummaryByTourIdAsync(id);
            ViewBag.ReviewSummary = reviewSummary;
            ViewBag.id = id;
            return View(values);
        }
    }
}

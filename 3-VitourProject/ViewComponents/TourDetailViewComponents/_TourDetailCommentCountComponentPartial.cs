using _3_VitourProject.Services.ReviewServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.ViewComponents.TourDetailViewComponents
{
    public class _TourDetailCommentCountComponentPartial:ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _TourDetailCommentCountComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            var value = await _reviewService.GetSelectedIdReviewsAsync(id);
            ViewBag.count = value.Count;
            return View();
        }
    }
}

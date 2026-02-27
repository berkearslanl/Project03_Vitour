using _3_VitourProject.Services.ReviewServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.ViewComponents.TourDetailViewComponents
{
    public class _TourDetailCommentListComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _TourDetailCommentListComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }
        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            var values = await _reviewService.GetSelectedIdReviewsAsync(id);
            ViewBag.count=values.Count;
            ViewBag.id = id;

            return View(values);
        }
    }
}

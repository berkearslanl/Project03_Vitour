using _3_VitourProject.Dtos.ReviewDtos;
using Microsoft.AspNetCore.Mvc;

namespace _3_VitourProject.ViewComponents.TourDetailViewComponents
{
    public class _TourDetailAddCommentComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke(string id)
        {
            var model = new CreateReviewDto { TourId = id };
            return View(model);
        }
    }
}

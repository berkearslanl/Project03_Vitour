using _3_VitourProject.Services.TourPlanService;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.ViewComponents.TourDetailViewComponents
{
    public class _TourDetailPlanComponentPartial:ViewComponent
    {
        private readonly ITourPlanService _tourPlanService;

        public _TourDetailPlanComponentPartial(ITourPlanService tourPlanService)
        {
            _tourPlanService = tourPlanService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            var tourPlans = await _tourPlanService.GetTourPlansByTourIdAsync(id);
            ViewBag.TourPlans = tourPlans;
            return View();
        }
    }
}

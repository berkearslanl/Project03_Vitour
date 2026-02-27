using _3_VitourProject.Services.TourServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.ViewComponents.TourDetailViewComponents
{
    public class _TourDetailAboutTourComponentPartial:ViewComponent
    {
        private readonly ITourService _tourService;

        public _TourDetailAboutTourComponentPartial(ITourService tourService)
        {
            _tourService = tourService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            ViewBag.id = id;
            var value = await _tourService.GetTourByIdAsync(id);
            return View(value);
        }
    }
}

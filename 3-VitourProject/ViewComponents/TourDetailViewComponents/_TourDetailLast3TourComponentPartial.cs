using _3_VitourProject.Services.TourServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.ViewComponents.TourDetailViewComponents
{
    public class _TourDetailLast3TourComponentPartial:ViewComponent
    {
        private readonly ITourService _tourService;

        public _TourDetailLast3TourComponentPartial(ITourService tourService)
        {
            _tourService = tourService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _tourService.GetLast3TourAsync();
            return View(values);
        }
    }
}

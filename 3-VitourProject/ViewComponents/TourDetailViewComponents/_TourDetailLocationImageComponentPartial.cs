using _3_VitourProject.Services.TourServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.ViewComponents.TourDetailViewComponents
{
    public class _TourDetailLocationImageComponentPartial:ViewComponent
    {
        private readonly ITourService _tourService;

        public _TourDetailLocationImageComponentPartial(ITourService tourService)
        {
            _tourService = tourService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            var values = await _tourService.GetTourByIdAsync(id);
            return View(values);
        }
    }
}

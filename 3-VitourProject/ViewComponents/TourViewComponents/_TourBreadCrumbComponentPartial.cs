using Microsoft.AspNetCore.Mvc;

namespace _3_VitourProject.ViewComponents.TourViewComponents
{
    public class _TourBreadCrumbComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

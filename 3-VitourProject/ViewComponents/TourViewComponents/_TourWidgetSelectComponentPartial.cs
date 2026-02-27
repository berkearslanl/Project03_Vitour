using Microsoft.AspNetCore.Mvc;

namespace _3_VitourProject.ViewComponents.TourViewComponents
{
    public class _TourWidgetSelectComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

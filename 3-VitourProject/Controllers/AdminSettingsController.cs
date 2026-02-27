using Microsoft.AspNetCore.Mvc;

namespace _3_VitourProject.Controllers
{
    public class AdminSettingsController : Controller
    {
        public IActionResult Settings()
        {
            return View();
        }
    }
}

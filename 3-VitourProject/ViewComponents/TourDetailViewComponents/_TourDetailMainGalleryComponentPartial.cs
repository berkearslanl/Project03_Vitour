using _3_VitourProject.Services.GalleryService;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.ViewComponents.TourDetailViewComponents
{
    public class _TourDetailMainGalleryComponentPartial:ViewComponent
    {
        private readonly IGalleryService _galleryService;

        public _TourDetailMainGalleryComponentPartial(IGalleryService galleryService)
        {
            _galleryService = galleryService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            var values = await _galleryService.GetSelectedIdAllImagesAsync(id);
            return View(values);
        }
    }
}

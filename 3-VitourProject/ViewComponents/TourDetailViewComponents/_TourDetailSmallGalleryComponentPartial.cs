using _3_VitourProject.Services.GalleryService;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.ViewComponents.TourDetailViewComponents
{
    public class _TourDetailSmallGalleryComponentPartial:ViewComponent
    {
        private readonly IGalleryService _galleryService;

        public _TourDetailSmallGalleryComponentPartial(IGalleryService galleryService)
        {
            _galleryService = galleryService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string id)
        {
            var values = await _galleryService.Get2SelectedIdImagesAsync(id);
            return View(values);
        }
    }
}

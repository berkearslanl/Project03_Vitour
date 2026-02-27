using _3_VitourProject.Dtos.GalleryDtos;
using _3_VitourProject.Dtos.TourDtos;
using _3_VitourProject.Entities;
using _3_VitourProject.Services.GalleryService;
using _3_VitourProject.Services.TourServices;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace _3_VitourProject.Controllers
{
    public class AdminGalleryController : Controller
    {
        private readonly IGalleryService _galleryService;
        private readonly ITourService _tourService;

        public AdminGalleryController(IGalleryService galleryService, ITourService tourService)
        {
            _galleryService = galleryService;
            _tourService = tourService;
        }

        public async Task<IActionResult> GalleryList()
        {
            var values = await _galleryService.GetAllImagesAsync();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateGallery()
        {
            ViewBag.Tours = _tourService.GetAll()
    .Select(t => new SelectListItem { Value = t.TourId, Text = t.Title })
    .ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateGallery(CreateGalleryDto createGalleryDto)
        {
            await _galleryService.CreateImagesAsync(createGalleryDto);
            return RedirectToAction("GalleryList");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateGallery(string id)
        {
            var value = await _galleryService.GetImagesByIdAsync(id);
            ViewBag.Tours = _tourService.GetAll()
        .Select(t => new SelectListItem
        {
            Value = t.TourId,
            Text = t.Title,
            Selected = t.TourId == value.TourId  // mevcut turu seçili getirir
        }).ToList();
            return View(value);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateGallery(UpdateGalleryDto updateGalleryDto)
        {
            await _galleryService.UpdateImagesAsync(updateGalleryDto);
            return RedirectToAction("GalleryList");
        }
        public async Task<IActionResult> DeleteGallery(string id)
        {
            await _galleryService.DeleteImagesAsync(id);
            return RedirectToAction("GalleryList");
        }
    }
}

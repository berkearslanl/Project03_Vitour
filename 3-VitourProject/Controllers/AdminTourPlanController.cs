using _3_VitourProject.Dtos.TourPlanDtos;
using _3_VitourProject.Services.TourPlanService;
using _3_VitourProject.Services.TourServices;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace _3_VitourProject.Controllers
{
    public class AdminTourPlanController : Controller
    {
        private readonly ITourPlanService _tourPlanService;
        private readonly ITourService _tourService;
        private readonly IMapper _mapper;

        public AdminTourPlanController(ITourPlanService tourPlanService, ITourService tourService, IMapper mapper)
        {
            _tourPlanService = tourPlanService;
            _tourService = tourService;
            _mapper = mapper;
        }

        // Liste — belirli bir tura ait planlar
        public async Task<IActionResult> Index(string tourId)
        {
            ViewBag.TourId = tourId;
            var tours = await _tourService.GetAllTourAsync();
            ViewBag.Tours = tours;
            var plans = string.IsNullOrEmpty(tourId)
                ? await _tourPlanService.GetAllTourPlanAsync()
                : await _tourPlanService.GetTourPlansByTourIdAsync(tourId);
            return View(plans);
        }

        // Oluştur
        [HttpGet]
        public async Task<IActionResult> Create(string tourId)
        {
            // Tur listesini dropdown için çek
            var tours = await _tourService.GetAllTourAsync();
            ViewBag.Tours = tours;
            ViewBag.SelectedTourId = tourId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTourPlanDto dto)
        {
            await _tourPlanService.CreateTourPlanAsync(dto);
            return RedirectToAction("Index", new { tourId = dto.TourId });
        }

        // Güncelle
        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var value = await _tourPlanService.GetTourPlanByIdAsync(id);
            var tours = await _tourService.GetAllTourAsync();
            ViewBag.Tours = tours;

            // GetTourPlanByIdDto → UpdateTourPlanDto manuel map
            var dto = new UpdateTourPlanDto
            {
                TourPlanId = value.TourPlanId,
                DayNumber = value.DayNumber,
                DayTitle = value.DayTitle,
                Description = value.Description,
                TourId = value.TourId
            };
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateTourPlanDto dto)
        {
            await _tourPlanService.UpdateTourPlanAsync(dto);
            return RedirectToAction("Index", new { tourId = dto.TourId });
        }

        // Sil
        public async Task<IActionResult> Delete(string id, string tourId)
        {
            await _tourPlanService.DeleteTourPlanAsync(id);
            return RedirectToAction("Index", new { tourId });
        }
    }
}

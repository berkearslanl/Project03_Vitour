using _3_VitourProject.Services.ReservationService;
using _3_VitourProject.Services.TourServices;
using Microsoft.AspNetCore.Mvc;

namespace _3_VitourProject.Controllers
{
    public class AdminReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly ITourService _tourService;

        public AdminReservationController(IReservationService reservationService, ITourService tourService)
        {
            _reservationService = reservationService;
            _tourService = tourService;
        }

        public async Task<IActionResult> ReservationList()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();
            var tours = await _tourService.GetAllTourAsync();

            // TourName'i join ile doldur
            foreach (var r in reservations)
            {
                r.TourName = tours.FirstOrDefault(t => t.TourId == r.TourId)?.Title ?? "—";
            }

            return View(reservations);
        }

        public async Task<IActionResult> DeleteReservation(string id)
        {
            await _reservationService.DeleteReservationAsync(id);
            return RedirectToAction("ReservationList");
        }
    }
}

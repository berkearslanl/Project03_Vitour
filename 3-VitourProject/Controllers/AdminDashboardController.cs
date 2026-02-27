using _3_VitourProject.Dtos.DashboardDtos;
using _3_VitourProject.Services.ReservationService;
using _3_VitourProject.Services.ReviewServices;
using _3_VitourProject.Services.TourServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _3_VitourProject.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly ITourService _tourService;
        private readonly IReservationService _reservationService;
        private readonly IReviewService _reviewService;

        public AdminDashboardController(ITourService tourService, IReservationService reservationService, IReviewService reviewService)
        {
            _tourService = tourService;
            _reservationService = reservationService;
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            var tours = await _tourService.GetAllTourAsync();
            var reservations = await _reservationService.GetAllReservationsAsync();
            var reviews = await _reviewService.GetAllReviewsAsync();

            // TourName join
            foreach (var r in reservations)
                r.TourName = tours.FirstOrDefault(t => t.TourId == r.TourId)?.Title ?? "—";

            // En çok rezervasyon alan turlar (Top 5)
            var topTours = reservations
                .GroupBy(r => r.TourId)
                .Select(g =>
                {
                    var tour = tours.FirstOrDefault(t => t.TourId == g.Key);
                    return new TopTourDto
                    {
                        TourId = g.Key,
                        Title = tour?.Title ?? "—",
                        CoverImageUrl = tour?.CoverImageUrl ?? "",
                        Capacity = tour?.Capacity ?? 0,
                        ReservationCount = g.Count(),
                        TotalPerson = g.Sum(r => r.PersonCount),
                        TotalRevenue = g.Sum(r => r.TotalPrice)
                    };
                })
                .OrderByDescending(t => t.ReservationCount)
                .Take(5)
                .ToList();

            var dto = new DashboardDto
            {
                TotalTours = tours.Count,
                ActiveTours = tours.Count(t => t.IsStatus),
                TotalReservations = reservations.Count,
                TotalRevenue = reservations.Sum(r => r.TotalPrice),
                TotalReviews = reviews.Count,
                AverageScore = reviews.Any() ? Math.Round(reviews.Average(r => r.Score), 1) : 0,
                TopTours = topTours,
                LastReservations = reservations.OrderByDescending(r => r.ReservationDate).Take(5).ToList(),
                LastReviews = reviews.OrderByDescending(r => r.ReviewDate).Take(5).ToList()
            };

            return View(dto);
        }
    }
}

using _3_VitourProject.Dtos.ReservationDtos;
using _3_VitourProject.Dtos.ReviewDtos;

namespace _3_VitourProject.Dtos.DashboardDtos
{
    public class DashboardDto
    {
        public int TotalTours { get; set; }
        public int ActiveTours { get; set; }
        public int TotalReservations { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalReviews { get; set; }
        public double AverageScore { get; set; }

        public List<TopTourDto> TopTours { get; set; } = new();
        public List<ResultReservationDto> LastReservations { get; set; } = new();
        public List<ResultReviewDto> LastReviews { get; set; } = new();
    }
}

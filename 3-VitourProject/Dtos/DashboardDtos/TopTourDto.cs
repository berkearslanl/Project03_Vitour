namespace _3_VitourProject.Dtos.DashboardDtos
{
    public class TopTourDto
    {
        public string TourId { get; set; }
        public string Title { get; set; }
        public string CoverImageUrl { get; set; }
        public int ReservationCount { get; set; }
        public int TotalPerson { get; set; }
        public decimal TotalRevenue { get; set; }
        public int Capacity { get; set; }
    }
}

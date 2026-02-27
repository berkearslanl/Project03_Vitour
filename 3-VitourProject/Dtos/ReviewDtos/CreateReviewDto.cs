namespace _3_VitourProject.Dtos.ReviewDtos
{
    public class CreateReviewDto
    {
        public string NameSurname { get; set; }
        public string Detail { get; set; }
        public int Score { get; set; }
        public DateTime ReviewDate { get; set; }
        public bool Status { get; set; }
        public string TourId { get; set; }

        // AI tarafından otomatik doldurulacak
        public double KonforScore { get; set; }
        public double TemizlikScore { get; set; }
        public double KonumScore { get; set; }
        public double FiyatPerformansScore { get; set; }

    }
}

namespace _3_VitourProject.Dtos.ReservationDtos
{
    public class CreateReservationDto
    {
        public string NameSurname { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public int PersonCount { get; set; }
        public decimal TotalPrice { get; set; } //personcount * liste fiyatı

        public string TourId { get; set; }
    }
}

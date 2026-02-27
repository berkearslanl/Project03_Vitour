namespace _3_VitourProject.Dtos.TourPlanDtos
{
    public class GetTourPlanByIdDto
    {
        public string TourPlanId { get; set; }
        public int DayNumber { get; set; }
        public string DayTitle { get; set; }
        public string Description { get; set; }

        public string TourId { get; set; }
    }
}

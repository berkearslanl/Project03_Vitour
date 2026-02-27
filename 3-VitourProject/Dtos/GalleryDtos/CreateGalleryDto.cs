using _3_VitourProject.Entities;

namespace _3_VitourProject.Dtos.GalleryDtos
{
    public class CreateGalleryDto
    {
        public string ImageUrl { get; set; }

        public string TourId { get; set; }
        public string TourName { get; set; }
    }
}

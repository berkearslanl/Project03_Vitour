using _3_VitourProject.Entities;

namespace _3_VitourProject.Dtos.GalleryDtos
{
    public class GetGalleryByIdDto
    {
        public string GalleryId { get; set; }
        public string ImageUrl { get; set; }

        public string TourId { get; set; }
        public string TourName { get; set; }
    }
}

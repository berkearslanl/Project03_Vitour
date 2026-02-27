using _3_VitourProject.Dtos.GalleryDtos;
using _3_VitourProject.Dtos.ReviewDtos;

namespace _3_VitourProject.Services.GalleryService
{
    public interface IGalleryService
    {
        Task<List<ResultGalleryDto>> GetAllImagesAsync();
        Task<List<ResultGalleryDto>> Get2SelectedIdImagesAsync(string id);
        Task<List<ResultGalleryDto>> GetSelectedIdAllImagesAsync(string id);
        Task<GetGalleryByIdDto> GetImagesByIdAsync(string id);
        Task CreateImagesAsync(CreateGalleryDto createGalleryDto);
        Task UpdateImagesAsync(UpdateGalleryDto updateGalleryDto);
        Task DeleteImagesAsync(string id);
    }
}

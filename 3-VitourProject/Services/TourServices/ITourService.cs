using _3_VitourProject.Dtos.TourDtos;

namespace _3_VitourProject.Services.TourServices
{
    public interface ITourService
    {
        Task<List<ResultTourDto>> GetAllTourAsync();
        Task<List<ResultTourDto>> GetActiveTourAsync();
        Task<List<ResultTourDto>> GetLast3TourAsync();

        Task CreateTourAsync(CreateTourDto createTourDto);

        Task UpdateTourAsync(UpdateTourDto updateTourDto);

        Task DeleteTourAsync(string id);

        Task<GetTourByIdDto> GetTourByIdAsync(string id);
        List<ResultTourDto> GetAll();

        Task<(List<ResultTourDto> Tours, int TotalCount)> GetPagedActiveToursAsync(int page, int pageSize);
    }
}

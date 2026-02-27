using _3_VitourProject.Dtos.TourPlanDtos;

namespace _3_VitourProject.Services.TourPlanService
{
    public interface ITourPlanService
    {
        Task<List<ResultTourPlanDto>> GetAllTourPlanAsync();
        Task<List<ResultTourPlanDto>> GetTourPlansByTourIdAsync(string tourId);
        Task<GetTourPlanByIdDto> GetTourPlanByIdAsync(string id);
        Task CreateTourPlanAsync(CreateTourPlanDto dto);
        Task UpdateTourPlanAsync(UpdateTourPlanDto dto);
        Task DeleteTourPlanAsync(string id);
    }
}

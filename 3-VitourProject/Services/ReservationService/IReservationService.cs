using _3_VitourProject.Dtos.ReservationDtos;

namespace _3_VitourProject.Services.ReservationService
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllReservationsAsync();
        Task<ResultReservationDto> GetReservationByIdAsync(string id);
        Task<string> CreateReservationAsync(CreateReservationDto dto, decimal tourPrice);
        Task DeleteReservationAsync(string id);

        Task<int> GetTotalPersonCountByTourIdAsync(string tourId);
    }
}

using _3_VitourProject.Dtos.ReviewDtos;

namespace _3_VitourProject.Services.ReviewServices
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task<List<ResultReviewDto>> GetSelectedIdReviewsAsync(string id);//tura ait yorumları görme
        Task<GetReviewByIdDto> GetReviewByIdAsync(string id);
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task DeleteReviewAsync(string id);
        Task<ReviewSummaryDto> GetReviewSummaryByTourIdAsync(string tourId);
    }
}

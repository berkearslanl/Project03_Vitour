using _3_VitourProject.Dtos.ReviewDtos;
using _3_VitourProject.Entities;
using _3_VitourProject.Services.ClaudeAI;
using _3_VitourProject.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace _3_VitourProject.Services.ReviewServices
{
    public class ReviewService : IReviewService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IClaudeAIService _claudeAIService;

        public ReviewService(IMapper mapper, IDatabaseSettings _databaseSettings, IClaudeAIService claudeAIService)
        {
            var client = new MongoClient(_databaseSettings.ConnectionString);
            var database = client.GetDatabase(_databaseSettings.DatabaseName);
            _reviewCollection = database.GetCollection<Review>(_databaseSettings.ReviewCollectionName);
            _mapper = mapper;
            _claudeAIService = claudeAIService;
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var values = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(values);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<GetReviewByIdDto> GetReviewByIdAsync(string id)
        {
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetReviewByIdDto>(value);
        }

        public async Task<ReviewSummaryDto> GetReviewSummaryByTourIdAsync(string tourId)
        {
            var reviews = await _reviewCollection
        .Find(x => x.TourId == tourId && x.Status == true)
        .ToListAsync();

            if (!reviews.Any())
                return new ReviewSummaryDto();

            var summary = new ReviewSummaryDto
            {
                TotalReviews = reviews.Count,
                OverallAverage = Math.Round(reviews.Average(r => r.Score), 1),
                KonforAverage = Math.Round(reviews.Average(r => r.KonforScore), 1),
                TemizlikAverage = Math.Round(reviews.Average(r => r.TemizlikScore), 1),
                KonumAverage = Math.Round(reviews.Average(r => r.KonumScore), 1),
                FiyatPerformansAverage = Math.Round(reviews.Average(r => r.FiyatPerformansScore), 1)
            };

            // AI Özet - son 20 yorumu al (token limiti için)
            var reviewTexts = reviews
                .OrderByDescending(r => r.ReviewDate)
                .Take(20)
                .Select(r => r.Detail)
                .ToList();

            summary.AiSummary = await _claudeAIService.GenerateReviewSummaryAsync(reviewTexts);

            return summary;

        }

        public async Task<List<ResultReviewDto>> GetSelectedIdReviewsAsync(string id)
        {
            var values = await _reviewCollection.Find(x => x.TourId==id).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var values = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, values);
        }
    }
}

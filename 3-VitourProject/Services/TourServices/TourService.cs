using _3_VitourProject.Dtos.TourDtos;
using _3_VitourProject.Entities;
using _3_VitourProject.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace _3_VitourProject.Services.TourServices
{
    public class TourService : ITourService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Tour> _tourCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<Gallery> _galleryCollection;
        public TourService(IMapper mapper, IDatabaseSettings _databaseSetting)
        {
            var client = new MongoClient(_databaseSetting.ConnectionString);
            var database = client.GetDatabase(_databaseSetting.DatabaseName);
            _tourCollection = database.GetCollection<Tour>(_databaseSetting.TourCollectionName);
            _reviewCollection = database.GetCollection<Review>(_databaseSetting.ReviewCollectionName);
            _galleryCollection = database.GetCollection<Gallery>(_databaseSetting.GalleryCollectionName);
            _mapper = mapper;
        }

        public async Task CreateTourAsync(CreateTourDto createTourDto)
        {
            var value = _mapper.Map<Tour>(createTourDto);
            await _tourCollection.InsertOneAsync(value);
        }

        public async Task DeleteTourAsync(string id)
        {
            await _tourCollection.DeleteOneAsync(x => x.TourId == id);
        }

        public async Task<List<ResultTourDto>> GetActiveTourAsync()
        {
            var values = await _tourCollection.Find(x => x.IsStatus == true).ToListAsync();
            return _mapper.Map<List<ResultTourDto>>(values);
        }

        public List<ResultTourDto> GetAll()
        {
            var tours = _tourCollection.Find(_ => true).ToList();

            return tours.Select(t => new ResultTourDto
            {
                TourId = t.TourId,
                Title = t.Title,
                Description = t.Description,
                Price = t.Price,
                DayCount = t.DayCount,
                Capacity = t.Capacity,
                Badge = t.Badge,
                IsStatus = t.IsStatus,
                CoverImageUrl = t.CoverImageUrl
            }).ToList();
        }

        public async Task<List<ResultTourDto>> GetAllTourAsync()
        {
            var values = await _tourCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultTourDto>>(values);
        }

        public async Task<List<ResultTourDto>> GetLast3TourAsync()
        {
            var values = await _tourCollection.Find(x => true).SortByDescending(x => x.TourId).Limit(3).ToListAsync();
            return _mapper.Map<List<ResultTourDto>>(values);
        }

        public async Task<(List<ResultTourDto> Tours, int TotalCount)> GetPagedActiveToursAsync(int page, int pageSize)
        {
            var filter = Builders<Tour>.Filter.Eq(t => t.IsStatus, true);
            var totalCount = (int)await _tourCollection.CountDocumentsAsync(filter);

            var tours = await _tourCollection
                .Find(filter)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();

            // Tüm galeri ve review'ları tek sorguda çek (N+1 önlemi)
            var tourIds = tours.Select(t => t.TourId).ToList();

            var galleryFilter = Builders<Gallery>.Filter.In(g => g.TourId, tourIds);
            var galleries = await _galleryCollection.Find(galleryFilter).ToListAsync();

            var reviewFilter = Builders<Review>.Filter.In(r => r.TourId, tourIds);
            var reviews = await _reviewCollection.Find(reviewFilter).ToListAsync();

            // TourId'ye göre grupla (hızlı lookup için)
            var galleryCountMap = galleries
                .GroupBy(g => g.TourId)
                .ToDictionary(g => g.Key, g => g.Count());

            var reviewCountMap = reviews
                .GroupBy(r => r.TourId)
                .ToDictionary(r => r.Key, r => r.Count());

            // DTO'ya map et
            var result = tours.Select(t => new ResultTourDto
            {
                TourId = t.TourId,
                Title = t.Title,
                Description = t.Description,
                LongDescription = t.LongDescription,
                CoverImageUrl = t.CoverImageUrl,
                Badge = t.Badge,
                DayCount = t.DayCount,
                Capacity = t.Capacity,
                Price = t.Price,
                IsStatus = t.IsStatus,
                LocationImageUrl = t.LocationImageUrl,
                LocationTitle = t.LocationTitle,
                LocationDescription = t.LocationDescription,
                GalleryCount = galleryCountMap.GetValueOrDefault(t.TourId, 0),
                ReviewCount = reviewCountMap.GetValueOrDefault(t.TourId, 0)
            }).ToList();

            return (result, totalCount);
        }

        public async Task<GetTourByIdDto> GetTourByIdAsync(string id)
        {
            var value = await _tourCollection.Find(x => x.TourId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetTourByIdDto>(value);
        }

        public async Task UpdateTourAsync(UpdateTourDto updateTourDto)
        {
            var value = _mapper.Map<Tour>(updateTourDto);
            await _tourCollection.FindOneAndReplaceAsync(x => x.TourId == updateTourDto.TourId, value);
        }
    }
}

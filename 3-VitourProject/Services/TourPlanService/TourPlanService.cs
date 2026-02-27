using _3_VitourProject.Dtos.TourPlanDtos;
using _3_VitourProject.Entities;
using _3_VitourProject.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace _3_VitourProject.Services.TourPlanService
{
    public class TourPlanService : ITourPlanService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<TourPlan> _tourPlanCollection;

        public TourPlanService(IMapper mapper,IDatabaseSettings _databaseSettings)
        {
            var client = new MongoClient(_databaseSettings.ConnectionString);
            var database = client.GetDatabase(_databaseSettings.DatabaseName);
            _tourPlanCollection = database.GetCollection<TourPlan>(_databaseSettings.TourPlanCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultTourPlanDto>> GetAllTourPlanAsync()
        {
            var values = await _tourPlanCollection.Find(_ => true).ToListAsync();
            return _mapper.Map<List<ResultTourPlanDto>>(values);
        }

        public async Task<List<ResultTourPlanDto>> GetTourPlansByTourIdAsync(string tourId)
        {
            var values = await _tourPlanCollection
                .Find(x => x.TourId == tourId)
                .SortBy(x => x.DayNumber)
                .ToListAsync();
            return _mapper.Map<List<ResultTourPlanDto>>(values);
        }

        public async Task<GetTourPlanByIdDto> GetTourPlanByIdAsync(string id)
        {
            var value = await _tourPlanCollection.Find(x => x.TourPlanId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetTourPlanByIdDto>(value);
        }

        public async Task CreateTourPlanAsync(CreateTourPlanDto dto)
        {
            var value = _mapper.Map<TourPlan>(dto);
            await _tourPlanCollection.InsertOneAsync(value);
        }

        public async Task UpdateTourPlanAsync(UpdateTourPlanDto dto)
        {
            var value = _mapper.Map<TourPlan>(dto);
            await _tourPlanCollection.FindOneAndReplaceAsync(x => x.TourPlanId == dto.TourPlanId, value);
        }

        public async Task DeleteTourPlanAsync(string id)
        {
            await _tourPlanCollection.DeleteOneAsync(x => x.TourPlanId == id);
        }
    }
}

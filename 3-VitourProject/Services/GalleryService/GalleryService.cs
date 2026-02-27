using _3_VitourProject.Dtos.GalleryDtos;
using _3_VitourProject.Entities;
using _3_VitourProject.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace _3_VitourProject.Services.GalleryService
{
    public class GalleryService : IGalleryService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Gallery> _galleryCollection;
        private readonly IMongoCollection<Tour> _tourCollection;
        public GalleryService(IMapper mapper, IDatabaseSettings _databaseSettings)
        {
            var client = new MongoClient(_databaseSettings.ConnectionString);
            var database = client.GetDatabase(_databaseSettings.DatabaseName);
            _galleryCollection = database.GetCollection<Gallery>(_databaseSettings.GalleryCollectionName);
            _tourCollection = database.GetCollection<Tour>(_databaseSettings.TourCollectionName);
            _mapper = mapper;
        }

        public async Task CreateImagesAsync(CreateGalleryDto createGalleryDto)
        {
            var value = _mapper.Map<Gallery>(createGalleryDto);
            await _galleryCollection.InsertOneAsync(value);
        }

        public async Task DeleteImagesAsync(string id)
        {
            await _galleryCollection.DeleteOneAsync(x=>x.GalleryId==id);
        }

        public async Task<List<ResultGalleryDto>> GetAllImagesAsync()
        {
            var galeries = await _galleryCollection.Find(x => true).ToListAsync();
            var tours = await _tourCollection.Find(x => true).ToListAsync();

            var tourDict = tours.ToDictionary(x => x.TourId, x => x.Title);

            return galeries.Select(g => new ResultGalleryDto
            {
                GalleryId = g.GalleryId,
                ImageUrl = g.ImageUrl,
                TourId = g.TourId,
                TourName = !string.IsNullOrWhiteSpace(g.TourId) && tourDict.ContainsKey(g.TourId)
                            ? tourDict[g.TourId]
                            : "—"
            }).ToList();
        }

        public async Task<GetGalleryByIdDto> GetImagesByIdAsync(string id)
        {
            var value = await _galleryCollection.Find(x => x.GalleryId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetGalleryByIdDto>(value);
        }

        public async Task<List<ResultGalleryDto>> Get2SelectedIdImagesAsync(string id)
        {
            var values = await _galleryCollection.Find(x => x.TourId == id).Limit(2).ToListAsync();
            return _mapper.Map<List<ResultGalleryDto>>(values);   
        }

        public async Task UpdateImagesAsync(UpdateGalleryDto updateGalleryDto)
        {
            var value = _mapper.Map<Gallery>(updateGalleryDto);
            await _galleryCollection.FindOneAndReplaceAsync(x => x.GalleryId == updateGalleryDto.GalleryId, value);
        }

        public async Task<List<ResultGalleryDto>> GetSelectedIdAllImagesAsync(string id)
        {
            var values = await _galleryCollection.Find(x => x.TourId == id).ToListAsync();
            return _mapper.Map<List<ResultGalleryDto>>(values);
        }
    }
}

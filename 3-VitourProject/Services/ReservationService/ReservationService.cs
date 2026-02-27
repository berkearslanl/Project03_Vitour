using _3_VitourProject.Dtos.ReservationDtos;
using _3_VitourProject.Entities;
using _3_VitourProject.Settings;
using AutoMapper;
using MongoDB.Driver;

namespace _3_VitourProject.Services.ReservationService
{
    public class ReservationService : IReservationService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Reservation> _reservationCollection;

        public ReservationService(IMapper mapper, IDatabaseSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _reservationCollection = database.GetCollection<Reservation>(settings.ReservationCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
        {
            var values = await _reservationCollection.Find(_ => true).ToListAsync();
            return _mapper.Map<List<ResultReservationDto>>(values);
        }

        public async Task<ResultReservationDto> GetReservationByIdAsync(string id)
        {
            var value = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();
            return _mapper.Map<ResultReservationDto>(value);
        }

        public async Task<string> CreateReservationAsync(CreateReservationDto dto, decimal tourPrice)
        {
            var reservation = _mapper.Map<Reservation>(dto);
            reservation.ReservationDate = DateTime.Now;
            reservation.TotalPrice = dto.PersonCount * tourPrice;
            reservation.ReservationCode = "VT-" + DateTime.Now.Year + "-" + new Random().Next(1000, 9999);
            await _reservationCollection.InsertOneAsync(reservation);
            return reservation.ReservationCode;
        }

        public async Task DeleteReservationAsync(string id)
        {
            await _reservationCollection.DeleteOneAsync(x => x.ReservationId == id);
        }

        public async Task<int> GetTotalPersonCountByTourIdAsync(string tourId)
        {
            var reservations = await _reservationCollection
        .Find(r => r.TourId == tourId)
        .ToListAsync();
            return reservations.Sum(r => r.PersonCount);
        }
    }
}

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace _3_VitourProject.Entities
{
    public class Review
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReviewId { get; set; }
        public string NameSurname { get; set; }
        public string Detail { get; set; }
        public int Score { get; set; }
        public DateTime ReviewDate { get; set; }
        public bool Status { get; set; }
        public string TourId { get; set; }

        // AI tarafından otomatik doldurulacak kategori puanları
        public double KonforScore { get; set; }
        public double TemizlikScore { get; set; }
        public double KonumScore { get; set; }
        public double FiyatPerformansScore { get; set; }
    }
}
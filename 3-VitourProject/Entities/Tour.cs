using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace _3_VitourProject.Entities
{
    public class Tour
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TourId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string LongDescription { get; set; }
        public string CoverImageUrl { get; set; }
        public string Badge { get; set; }
        public int DayCount { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public bool IsStatus { get; set; }
        public string LocationImageUrl { get; set; }
        public string LocationTitle { get; set; }
        public string LocationDescription { get; set; }

    }
}

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace _3_VitourProject.Entities
{
    public class Category
    {
        [BsonId] //primary key ataması
        [BsonRepresentation(BsonType.ObjectId)] //string olarak guid id tutmak için
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool CategoryStatus { get; set; }
    }
}

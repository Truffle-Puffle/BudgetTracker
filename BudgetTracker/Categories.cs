
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BudgetTracker
{
    public class Categories
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("userId")]
        public ObjectId UserId { get; set; }

        [BsonElement("categoryName")]
        public string CategoryName { get; set; }

        [BsonElement("type")]
        public string Type { get; set; }

        [BsonElement("isDefault")]
        public bool IsDefault { get; set; }
    }
}

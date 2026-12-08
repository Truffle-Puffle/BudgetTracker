
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace BudgetTracker
{
    public class CategoryBudgets
    {
        [BsonId]
        public ObjectId Id { get; set; }

        // The user who owns this category budget
        [BsonElement("userId")]
        public ObjectId UserId { get; set; }

        // Identifies the category from the Categories collection
        [BsonElement("categoryId")]
        public ObjectId CategoryId { get; set; }

        // The maximum amount allowed for this category
        [BsonElement("limitAmount")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal LimitAmount { get; set; }

        // The month and year this budget applies to
        [BsonElement("month")]
        public int Month { get; set; }

        [BsonElement("year")]
        public int Year { get; set; }

        // When this category budget was created
        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}

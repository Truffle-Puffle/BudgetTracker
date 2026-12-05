using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetTracker
{
    public class BudgetItems
    {
        [BsonId]
        public string Id { get; set; }

        [BsonElement("budgetId")]
        public string BudgetId { get; set; }

        [BsonElement("itemId")]
        public string ItemId { get; set; }

        [BsonElement("itemName")]
        public string ItemName { get; set; }

        [BsonElement("itemAmount")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal ItemAmount { get; set; }

        [BsonElement("itemPrice")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal ItemPrice { get; set; }

        [BsonElement("scheduledDate")]
        public DateTime ScheduledDate { get; set; }
    }
}

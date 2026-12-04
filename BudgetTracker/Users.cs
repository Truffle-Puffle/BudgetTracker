
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace BudgetTracker
{
    public class Users
    {
        [BsonId]
        public ObjectId Id { get; set; }


        [BsonElement("name")]
        public string Name { get; set; }


        [BsonElement("LastName")]
        public string LastName { get; set; }


        [BsonElement("MiddleInitial")]
        public string MiddleInitial { get; set; }


        [BsonElement("Birthday")]
        public string Birthday { get; set; }

        [BsonElement("Gender")]
        public string Gender { get; set; }


        [BsonElement("Status")]
        public string Status { get; set; }


        [BsonElement("email")]
        public string Email { get; set; }

        [BsonElement("currency")]
        public string Currency { get; set; }


        [BsonElement("passwordHash")]
        public string PasswordHash { get; set; }


      
        [BsonElement("Role")]
        public string Role { get; set; }


        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

       
    }
}

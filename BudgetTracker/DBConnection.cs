using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace BudgetTracker
{
    public class DBConnection
    {
        private MongoClient client;
        private IMongoDatabase database;

        public DBConnection()
        {
            string connectionString = "mongodb+srv://xandraheily_db_user:<hUddJ6qCRJ2u8KUu>@cluster0.osmf8bs.mongodb.net/";

            client = new MongoClient(connectionString);
            database = client.GetDatabase("BudgetTrackerDB");

            User = database.GetCollection<Users>("Users");
        }

        public IMongoDatabase GetDatabase()
        {
            return database;
        }
        
        public IMongoCollection<Users> User { get; }
    
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                await database.RunCommandAsync<BsonDocument>(
                    new BsonDocument("ping", 1)
                );

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
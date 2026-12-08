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
        public IMongoCollection<Users> User { get; }
        public IMongoCollection<Transaction> Transactions { get; }
        public IMongoCollection<Budgets> Budgets { get; }
        public IMongoCollection<BudgetItems> BudgetItems { get; }
        public IMongoCollection<Savings> Savings { get; }
        public IMongoCollection<Categories> Categories { get; }
        public IMongoCollection<CategoryBudgets> CategoryBudgets { get; }

        // Constructor for the DBConnection class that initializes the MongoDB client, database, and collections
        public DBConnection()
        {
            string connectionString = "mongodb+srv://heilyjoy_123:Cutesiheilyjoy_12345@cluster0.osmf8bs.mongodb.net/";

            client = new MongoClient(connectionString);
            database = client.GetDatabase("BudgetTrackerDB");

            User = database.GetCollection<Users>("Users");
            Transactions = database.GetCollection<Transaction>("Transactions");
            Budgets = database.GetCollection<Budgets>("Budgets");
            BudgetItems = database.GetCollection<BudgetItems>("BudgetItems");
            Savings = database.GetCollection<Savings>("Savings");
            Categories = database.GetCollection<Categories>("Categories");
            CategoryBudgets = database.GetCollection<CategoryBudgets>("CategoryBudgets");
        }

        public IMongoDatabase GetDatabase()
        {
            return database;
        }
        
        public async Task<bool> TestConnectionAsync()
        {
            await database.RunCommandAsync<BsonDocument>(
        new BsonDocument("ping", 1));

            return true;
        }
    }
}
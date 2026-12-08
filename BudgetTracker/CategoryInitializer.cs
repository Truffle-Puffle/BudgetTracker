
using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;

namespace BudgetTracker
{
    public static class CategoryInitializer
    {
        public static void EnsureDefaultCategories()
        {
            DBConnection db = new DBConnection();

            // Define the default Income categories
            var defaultCategories = new List<Categories>
            {
                // Income
                new Categories { CategoryName = "Salary", Type = "Income", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Allowance", Type = "Income", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Business", Type = "Income", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Freelance", Type = "Income", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Gift", Type = "Income", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Other", Type = "Income", IsDefault = true, UserId = ObjectId.Empty },

                // Expense
                new Categories { CategoryName = "Food", Type = "Expense", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Transportation", Type = "Expense", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Bills", Type = "Expense", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Shopping", Type = "Expense", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Entertainment", Type = "Expense", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Health", Type = "Expense", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Education", Type = "Expense", IsDefault = true, UserId = ObjectId.Empty },
                new Categories { CategoryName = "Other", Type = "Expense", IsDefault = true, UserId = ObjectId.Empty }
            };

            // Retrieve the default categories already saved in MongoDB
            var existingCategories = db.Categories
                .Find(c => c.IsDefault == true)
                .ToList();

            // Find categories that are not yet saved
            var missingCategories = defaultCategories
                .Where(newCategory => !existingCategories.Any(existing =>
                    existing.CategoryName == newCategory.CategoryName &&
                    existing.Type == newCategory.Type))
                .ToList();

            // Insert only missing categories
            if (missingCategories.Count > 0)
            {
                db.Categories.InsertMany(missingCategories);
            }
        }
    }
}

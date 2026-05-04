using System.Collections.Generic;
using FastServePOS.Models;

namespace FastServePOS.Repositories
{
    public sealed class CategoryRepository : BaseRepository
    {
        public IList<Category> GetAll()
        {
            var items = new List<Category>();
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT Id AS CategoryId, Name AS CategoryName, IsActive FROM Categories ORDER BY Name;";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Category
                        {
                            CategoryId = ReadInt(reader, "CategoryId"),
                            CategoryName = ReadString(reader, "CategoryName"),
                            IsActive = ReadBool(reader, "IsActive")
                        });
                    }
                }
            }

            return items;
        }

        public void Save(Category category)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = category.CategoryId == 0
                    ? "INSERT INTO Categories(Name, IsActive) VALUES(@Name, @IsActive);"
                    : "UPDATE Categories SET Name = @Name, IsActive = @IsActive WHERE Id = @Id;";
                command.Parameters.AddWithValue("@Id", category.CategoryId);
                command.Parameters.AddWithValue("@Name", category.CategoryName);
                command.Parameters.AddWithValue("@IsActive", category.IsActive ? 1 : 0);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int categoryId)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM Categories WHERE Id = @Id;";
                command.Parameters.AddWithValue("@Id", categoryId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}

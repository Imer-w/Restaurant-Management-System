using System.Collections.Generic;
using FastServePOS.Models;

namespace FastServePOS.Repositories
{
    public sealed class ProductRepository : BaseRepository
    {
        public IList<Product> GetAll(string searchText, int? categoryId, bool onlyActive)
        {
            var items = new List<Product>();
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT p.Id AS ProductId,
       p.Name AS ProductName,
       IFNULL(p.Barcode, '') AS Barcode,
       p.Price AS UnitPrice,
       p.VAT AS VatPercent,
       p.CategoryId,
       c.Name AS CategoryName,
       p.SendToKitchen,
       p.IsActive
FROM Products p
INNER JOIN Categories c ON c.Id = p.CategoryId
WHERE (@SearchText = '' OR p.Name LIKE '%' || @SearchText || '%' OR IFNULL(p.Barcode, '') LIKE '%' || @SearchText || '%')
  AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
  AND (@OnlyActive = 0 OR p.IsActive = 1)
ORDER BY c.Name, p.Name;";
                command.Parameters.AddWithValue("@SearchText", searchText ?? string.Empty);
                command.Parameters.AddWithValue("@CategoryId", (object)categoryId ?? System.DBNull.Value);
                command.Parameters.AddWithValue("@OnlyActive", onlyActive ? 1 : 0);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Product
                        {
                            ProductId = ReadInt(reader, "ProductId"),
                            ProductName = ReadString(reader, "ProductName"),
                            Barcode = ReadString(reader, "Barcode"),
                            UnitPrice = ReadDecimal(reader, "UnitPrice"),
                            VatPercent = ReadDecimal(reader, "VatPercent"),
                            CategoryId = ReadInt(reader, "CategoryId"),
                            CategoryName = ReadString(reader, "CategoryName"),
                            SendToKitchen = ReadBool(reader, "SendToKitchen"),
                            IsActive = ReadBool(reader, "IsActive")
                        });
                    }
                }
            }

            return items;
        }

        public void Save(Product product)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = product.ProductId == 0
                    ? @"INSERT INTO Products(Name, Barcode, Price, VAT, CategoryId, SendToKitchen, IsActive)
                        VALUES(@Name, @Barcode, @Price, @VAT, @CategoryId, @SendToKitchen, @IsActive);"
                    : @"UPDATE Products
                        SET Name = @Name,
                            Barcode = @Barcode,
                            Price = @Price,
                            VAT = @VAT,
                            CategoryId = @CategoryId,
                            SendToKitchen = @SendToKitchen,
                            IsActive = @IsActive
                        WHERE Id = @Id;";
                command.Parameters.AddWithValue("@Id", product.ProductId);
                command.Parameters.AddWithValue("@Name", product.ProductName);
                command.Parameters.AddWithValue("@Barcode", DbNullIfEmpty(product.Barcode));
                command.Parameters.AddWithValue("@Price", product.UnitPrice);
                command.Parameters.AddWithValue("@VAT", product.VatPercent);
                command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
                command.Parameters.AddWithValue("@SendToKitchen", product.SendToKitchen ? 1 : 0);
                command.Parameters.AddWithValue("@IsActive", product.IsActive ? 1 : 0);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int productId)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM Products WHERE Id = @Id;";
                command.Parameters.AddWithValue("@Id", productId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}

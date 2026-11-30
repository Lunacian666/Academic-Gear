using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BusinessLogic.Database;

namespace BusinessLogic.Repository
{
    public sealed class ProductInfo
    {
        public int Id { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int Quantity { get; set; }
    }

    public sealed class CategoryInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public override string ToString() { return Name; }
    }

    public class ProductRepo
    {
        private const string ProductColumns = @"
SELECT p.Id, p.ProductCode, p.ProductName, p.CategoryId,
       c.CategoryName, p.SupplierId, p.Price, p.Quantity,
       p.UnitOfMeasure, s.SupplierName, p.CostPrice
FROM dbo.tblProducts p
INNER JOIN dbo.tblCategories c ON c.Id = p.CategoryId
LEFT JOIN dbo.tblSuppliers s ON s.Id = p.SupplierId";

        public List<CategoryInfo> GetCategories()
        {
            var categories = new List<CategoryInfo>();
            using (var con = LocalDatabase.CreateConnection())
            using (var cmd = new SqlCommand("SELECT Id, CategoryName FROM dbo.tblCategories ORDER BY CategoryName", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        categories.Add(new CategoryInfo { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                }
            }
            return categories;
        }

        public DataTable GetSuppliers()
        {
            var suppliers = new DataTable();
            using (var con = LocalDatabase.CreateConnection())
            using (var adapter = new SqlDataAdapter("SELECT Id, SupplierName FROM dbo.tblSuppliers ORDER BY SupplierName", con))
                adapter.Fill(suppliers);
            return suppliers;
        }

        public List<ProductInfo> GetProducts(string search = "", int? categoryId = null)
        {
            var products = new List<ProductInfo>();
            string query = ProductColumns + @"
WHERE (@search = N'' OR p.ProductName LIKE N'%' + @search + N'%'
       OR p.ProductCode LIKE N'%' + @search + N'%')
  AND (@categoryId IS NULL OR p.CategoryId = @categoryId)
ORDER BY p.ProductName, p.Id;";
            using (var con = LocalDatabase.CreateConnection())
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@search", SqlDbType.NVarChar, 100).Value = (search ?? "").Trim();
                cmd.Parameters.Add("@categoryId", SqlDbType.Int).Value = categoryId.HasValue ? (object)categoryId.Value : DBNull.Value;
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) products.Add(ReadProduct(reader));
                }
            }
            return products;
        }

        public ProductInfo GetProduct(int id)
        {
            string query = ProductColumns + " WHERE p.Id = @id;";
            using (var con = LocalDatabase.CreateConnection())
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                using (var reader = cmd.ExecuteReader())
                    return reader.Read() ? ReadProduct(reader) : null;
            }
        }

        private static ProductInfo ReadProduct(SqlDataReader r)
        {
            return new ProductInfo
            {
                Id = r.GetInt32(0),
                ProductCode = r.GetString(1),
                ProductName = r.GetString(2),
                CategoryId = r.GetInt32(3),
                CategoryName = r.GetString(4),
                SupplierId = r.GetInt32(5),
                Price = r.GetDecimal(6),
                Quantity = r.GetInt32(7),
                UnitOfMeasure = r.GetString(8),
                SupplierName = r.IsDBNull(9) ? "" : r.GetString(9),
                Cost = r.GetDecimal(10)
            };
        }

        public void SaveProduct(ProductInfo product)
        {
            if (product == null) throw new ArgumentNullException("product");
            if (string.IsNullOrWhiteSpace(product.ProductCode) || product.ProductCode.Length > 50 ||
                string.IsNullOrWhiteSpace(product.ProductName) || product.ProductName.Length > 100 ||
                product.CategoryId <= 0 || product.SupplierId <= 0 ||
                product.Price < 0 || product.Cost < 0 ||
                product.Price > 9999999999999999.99m || product.Cost > 9999999999999999.99m ||
                product.Quantity < 0 || string.IsNullOrWhiteSpace(product.UnitOfMeasure) ||
                product.UnitOfMeasure.Length > 20)
                throw new ArgumentException("Enter valid product information, including a supplier and both prices.");

            using (var con = LocalDatabase.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        using (var check = new SqlCommand(@"
IF NOT EXISTS (SELECT 1 FROM dbo.tblCategories WHERE Id=@category)
    THROW 50011, 'Category no longer exists.', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.tblSuppliers WHERE Id=@supplier)
    THROW 50012, 'Supplier no longer exists.', 1;", con, tx))
                        {
                            check.Parameters.Add("@category", SqlDbType.Int).Value = product.CategoryId;
                            check.Parameters.Add("@supplier", SqlDbType.Int).Value = product.SupplierId;
                            check.ExecuteNonQuery();
                        }

                        string query = product.Id == 0
                            ? @"INSERT INTO dbo.tblProducts
(ProductCode, ProductName, CategoryId, SupplierId, Price, CostPrice, Quantity, UnitOfMeasure)
OUTPUT INSERTED.Id
VALUES (@code, @name, @category, @supplier, @price, @cost, @quantity, @unit);"
                            : @"UPDATE dbo.tblProducts SET
 ProductCode=@code, ProductName=@name, CategoryId=@category,
 SupplierId=@supplier, Price=@price, CostPrice=@cost, UnitOfMeasure=@unit
WHERE Id=@id;
IF @@ROWCOUNT=0 THROW 50002, 'Product no longer exists.', 1;";

                        int newProductId = product.Id;
                        using (var cmd = new SqlCommand(query, con, tx))
                        {
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = product.Id;
                            cmd.Parameters.Add("@code", SqlDbType.NVarChar, 50).Value = product.ProductCode.Trim();
                            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = product.ProductName.Trim();
                            cmd.Parameters.Add("@category", SqlDbType.Int).Value = product.CategoryId;
                            cmd.Parameters.Add("@supplier", SqlDbType.Int).Value = product.SupplierId;
                            AddMoney(cmd, "@price", product.Price);
                            AddMoney(cmd, "@cost", product.Cost);
                            cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = product.Quantity;
                            cmd.Parameters.Add("@unit", SqlDbType.NVarChar, 20).Value = product.UnitOfMeasure.Trim();
                            if (product.Id == 0)
                                newProductId = Convert.ToInt32(cmd.ExecuteScalar());
                            else
                                cmd.ExecuteNonQuery();
                        }

                        if (product.Id == 0 && product.Quantity > 0)
                            RecordMovement(con, tx, newProductId, product.Quantity, "Initial", null, "Initial product registration", null);
                        tx.Commit();
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch (SqlException) { }
                        throw;
                    }
                }
            }
        }

        private static void AddMoney(SqlCommand cmd, string name, decimal value)
        {
            var p = cmd.Parameters.Add(name, SqlDbType.Decimal);
            p.Precision = 18;
            p.Scale = 2;
            p.Value = value;
        }

        internal static void RecordMovement(SqlConnection con, SqlTransaction tx, int productId,
            int change, string type, int? referenceId, string note, string performedBy)
        {
            using (var cmd = new SqlCommand(@"
INSERT INTO dbo.tblStockMovements
(ProductId, QuantityChange, MovementType, ReferenceId, Note, PerformedBy)
VALUES (@product, @change, @type, @reference, @note, @user);", con, tx))
            {
                cmd.Parameters.Add("@product", SqlDbType.Int).Value = productId;
                cmd.Parameters.Add("@change", SqlDbType.Int).Value = change;
                cmd.Parameters.Add("@type", SqlDbType.NVarChar, 30).Value = type;
                cmd.Parameters.Add("@reference", SqlDbType.Int).Value = referenceId.HasValue ? (object)referenceId.Value : DBNull.Value;
                cmd.Parameters.Add("@note", SqlDbType.NVarChar, 255).Value = (object)(note ?? "");
                cmd.Parameters.Add("@user", SqlDbType.NVarChar, 50).Value = (object)(performedBy ?? "");
                cmd.ExecuteNonQuery();
            }
        }

        public int AddStock(int productId, int quantity, string performedBy = null)
        {
            return ChangeStock(productId, quantity, "Delivery", "Supplier delivery", performedBy);
        }

        public int AdjustStock(int productId, int change, string reason, string performedBy = null)
        {
            if (change == 0) throw new ArgumentException("Quantity change cannot be zero.");
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 255)
                throw new ArgumentException("A valid reason is required.");
            return ChangeStock(productId, change, "Adjustment", reason.Trim(), performedBy);
        }

        private int ChangeStock(int productId, int change, string type, string note, string performedBy)
        {
            if (productId <= 0 || change == 0 || change == int.MinValue)
                throw new ArgumentException("Enter a valid product and quantity.");
            using (var con = LocalDatabase.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        object updated;
                        using (var cmd = new SqlCommand(@"
UPDATE dbo.tblProducts SET Quantity=Quantity+@change
OUTPUT INSERTED.Quantity
WHERE Id=@id AND Quantity+CONVERT(BIGINT,@change) BETWEEN 0 AND 2147483647;", con, tx))
                        {
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = productId;
                            cmd.Parameters.Add("@change", SqlDbType.Int).Value = change;
                            updated = cmd.ExecuteScalar();
                        }
                        if (updated == null || updated == DBNull.Value)
                            throw new InvalidOperationException("Product not found or insufficient available stock.");
                        RecordMovement(con, tx, productId, change, type, null, note, performedBy);
                        tx.Commit();
                        return Convert.ToInt32(updated);
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch (SqlException) { }
                        throw;
                    }
                }
            }
        }

        public DataTable GetStockHistory(int? productId = null)
        {
            var table = new DataTable();
            using (var con = LocalDatabase.CreateConnection())
            using (var cmd = new SqlCommand(@"
SELECT TOP (500) m.CreatedAt AS [Date], p.ProductCode AS [Product Code],
 p.ProductName AS [Product Name], m.MovementType AS [Type],
 m.QuantityChange AS [Quantity Change], m.Note AS [Reason],
 m.PerformedBy AS [User], m.ReferenceId AS [Sale ID]
FROM dbo.tblStockMovements m
JOIN dbo.tblProducts p ON p.Id=m.ProductId
WHERE (@id IS NULL OR m.ProductId=@id)
ORDER BY m.Id DESC;", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = productId.HasValue ? (object)productId.Value : DBNull.Value;
                using (var adapter = new SqlDataAdapter(cmd)) adapter.Fill(table);
            }
            return table;
        }

        public void DeleteProduct(int id)
        {
            using (var con = LocalDatabase.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo.tblProducts WHERE Id=@id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                con.Open();
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                        throw new InvalidOperationException("Product has history and cannot be deleted.", ex);
                    throw;
                }
            }
        }
    }
}

using MySqlConnector;

namespace PGMS_Data
{
    public class InventoryDataService
    {
        // The product list itself comes from ShopDataService.RetrieveAllProducts().

        // excludeId lets an edit keep its own name without counting as a duplicate.
        public bool DoesProductNameExist(string name, int excludeId = 0)
        {
            const string sql = @"SELECT COUNT(1) FROM Products
                                 WHERE ProductName = @Name AND ProductID <> @Id;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@Name", MySqlDbType.VarChar, 100).Value = name;
            cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = excludeId;
            conn.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool AddProduct(Product product)
        {
            if (product == null)
                return false;

            const string sql = @"INSERT INTO Products (ProductName, Price, Stock)
                                 VALUES (@Name, @Price, @Stock);";

            try
            {
                using var conn = new MySqlConnection(DbConfig.ConnectionString);
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.Add("@Name", MySqlDbType.VarChar, 100).Value = product.ProductName;
                cmd.Parameters.Add("@Price", MySqlDbType.NewDecimal).Value = product.Price;
                cmd.Parameters.Add("@Stock", MySqlDbType.Int32).Value = product.Stock;
                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
            catch (MySqlException)
            {
                return false;
            }
        }

        // Edits name and price. Stock is changed only through Restock.
        public bool UpdateProduct(Product product)
        {
            if (product == null)
                return false;

            const string sql = @"UPDATE Products
                                 SET ProductName = @Name, Price = @Price
                                 WHERE ProductID = @Id;";

            try
            {
                using var conn = new MySqlConnection(DbConfig.ConnectionString);
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.Add("@Name", MySqlDbType.VarChar, 100).Value = product.ProductName;
                cmd.Parameters.Add("@Price", MySqlDbType.NewDecimal).Value = product.Price;
                cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = product.ProductID;
                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
            catch (MySqlException)
            {
                return false;
            }
        }

        // "Stock = Stock + @Qty" is done inside SQL, so a customer checking
        // out at the same moment can't cause a lost update.
        public bool AddStock(int productId, int quantity)
        {
            const string sql = @"UPDATE Products
                                 SET Stock = Stock + @Qty
                                 WHERE ProductID = @Id;";

            try
            {
                using var conn = new MySqlConnection(DbConfig.ConnectionString);
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.Add("@Qty", MySqlDbType.Int32).Value = quantity;
                cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = productId;
                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
            catch (MySqlException)
            {
                return false;
            }
        }

        // The Logic layer asks this before allowing a delete.
        public bool HasProductBeenSold(int productId)
        {
            const string sql = "SELECT COUNT(1) FROM OrderItems WHERE ProductID = @Id;";

            using var conn = new MySqlConnection(DbConfig.ConnectionString);
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = productId;
            conn.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool DeleteProduct(int productId)
        {
            const string sql = "DELETE FROM Products WHERE ProductID = @Id;";

            try
            {
                using var conn = new MySqlConnection(DbConfig.ConnectionString);
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.Add("@Id", MySqlDbType.Int32).Value = productId;
                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
            catch (MySqlException)
            {
                // e.g. a foreign key blocked it; Logic picks the message.
                return false;
            }
        }
    }
}
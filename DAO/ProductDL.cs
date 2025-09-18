using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class ProductDL : DataBaseAccess
    {
        public ProductDL() : base()
        {
        }

        public List<ProductDTO> GetAllProducts()
        {
            string sql = "SELECT * FROM Product";
            DataSet ds = MyFillDataSet(sql, CommandType.Text);
            List<ProductDTO> products = new List<ProductDTO>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                products.Add(new ProductDTO(
                    row["p_id"].ToString(),
                    Convert.ToDateTime(row["p_idate"]),
                    Convert.ToDateTime(row["p_vdate"]),
                    row["p_name"].ToString(),
                    row["p_image"].ToString(),
                    Convert.ToDecimal(row["p_price"]),
                    Convert.ToInt32(row["p_quantity"]),
                    row["t_id"].ToString(),
                    Convert.ToBoolean(row["p_status"])
                ));
            }
            return products;
        }

        public bool AddProduct(ProductDTO product)
        {
            string sql = "INSERT INTO Product (p_id, p_idate, p_vdate, p_name, p_image, p_price, p_quantity, t_id, p_status) " +
                         "VALUES (@p_id, @p_idate, @p_vdate, @p_name, @p_image, @p_price, @p_quantity, @t_id, @p_status)";

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@p_id", product.ProductId),
                new SqlParameter("@p_idate", product.ImportDate),
                new SqlParameter("@p_vdate", product.ValidDate),
                new SqlParameter("@p_name", product.ProductName),
                new SqlParameter("@p_image", product.ProductImage ?? (object)DBNull.Value),
                new SqlParameter("@p_price", product.ProductPrice),
                new SqlParameter("@p_quantity", product.ProductQuantity),
                new SqlParameter("@t_id", product.TypeId),
                new SqlParameter("@p_status", product.ProductStatus)
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool UpdateProduct(ProductDTO product)
        {
            string sql = "UPDATE Product SET p_idate = @p_idate, p_vdate = @p_vdate, p_name = @p_name, " +
                         "p_image = @p_image, p_price = @p_price, p_quantity = @p_quantity, t_id = @t_id, " +
                         "p_status = @p_status WHERE p_id = @p_id";

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@p_id", product.ProductId),
                new SqlParameter("@p_idate", product.ImportDate),
                new SqlParameter("@p_vdate", product.ValidDate),
                new SqlParameter("@p_name", product.ProductName),
                new SqlParameter("@p_image", product.ProductImage ?? (object)DBNull.Value),
                new SqlParameter("@p_price", product.ProductPrice),
                new SqlParameter("@p_quantity", product.ProductQuantity),
                new SqlParameter("@t_id", product.TypeId),
                new SqlParameter("@p_status", product.ProductStatus)
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool DeleteProduct(string productId)
        {
            string sql = "DELETE FROM Product WHERE p_id = @p_id";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@p_id", productId)
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public List<ProductDTO> SearchProducts(string keyword)
        {
            string sql = "SELECT * FROM Product WHERE p_id LIKE @keyword OR p_name LIKE @keyword";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@keyword", "%" + keyword + "%")
            };

            DataSet ds = MyFillDataSet(sql, CommandType.Text, parameters);
            List<ProductDTO> products = new List<ProductDTO>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                products.Add(new ProductDTO(
                    row["p_id"].ToString(),
                    Convert.ToDateTime(row["p_idate"]),
                    Convert.ToDateTime(row["p_vdate"]),
                    row["p_name"].ToString(),
                    row["p_image"].ToString(),
                    Convert.ToDecimal(row["p_price"]),
                    Convert.ToInt32(row["p_quantity"]),
                    row["t_id"].ToString(),
                    Convert.ToBoolean(row["p_status"])
                ));
            }
            return products;
        }

        public bool ImportProduct(string productId, int quantity)
        {
            string sql = "UPDATE Product SET p_quantity = p_quantity + @quantity WHERE p_id = @p_id";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@p_id", productId),
                new SqlParameter("@quantity", quantity)
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        // Lấy danh sách loại sản phẩm
        public DataTable GetProductTypes()
        {
            string sql = "SELECT t_id, t_name FROM Type_Product WHERE t_status = 1";
            DataSet ds = MyFillDataSet(sql, CommandType.Text);
            return ds.Tables[0];
        }

        // Lấy số lượng 
        public int GetProductQuantity(string productId)
        {
            string sql = "SELECT p_quantity FROM Product WHERE p_id = @ProductId AND p_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@ProductId", productId)
            };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        //  Giảm số lượng sản phẩm
        public bool ReduceProductQuantity(string productId, int quantity)
        {
            string sql = "UPDATE Product SET p_quantity = p_quantity - @quantity WHERE p_id = @p_id AND p_status = 1 AND p_quantity >= @quantity";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@p_id", productId),
                new SqlParameter("@quantity", quantity)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }
    }
}
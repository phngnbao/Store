using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DAO;
using DTO;

namespace DAO
{
    public class StatisticDL : DataBaseAccess
    {
        public StatisticDL() : base() { }

        public List<string> GetProductNames()
        {
            List<string> productNames = new List<string>();
            string sql = "SELECT p_name FROM Product WHERE p_status = 1";

            using (SqlDataReader reader = MyExecuteReader(sql, CommandType.Text))
            {
                while (reader.Read())
                {
                    productNames.Add(reader["p_name"].ToString());
                }
            }
            return productNames;
        }

        public string GetProductIDByName(string productName)
        {
            string sql = "SELECT p_id FROM Product WHERE p_name = @name";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@name", productName)
            };

            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result?.ToString();
        }

        public DataSet GetProductSalesByMonth(string productID, int month, int year)
        {
            string sql = "SELECT dbo.[uf_CountProductSale](@id, @month, @year)";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@id", productID),
                new SqlParameter("@month", month),
                new SqlParameter("@year", year)
            };

            return MyFillDataSet(sql, CommandType.Text, parameters);
        }

        public DataSet GetBillOfCustomer()
        {
            string sql = "SELECT * FROM v_BillOfCustomer";
            return MyFillDataSet(sql, CommandType.Text);
        }
    }
}
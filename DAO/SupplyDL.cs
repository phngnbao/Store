using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using DTO;

namespace DAO
{
    public class SupplyDL : DataBaseAccess
    {
        public SupplyDL() : base() { }

        public List<SupplyDTO> GetAllSupplies()
        {
            string sql = "SELECT s_id, s_name, s_address, s_phone, p_id, s_status FROM Supply";
            DataSet ds = MyFillDataSet(sql, CommandType.Text);
            List<SupplyDTO> supplies = new List<SupplyDTO>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                supplies.Add(new SupplyDTO(
                    row["s_id"].ToString(),
                    row["s_name"].ToString(),
                    row["s_address"].ToString(),
                    row["s_phone"].ToString(),
                    row["p_id"].ToString(),
                    Convert.ToBoolean(row["s_status"])
                ));
            }
            return supplies;
        }

        public bool AddSupply(SupplyDTO supply)
        {
            string sql = "INSERT INTO Supply (s_id, s_name, s_address, s_phone, p_id, s_status) VALUES (@s_id, @s_name, @s_address, @s_phone, @p_id, @s_status)";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@s_id", supply.Id),
            new SqlParameter("@s_name", supply.Name),
            new SqlParameter("@s_address", supply.Address),
            new SqlParameter("@s_phone", supply.Phone),
            new SqlParameter("@p_id", supply.ProductId),
            new SqlParameter("@s_status", supply.Status)
        };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool UpdateSupply(SupplyDTO supply)
        {
            string sql = "UPDATE Supply SET s_name = @s_name, s_address = @s_address, s_phone = @s_phone, p_id = @p_id, s_status = @s_status WHERE s_id = @s_id";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@s_id", supply.Id),
            new SqlParameter("@s_name", supply.Name),
            new SqlParameter("@s_address", supply.Address),
            new SqlParameter("@s_phone", supply.Phone),
            new SqlParameter("@p_id", supply.ProductId),
            new SqlParameter("@s_status", supply.Status)
        };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool DeleteSupply(string s_id)
        {
            string sql = "DELETE FROM Supply WHERE s_id = @s_id";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@s_id", s_id)
        };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public List<SupplyDTO> SearchSupplies(string keyword)
        {
            string sql = "SELECT s_id, s_name, s_address, s_phone, p_id, s_status FROM Supply WHERE s_id LIKE @keyword OR s_name LIKE @keyword OR s_address LIKE @keyword OR s_phone LIKE @keyword";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@keyword", "%" + keyword + "%")
        };
            DataSet ds = MyFillDataSet(sql, CommandType.Text, parameters);
            List<SupplyDTO> supplies = new List<SupplyDTO>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                supplies.Add(new SupplyDTO(
                    row["s_id"].ToString(),
                    row["s_name"].ToString(),
                    row["s_address"].ToString(),
                    row["s_phone"].ToString(),
                    row["p_id"].ToString(),
                    Convert.ToBoolean(row["s_status"])
                ));
            }
            return supplies;
        }

        public List<string> GetProductNames()
        {
            string sql = "SELECT p_name FROM Product";
            DataSet ds = MyFillDataSet(sql, CommandType.Text);
            List<string> productNames = new List<string>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                productNames.Add(row["p_name"].ToString());
            }
            return productNames;
        }

        public string GetProductIdByName(string productName)
        {
            string sql = "SELECT p_id FROM Product WHERE p_name = @p_name";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@p_name", productName)
        };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result?.ToString();
        }

        public string AutoGenerateSupplyId()
        {
            string sql = "SELECT MAX(s_id) FROM Supply";
            object result = MyExecuteScalar(sql, CommandType.Text);

            int number = (result == null || result == DBNull.Value) ? 1 : Convert.ToInt32(result) + 1;
            return $"S{number:D3}";
        }

        public string GetProductNameById(string p_id)
        {
            string sql = "SELECT p_name FROM Product WHERE p_id = @p_id";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@p_id", p_id)
        };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result?.ToString();
        }

        public bool SupplyExists(string s_id)
        {
            string sql = "SELECT COUNT(*) FROM Supply WHERE s_id = @s_id";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@s_id", s_id)
        };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return Convert.ToInt32(result) > 0;
        }

        public bool ProductExists(string p_id)
        {
            string sql = "SELECT COUNT(*) FROM Product WHERE p_id = @p_id";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@p_id", p_id)
        };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return Convert.ToInt32(result) > 0;
        }
    }

}
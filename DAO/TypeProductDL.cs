using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;
using DAO;

namespace DAL
{
    public class TypeProductDL : DataBaseAccess
    {
        public List<TypeProductDTO> GetAllTypes()
        {
            string sql = "SELECT t_id, t_name, t_status FROM Type_Product WHERE t_status = 1";
            DataSet ds = MyFillDataSet(sql, CommandType.Text);
            List<TypeProductDTO> types = new List<TypeProductDTO>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                types.Add(new TypeProductDTO(
                    row["t_id"].ToString(),
                    row["t_name"].ToString(),
                    Convert.ToBoolean(row["t_status"])
                ));
            }
            return types;
        }

        public bool AddType(TypeProductDTO type)
        {
            string sql = "INSERT INTO Type_Product (t_id, t_name, t_status) VALUES (@TypeID, @TypeName, @Status)";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@TypeID", type.TypeID),
                new SqlParameter("@TypeName", type.TypeName),
                new SqlParameter("@Status", type.Status)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool UpdateType(TypeProductDTO type)
        {
            string sql = "UPDATE Type_Product SET t_name = @TypeName, t_status = @Status WHERE t_id = @TypeID";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@TypeID", type.TypeID),
                new SqlParameter("@TypeName", type.TypeName),
                new SqlParameter("@Status", type.Status)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool DeleteType(string typeID)
        {
            string sql = "UPDATE Type_Product SET t_status = 0 WHERE t_id = @TypeID";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@TypeID", typeID)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public List<TypeProductDTO> FindTypes(string keyword)
        {
            string sql = "SELECT t_id, t_name, t_status FROM Type_Product WHERE t_name LIKE @Keyword AND t_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Keyword", "%" + keyword + "%")
            };
            DataSet ds = MyFillDataSet(sql, CommandType.Text, parameters);
            List<TypeProductDTO> types = new List<TypeProductDTO>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                types.Add(new TypeProductDTO(
                    row["t_id"].ToString(),
                    row["t_name"].ToString(),
                    Convert.ToBoolean(row["t_status"])
                ));
            }
            return types;
        }

        public bool CheckTypeIDExists(string typeID)
        {
            string sql = "SELECT COUNT(*) FROM Type_Product WHERE t_id = @TypeID";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@TypeID", typeID)
            };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return Convert.ToInt32(result) > 0;
        }
    }
}
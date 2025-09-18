using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DetailDL : DAO.DataBaseAccess
    {
        public DetailDL() : base() { }

        // Thêm chi tiết hóa đơn
        public bool AddDetail(DetailDTO detail)
        {
            string sql = "INSERT INTO Detail (d_amount, b_id, p_id, d_status) VALUES (@Amount, @BillId, @ProductId, @Status)";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Amount", detail.Amount),
                new SqlParameter("@BillId", detail.BillId),
                new SqlParameter("@ProductId", detail.ProductId),
                new SqlParameter("@Status", detail.Status)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        // Lấy chi tiết hóa đơn theo ID hóa đơn
        public DataTable GetDetailsByBillId(string billId)
        {
            string sql = "SELECT d.d_amount, p.p_name, p.p_price, (d.d_amount * p.p_price) AS total FROM Detail d JOIN Product p ON d.p_id = p.p_id WHERE d.b_id = @BillId AND d.d_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@BillId", billId)
            };
            DataSet ds = MyFillDataSet(sql, CommandType.Text, parameters);
            return ds.Tables[0];
        }

        // Lấy ID sản phẩm theo tên
        public string GetProductIdByName(string productName)
        {
            string sql = "SELECT p_id FROM Product WHERE p_name = @ProductName AND p_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@ProductName", productName)
            };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result?.ToString();
        }

        // Lấy giá sản phẩm theo tên
        public float GetProductPriceByName(string productName)
        {
            string sql = "SELECT p_price FROM Product WHERE p_name = @ProductName AND p_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@ProductName", productName)
            };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result != null ? Convert.ToSingle(result) : 0;
        }

        // Xóa chi tiết hóa đơn
        public bool DeleteDetail(string billId, string productId)
        {
            string sql = "UPDATE Detail SET d_status = 0 WHERE b_id = @BillId AND p_id = @ProductId";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@BillId", billId),
                new SqlParameter("@ProductId", productId)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }
    }
}
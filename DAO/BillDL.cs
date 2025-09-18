using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class BillDL : DAO.DataBaseAccess
    {
        public BillDL() : base() { }

        // Thêm hóa đơn
        public bool AddBill(BillDTO bill)
        {
            string sql = "INSERT INTO Bill (b_id, b_date, b_totalpay, e_id, c_id, b_status) VALUES (@BillId, @BillDate, @TotalPay, @EmployeeId, @CustomerId, @Status)";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@BillId", bill.BillId),
                new SqlParameter("@BillDate", bill.BillDate),
                new SqlParameter("@TotalPay", bill.TotalPay),
                new SqlParameter("@EmployeeId", bill.EmployeeId),
                new SqlParameter("@CustomerId", bill.CustomerId),
                new SqlParameter("@Status", bill.Status)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        // Lấy tất cả hóa đơn
        public DataTable GetAllBills()
        {
            string sql = "SELECT * FROM Bill WHERE b_status = 1";
            DataSet ds = MyFillDataSet(sql, CommandType.Text);
            return ds.Tables[0];
        }

        // Lấy hóa đơn theo ID
        public BillDTO GetBillById(string billId)
        {
            string sql = "SELECT * FROM Bill WHERE b_id = @BillId AND b_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@BillId", billId)
            };
            DataSet ds = MyFillDataSet(sql, CommandType.Text, parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                return new BillDTO
                {
                    BillId = row["b_id"].ToString(),
                    BillDate = Convert.ToDateTime(row["b_date"]),
                    TotalPay = Convert.ToSingle(row["b_totalpay"]),
                    EmployeeId = row["e_id"].ToString(),
                    CustomerId = row["c_id"].ToString(),
                    Status = Convert.ToBoolean(row["b_status"])
                };
            }
            return null;
        }

        // Lấy danh sách khách hàng
        public DataTable GetCustomerList()
        {
            string sql = "SELECT c_id, c_name FROM Customer WHERE c_status = 1";
            DataSet ds = MyFillDataSet(sql, CommandType.Text);
            return ds.Tables[0];
        }

        // Lấy điểm tích lũy của khách hàng
        public int GetCustomerPoint(string customerName)
        {
            string sql = "SELECT c_point FROM Customer WHERE c_name = @CustomerName AND c_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@CustomerName", customerName)
            };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        // Lấy ID khách hàng theo tên
        public string GetCustomerIdByName(string customerName)
        {
            string sql = "SELECT c_id FROM Customer WHERE c_name = @CustomerName AND c_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@CustomerName", customerName)
            };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result?.ToString();
        }
        public string GetEmployeeName(string employeeId)
        {
            string sql = "SELECT e_name FROM Employee WHERE e_id = @EmployeeId AND e_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@EmployeeId", employeeId)
            };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result?.ToString() ?? string.Empty;
        }

        public string GetCustomerName(string customerId)
        {
            string sql = "SELECT c_name FROM Customer WHERE c_id = @CustomerId AND c_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@CustomerId", customerId)
            };
            object result = MyExecuteScalar(sql, CommandType.Text, parameters);
            return result?.ToString() ?? string.Empty;
        }

        public DataSet FindBills(string keyword)
        {
            string sql = "SELECT * FROM Bill WHERE (b_id LIKE @Keyword OR c_id LIKE @Keyword OR e_id LIKE @Keyword) AND b_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Keyword", $"%{keyword}%")
            };
            return MyFillDataSet(sql, CommandType.Text, parameters);
        }

        public bool DeleteBill(string billId)
        {
            string sql = "UPDATE Bill SET b_status = 0 WHERE b_id = @BillId";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@BillId", billId)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }
    }
}
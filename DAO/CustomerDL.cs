using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class CustomerDL : DataBaseAccess
    {
        public CustomerDL() : base()
        {
        }

        public List<CustomerDTO> GetAllCustomers()
        {
            string sql = "SELECT c_id, c_name, c_gender, c_birth, c_address, c_phone, " +
                "c_point, c_status FROM Customer WHERE c_status = 1";
            List<CustomerDTO> customers = new List<CustomerDTO>();

            using (SqlDataReader reader = MyExecuteReader(sql, CommandType.Text))
            {
                while (reader.Read())
                {
                    customers.Add(new CustomerDTO
                    {
                        CustomerID = reader["c_id"].ToString(),
                        Name = reader["c_name"].ToString(),
                        Gender = Convert.ToBoolean(reader["c_gender"]), 
                        BirthDate = Convert.ToDateTime(reader["c_birth"]),
                        Address = reader["c_address"].ToString(),
                        Phone = reader["c_phone"].ToString(),
                        Point = Convert.ToInt32(reader["c_point"]),
                        Status = Convert.ToBoolean(reader["c_status"])
                    });
                }
            }
            return customers;
        }

        public CustomerDTO GetCustomerByID(string customerID)
        {
            string sql = "SELECT c_id, c_name, c_gender, c_birth, c_address, c_phone, c_point, c_status FROM Customer WHERE c_id = @CustomerID AND c_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@CustomerID", customerID)
            };

            using (SqlDataReader reader = MyExecuteReader(sql, CommandType.Text, parameters))
            {
                if (reader.Read())
                {
                    return new CustomerDTO
                    {
                        CustomerID = reader["c_id"].ToString(),
                        Name = reader["c_name"].ToString(),
                        Gender = Convert.ToBoolean(reader["c_gender"]), 
                        BirthDate = Convert.ToDateTime(reader["c_birth"]),
                        Address = reader["c_address"].ToString(),
                        Phone = reader["c_phone"].ToString(),
                        Point = Convert.ToInt32(reader["c_point"]),
                        Status = Convert.ToBoolean(reader["c_status"])
                    };
                }
            }
            return null;
        }

        public List<CustomerDTO> SearchCustomers(string keyword)
        {
            string sql = "SELECT c_id, c_name, c_gender, c_birth, c_address, c_phone, " +
                "c_point, c_status FROM Customer " +
                "WHERE (c_id LIKE @Keyword OR c_name LIKE @Keyword OR c_phone LIKE @Keyword) AND c_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Keyword", $"%{keyword}%")
            };

            List<CustomerDTO> customers = new List<CustomerDTO>();
            using (SqlDataReader reader = MyExecuteReader(sql, CommandType.Text, parameters))
            {
                while (reader.Read())
                {
                    customers.Add(new CustomerDTO
                    {
                        CustomerID = reader["c_id"].ToString(),
                        Name = reader["c_name"].ToString(),
                        Gender = Convert.ToBoolean(reader["c_gender"]), 
                        BirthDate = Convert.ToDateTime(reader["c_birth"]),
                        Address = reader["c_address"].ToString(),
                        Phone = reader["c_phone"].ToString(),
                        Point = Convert.ToInt32(reader["c_point"]),
                        Status = Convert.ToBoolean(reader["c_status"])
                    });
                }
            }
            return customers;
        }

        public bool AddCustomer(CustomerDTO customer)
        {
            string sql = "INSERT INTO Customer (c_id, c_name, c_gender, c_birth, c_address, " +
                "c_phone, c_point, c_status) VALUES (@CustomerID, @Name, @Gender, @BirthDate, @Address, @Phone, @Point, @Status)";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@CustomerID", customer.CustomerID),
                new SqlParameter("@Name", customer.Name),
                new SqlParameter("@Gender", customer.Gender),
                new SqlParameter("@BirthDate", customer.BirthDate),
                new SqlParameter("@Address", customer.Address ?? (object)DBNull.Value),
                new SqlParameter("@Phone", customer.Phone ?? (object)DBNull.Value),
                new SqlParameter("@Point", customer.Point),
                new SqlParameter("@Status", customer.Status)
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool UpdateCustomer(CustomerDTO customer)
        {
            string sql = "UPDATE Customer SET c_name = @Name, c_gender = @Gender, c_birth = @BirthDate, " +
                "c_address = @Address, c_phone = @Phone, c_point = @Point WHERE c_id = @CustomerID";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@CustomerID", customer.CustomerID),
                new SqlParameter("@Name", customer.Name),
                new SqlParameter("@Gender", customer.Gender), 
                new SqlParameter("@BirthDate", customer.BirthDate),
                new SqlParameter("@Address", customer.Address ?? (object)DBNull.Value),
                new SqlParameter("@Phone", customer.Phone ?? (object)DBNull.Value),
                new SqlParameter("@Point", customer.Point)
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool DeleteCustomer(string customerID)
        {
            string sql = "UPDATE Customer SET c_status = 0 WHERE c_id = @CustomerID";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@CustomerID", customerID)
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }
    }
}
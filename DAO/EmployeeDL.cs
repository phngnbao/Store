using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class EmployeeDL : DataBaseAccess
    {
        public List<EmployeeDTO> GetAllEmployees()
        {
            string sql = "SELECT * FROM Employee";
            DataSet ds = MyFillDataSet(sql, CommandType.Text);
            List<EmployeeDTO> employees = new List<EmployeeDTO>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                employees.Add(new EmployeeDTO
                {
                    EmployeeID = row["e_id"].ToString(),
                    Name = row["e_name"].ToString(),
                    Gender = Convert.ToBoolean(row["e_gender"]), 
                    BirthDate = Convert.ToDateTime(row["e_birth"]),
                    Address = row["e_address"].ToString(),
                    Phone = row["e_phone"].ToString(),
                    Position = Convert.ToBoolean(row["e_position"]), 
                    HireDate = Convert.ToDateTime(row["e_hireDate"]),
                    Salary = Convert.ToDecimal(row["e_salary"]),
                    Status = Convert.ToBoolean(row["e_status"]) 
                });
            }
            return employees;
        }

        public bool AddEmployee(EmployeeDTO employee)
        {
            string sql = "INSERT INTO Employee (e_id, e_name, e_gender, e_birth, e_address, e_phone, e_position, e_hireDate, e_salary, e_status) " +
                         "VALUES (@ID, @Name, @Gender, @Birth, @Address, @Phone, @Position, @HireDate, @Salary, @Status)";

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@ID", employee.EmployeeID),
                new SqlParameter("@Name", employee.Name),
                new SqlParameter("@Gender", employee.Gender), 
                new SqlParameter("@Birth", employee.BirthDate),
                new SqlParameter("@Address", employee.Address),
                new SqlParameter("@Phone", employee.Phone),
                new SqlParameter("@Position", employee.Position), 
                new SqlParameter("@HireDate", employee.HireDate),
                new SqlParameter("@Salary", employee.Salary),
                new SqlParameter("@Status", employee.Status) 
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool UpdateEmployee(EmployeeDTO employee)
        {
            string sql = "UPDATE Employee SET e_name = @Name, e_gender = @Gender, e_birth = @Birth, e_address = @Address, " +
                         "e_phone = @Phone, e_position = @Position, e_hireDate = @HireDate, e_salary = @Salary, e_status = @Status " +
                         "WHERE e_id = @ID";

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@ID", employee.EmployeeID),
                new SqlParameter("@Name", employee.Name),
                new SqlParameter("@Gender", employee.Gender), 
                new SqlParameter("@Birth", employee.BirthDate),
                new SqlParameter("@Address", employee.Address),
                new SqlParameter("@Phone", employee.Phone),
                new SqlParameter("@Position", employee.Position), 
                new SqlParameter("@HireDate", employee.HireDate),
                new SqlParameter("@Salary", employee.Salary),
                new SqlParameter("@Status", employee.Status) 
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public bool DeleteEmployee(string employeeID)
        {
            string sql = "DELETE FROM Employee WHERE e_id = @ID";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@ID", employeeID)
            };

            return MyExecuteNonQuery(sql, CommandType.Text, parameters) > 0;
        }

        public List<EmployeeDTO> SearchEmployees(string keyword)
        {
            string sql = "SELECT * FROM Employee WHERE e_id LIKE @Keyword OR e_name LIKE @Keyword OR e_phone LIKE @Keyword";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Keyword", "%" + keyword + "%")
            };

            DataSet ds = MyFillDataSet(sql, CommandType.Text, parameters);
            List<EmployeeDTO> employees = new List<EmployeeDTO>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                employees.Add(new EmployeeDTO
                {
                    EmployeeID = row["e_id"].ToString(),
                    Name = row["e_name"].ToString(),
                    Gender = Convert.ToBoolean(row["e_gender"]), 
                    BirthDate = Convert.ToDateTime(row["e_birth"]),
                    Address = row["e_address"].ToString(),
                    Phone = row["e_phone"].ToString(),
                    Position = Convert.ToBoolean(row["e_position"]), 
                    HireDate = Convert.ToDateTime(row["e_hireDate"]),
                    Salary = Convert.ToDecimal(row["e_salary"]),
                    Status = Convert.ToBoolean(row["e_status"]) 
                });
            }
            return employees;
        }
    }
}
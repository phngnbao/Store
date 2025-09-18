using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class AccountDL : DataBaseAccess
    {
        public AccountDTO GetAccountByUsernameAndPassword(string username, string password)
        {
            string sql = @"
                SELECT a.a_username, a.a_password, a.e_id, a.a_status, a.isRole, e.e_name 
                FROM Account a 
                LEFT JOIN Employee e ON a.e_id = e.e_id 
                WHERE a.a_username = @Username AND a.a_password = @Password AND a.a_status = 1";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password)
            };

            try
            {
                Connect();
                using (SqlDataReader reader = MyExecuteReader(sql, CommandType.Text, parameters))
                {
                    if (reader.Read())
                    {
                        return new AccountDTO
                        {
                            Username = reader["a_username"].ToString(),
                            Password = reader["a_password"].ToString(),
                            EmployeeId = reader["e_id"].ToString(),
                            Status = Convert.ToBoolean(reader["a_status"]),
                            IsRole = Convert.ToBoolean(reader["isRole"]),
                            EmployeeName = reader["e_name"] != DBNull.Value ? reader["e_name"].ToString() : null
                        };
                    }
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                DisConnect();
            }
        }

        public List<AccountDTO> GetAllAccounts()
        {
            string sql = @"
                SELECT a.a_username, a.a_password, a.e_id, e.e_name, a.a_status, a.isRole 
                FROM Account a 
                LEFT JOIN Employee e ON a.e_id = e.e_id";
            List<AccountDTO> accounts = new List<AccountDTO>();

            try
            {
                using (SqlDataReader reader = MyExecuteReader(sql, CommandType.Text))
                {
                    while (reader.Read())
                    {
                        accounts.Add(new AccountDTO
                        {
                            Username = reader["a_username"].ToString(),
                            Password = reader["a_password"].ToString(),
                            EmployeeId = reader["e_id"].ToString(),
                            EmployeeName = reader["e_name"].ToString(),
                            Status = Convert.ToBoolean(reader["a_status"]),
                            IsRole = Convert.ToBoolean(reader["isRole"]) // Updated to IsRole
                        });
                    }
                }
            }
            catch (SqlException ex)
            {
                throw ex;
            }

            return accounts;
        }

        public bool AddAccount(AccountDTO account)
        {
            string sql = "INSERT INTO Account (a_username, a_password, e_id, a_status, isRole) VALUES (@Username, @Password, @EmployeeId, @Status, @IsRole)";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Username", account.Username),
                new SqlParameter("@Password", account.Password),
                new SqlParameter("@EmployeeId", account.EmployeeId),
                new SqlParameter("@Status", account.Status),
                new SqlParameter("@IsRole", account.IsRole) 
            };

            try
            {
                int rowsAffected = MyExecuteNonQuery(sql, CommandType.Text, parameters);
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }

        public bool UpdateAccount(AccountDTO account)
        {
            string sql = "UPDATE Account SET a_password = @Password, e_id = @EmployeeId, a_status = @Status, isRole = @IsRole WHERE a_username = @Username";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Username", account.Username),
                new SqlParameter("@Password", account.Password),
                new SqlParameter("@EmployeeId", account.EmployeeId),
                new SqlParameter("@Status", account.Status),
                new SqlParameter("@IsRole", account.IsRole) 
            };

            try
            {
                int rowsAffected = MyExecuteNonQuery(sql, CommandType.Text, parameters);
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }

        public bool DeleteAccount(string username)
        {
            string sql = "DELETE FROM Account WHERE a_username = @Username";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Username", username)
            };

            try
            {
                int rowsAffected = MyExecuteNonQuery(sql, CommandType.Text, parameters);
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }

        public List<AccountDTO> SearchAccount(string keyword)
        {
            string sql = @"
                SELECT a.a_username, a.a_password, a.e_id, e.e_name, a.a_status, a.isRole 
                FROM Account a 
                LEFT JOIN Employee e ON a.e_id = e.e_id 
                WHERE a.a_username LIKE @Keyword OR e.e_name LIKE @Keyword";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Keyword", "%" + keyword + "%")
            };
            List<AccountDTO> accounts = new List<AccountDTO>();

            try
            {
                using (SqlDataReader reader = MyExecuteReader(sql, CommandType.Text, parameters))
                {
                    while (reader.Read())
                    {
                        accounts.Add(new AccountDTO
                        {
                            Username = reader["a_username"].ToString(),
                            Password = reader["a_password"].ToString(),
                            EmployeeId = reader["e_id"].ToString(),
                            EmployeeName = reader["e_name"].ToString(),
                            Status = Convert.ToBoolean(reader["a_status"]),
                            IsRole = Convert.ToBoolean(reader["isRole"]) 
                        });
                    }
                }
            }
            catch (SqlException ex)
            {
                throw ex;
            }

            return accounts;
        }

        public List<string> GetENames()
        {
            string sql = "SELECT e_name FROM Employee";
            List<string> names = new List<string>();

            try
            {
                using (SqlDataReader reader = MyExecuteReader(sql, CommandType.Text))
                {
                    while (reader.Read())
                    {
                        names.Add(reader["e_name"].ToString());
                    }
                }
            }
            catch (SqlException ex)
            {
                throw ex;
            }

            return names;
        }

        public string GetEIdByName(string employeeName)
        {
            string sql = "SELECT e_id FROM Employee WHERE e_name = @EmployeeName";
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@EmployeeName", employeeName)
            };

            try
            {
                object result = MyExecuteScalar(sql, CommandType.Text, parameters);
                return result?.ToString();
            }
            catch (SqlException ex)
            {
                throw ex;
            }
        }
    }
}
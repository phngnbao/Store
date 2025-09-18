using System;
using System.Collections.Generic;
using System.Data;
using DAO;
using DTO;

namespace BLL
{
    public class AccountBL
    {
        private readonly AccountDL accountDL;

        public AccountBL()
        {
            accountDL = new AccountDL();
        }

        public AccountDTO Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Tên đăng nhập và mật khẩu không được để trống.");
            }

            AccountDTO account = accountDL.GetAccountByUsernameAndPassword(username, password);
            if (account == null)
            {
                throw new UnauthorizedAccessException("Tên đăng nhập, mật khẩu không đúng hoặc tài khoản đã bị khóa.");
            }

            return account;
        }

        public DataSet GetAllAccounts()
        {
            var accounts = accountDL.GetAllAccounts();
            DataTable dt = new DataTable();
            dt.Columns.Add("a_username", typeof(string));
            dt.Columns.Add("a_password", typeof(string));
            dt.Columns.Add("e_id", typeof(string));
            dt.Columns.Add("e_name", typeof(string));
            dt.Columns.Add("a_status", typeof(bool));
            dt.Columns.Add("isRole", typeof(bool));

            foreach (var account in accounts)
            {
                dt.Rows.Add(account.Username, account.Password, account.EmployeeId, account.EmployeeName, account.Status, account.IsRole);
            }

            DataSet ds = new DataSet();
            ds.Tables.Add(dt);
            return ds;
        }

        public bool AddAccount(AccountDTO account)
        {
          
            if (string.IsNullOrWhiteSpace(account.Username) || string.IsNullOrWhiteSpace(account.Password) || string.IsNullOrWhiteSpace(account.EmployeeId))
            {
                throw new ArgumentException("Tên đăng nhập, mật khẩu và mã nhân viên không được để trống.");
            }

          
            var existingAccounts = accountDL.SearchAccount(account.Username);
            if (existingAccounts.Exists(a => a.Username.Equals(account.Username, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("Tên đăng nhập đã tồn tại.");
            }

            return accountDL.AddAccount(account);
        }

        public bool UpdateAccount(AccountDTO account)
        {
            
            if (string.IsNullOrWhiteSpace(account.Username) || string.IsNullOrWhiteSpace(account.Password) || string.IsNullOrWhiteSpace(account.EmployeeId))
            {
                throw new ArgumentException("Tên đăng nhập, mật khẩu và mã nhân viên không được để trống.");
            }

            return accountDL.UpdateAccount(account);
        }

        public bool DeleteAccount(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Tên đăng nhập không được để trống.");
            }

            return accountDL.DeleteAccount(username);
        }

        public DataSet FindAccount(string keyword)
        {
            var accounts = string.IsNullOrWhiteSpace(keyword) ? accountDL.GetAllAccounts() : accountDL.SearchAccount(keyword);
            DataTable dt = new DataTable();
            dt.Columns.Add("a_username", typeof(string));
            dt.Columns.Add("a_password", typeof(string));
            dt.Columns.Add("e_id", typeof(string));
            dt.Columns.Add("e_name", typeof(string));
            dt.Columns.Add("a_status", typeof(bool));
            dt.Columns.Add("isRole", typeof(bool));

            foreach (var account in accounts)
            {
                dt.Rows.Add(account.Username, account.Password, account.EmployeeId, account.EmployeeName, account.Status, account.IsRole);
            }

            DataSet ds = new DataSet();
            ds.Tables.Add(dt);
            return ds;
        }

        public List<string> GetENames()
        {
            return accountDL.GetENames();
        }

        public string GetEIdByName(string employeeName)
        {
            if (string.IsNullOrWhiteSpace(employeeName))
            {
                throw new ArgumentException("Tên nhân viên không được để trống.");
            }

            return accountDL.GetEIdByName(employeeName);
        }
    }
}
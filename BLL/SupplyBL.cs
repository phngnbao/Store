using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using DAO;
using DTO;

namespace BLL
{
    public class SupplyBL
    {
        private readonly SupplyDL supplyDL;

        public SupplyBL()
        {
            supplyDL = new SupplyDL();
        }

        public List<SupplyDTO> GetAllSupplies()
        {
            return supplyDL.GetAllSupplies();
        }

        public DataSet GetSupplyList()
        {
            string sql = "SELECT s_id, s_name, s_address, s_phone, p_id, s_status FROM Supply";
            return supplyDL.MyFillDataSet(sql, CommandType.Text);
        }

        public bool AddSupply(SupplyDTO supply)
        {
            if (string.IsNullOrWhiteSpace(supply.Id) || string.IsNullOrWhiteSpace(supply.Name) ||
                string.IsNullOrWhiteSpace(supply.Address) || string.IsNullOrWhiteSpace(supply.Phone) ||
                string.IsNullOrWhiteSpace(supply.ProductId))
            {
                throw new ArgumentException("All fields must be filled.");
            }

            if (!IsValidPhoneNumber(supply.Phone))
            {
                throw new ArgumentException("Invalid phone number format. Use 10+ digits or include country code (e.g., +84).");
            }

            if (supplyDL.SupplyExists(supply.Id))
            {
                throw new ArgumentException("Supplier ID already exists.");
            }

            if (!supplyDL.ProductExists(supply.ProductId))
            {
                throw new ArgumentException("Invalid product ID.");
            }

            return supplyDL.AddSupply(supply);
        }

        public bool UpdateSupply(SupplyDTO supply)
        {
            if (string.IsNullOrWhiteSpace(supply.Id) || string.IsNullOrWhiteSpace(supply.Name) ||
                string.IsNullOrWhiteSpace(supply.Address) || string.IsNullOrWhiteSpace(supply.Phone) ||
                string.IsNullOrWhiteSpace(supply.ProductId))
            {
                throw new ArgumentException("All fields must be filled.");
            }

            if (!IsValidPhoneNumber(supply.Phone))
            {
                throw new ArgumentException("Invalid phone number format. Use 10+ digits or include country code (e.g., +84).");
            }

            if (!supplyDL.ProductExists(supply.ProductId))
            {
                throw new ArgumentException("Invalid product ID.");
            }

            return supplyDL.UpdateSupply(supply);
        }

        public bool DeleteSupply(string s_id)
        {
            if (string.IsNullOrWhiteSpace(s_id))
            {
                throw new ArgumentException("Supplier ID is required.");
            }

            return supplyDL.DeleteSupply(s_id);
        }

        public DataSet FindSupply(string keyword)
        {
            string sql = "SELECT s_id, s_name, s_address, s_phone, p_id, s_status " +
                        "FROM Supply " +
                        "WHERE s_id LIKE @keyword OR s_name LIKE @keyword OR s_address LIKE @keyword OR s_phone LIKE @keyword";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@keyword", "%" + keyword + "%")
        };
            return supplyDL.MyFillDataSet(sql, CommandType.Text, parameters);
        }

        public List<string> GetProductNames()
        {
            return supplyDL.GetProductNames();
        }

        public string GetProductIdByName(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name is required.");
            return supplyDL.GetProductIdByName(productName);
        }

        public string AutoGenerateSupplyId()
        {
            return supplyDL.AutoGenerateSupplyId();
        }

        public string GetProductNameForSupplier(string s_id)
        {
            if (string.IsNullOrWhiteSpace(s_id))
                return null;

            string sql = "SELECT p_id FROM Supply WHERE s_id = @s_id";
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@s_id", s_id)
        };
            object p_id = supplyDL.MyExecuteScalar(sql, CommandType.Text, parameters);
            if (p_id != null && p_id != DBNull.Value)
            {
                return supplyDL.GetProductNameById(p_id.ToString());
            }
            return null;
        }

        private bool IsValidPhoneNumber(string phone)
        {
            string pattern = @"^\+?\d{10,}$|^\d{10,}$";
            return Regex.IsMatch(phone.Replace(" ", "").Replace("-", ""), pattern);
        }
    }

}
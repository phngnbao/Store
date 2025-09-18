using DAL;
using DTO;
using System.Data;

namespace BLL
{
    public class BillBL
    {
        private BillDL billDL;

        public BillBL()
        {
            billDL = new BillDL();
        }

        public bool AddBill(BillDTO bill)
        {
            return billDL.AddBill(bill);
        }

        public DataTable GetAllBills()
        {
            return billDL.GetAllBills();
        }

        public BillDTO GetBillById(string billId)
        {
            return billDL.GetBillById(billId);
        }

        public DataTable GetCustomerList()
        {
            return billDL.GetCustomerList();
        }

        public string GetCustomerIdByName(string customerName)
        {
            if (string.IsNullOrEmpty(customerName))
            {
                return string.Empty;
            }
            return billDL.GetCustomerIdByName(customerName);
        }

        public string GetCustomerPoint(string customerName)
        {
            if (string.IsNullOrEmpty(customerName))
            {
                return "0";
            }
            return billDL.GetCustomerPoint(customerName).ToString();
        }

        public string GetEmployeeName(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId))
            {
                return string.Empty;
            }
            return billDL.GetEmployeeName(employeeId);
        }

        public string GetCustomerName(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
            {
                return string.Empty;
            }
            return billDL.GetCustomerName(customerId);
        }

        public DataSet FindBills(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                DataSet ds = new DataSet();
                ds.Tables.Add(GetAllBills());
                return ds;
            }
            return billDL.FindBills(keyword);
        }

        public bool DeleteBill(string billId)
        {
            if (string.IsNullOrEmpty(billId))
            {
                return false;
            }
            return billDL.DeleteBill(billId);
        }
    }
}
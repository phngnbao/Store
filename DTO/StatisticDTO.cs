using System;

namespace DTO
{
    public class StatisticDTO
    {
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public int QuantitySold { get; set; }
        public DateTime BillDate { get; set; }
        public decimal TotalPay { get; set; }
        public string CustomerID { get; set; }
        public string EmployeeID { get; set; }

        public StatisticDTO() { }

        public StatisticDTO(string productID, string productName, int quantitySold, DateTime billDate, decimal totalPay, string customerID, string employeeID)
        {
            ProductID = productID;
            ProductName = productName;
            QuantitySold = quantitySold;
            BillDate = billDate;
            TotalPay = totalPay;
            CustomerID = customerID;
            EmployeeID = employeeID;
        }
    }
}
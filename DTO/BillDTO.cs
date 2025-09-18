using System;

namespace DTO
{
    public class BillDTO
    {
        public string BillId { get; set; }
        public DateTime BillDate { get; set; }
        public float TotalPay { get; set; }
        public string EmployeeId { get; set; }
        public string CustomerId { get; set; }
        public bool Status { get; set; }

        public BillDTO() { }

        public BillDTO(string billId, DateTime billDate, float totalPay, string employeeId, string customerId, bool status)
        {
            BillId = billId;
            BillDate = billDate;
            TotalPay = totalPay;
            EmployeeId = employeeId;
            CustomerId = customerId;
            Status = status;
        }
    }
}
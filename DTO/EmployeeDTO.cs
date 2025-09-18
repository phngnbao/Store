using System;

namespace DTO
{
    public class EmployeeDTO
    {
        public string EmployeeID { get; set; }
        public string Name { get; set; }
        public bool Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public bool Position { get; set; } 
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public bool Status { get; set; } 
    }
}
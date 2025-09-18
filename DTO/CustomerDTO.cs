using System;

namespace DTO
{
    public class CustomerDTO
    {
        public string CustomerID { get; set; }
        public string Name { get; set; }
        public bool Gender { get; set; } 
        public DateTime BirthDate { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public int Point { get; set; }
        public bool Status { get; set; }

        public CustomerDTO()
        {
        }

        public CustomerDTO(string customerID, string name, bool gender, DateTime birthDate,
            string address, string phone, int point, bool status)
        {
            CustomerID = customerID;
            Name = name;
            Gender = gender;
            BirthDate = birthDate;
            Address = address;
            Phone = phone;
            Point = point;
            Status = status;
        }
    }
}
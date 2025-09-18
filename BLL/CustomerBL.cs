using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DTO;
using DAO;

namespace BLL
{
    public class CustomerBL
    {
        private readonly CustomerDL customerDL;

        public CustomerBL()
        {
            customerDL = new CustomerDL();
        }

        public List<CustomerDTO> GetAllCustomers()
        {
            return customerDL.GetAllCustomers();
        }

        public CustomerDTO GetCustomerByID(string customerID)
        {
            if (string.IsNullOrWhiteSpace(customerID))
                throw new ArgumentException("Mã khách hàng không được để trống.");

            return customerDL.GetCustomerByID(customerID);
        }

        public List<CustomerDTO> SearchCustomers(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllCustomers();

            return customerDL.SearchCustomers(keyword);
        }

        public bool AddCustomer(CustomerDTO customer)
        {
            ValidateCustomer(customer);
            return customerDL.AddCustomer(customer);
        }

        public bool UpdateCustomer(CustomerDTO customer)
        {
            ValidateCustomer(customer);
            return customerDL.UpdateCustomer(customer);
        }

        public bool DeleteCustomer(string customerID)
        {
            if (string.IsNullOrWhiteSpace(customerID))
                throw new ArgumentException("Mã khách hàng không được để trống.");

            return customerDL.DeleteCustomer(customerID);
        }

        private void ValidateCustomer(CustomerDTO customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (string.IsNullOrWhiteSpace(customer.CustomerID))
                throw new ArgumentException("Mã khách hàng không được để trống.");

            if (string.IsNullOrWhiteSpace(customer.Name))
                throw new ArgumentException("Tên khách hàng không được để trống.");

            if (customer.BirthDate > DateTime.Now)
                throw new ArgumentException("Ngày sinh không hợp lệ.");

            if (!string.IsNullOrEmpty(customer.Phone) && !Regex.IsMatch(customer.Phone, @"^\d{10}$"))
                throw new ArgumentException("Số điện thoại phải gồm 10 chữ số.");

            if (customer.Point < 0)
                throw new ArgumentException("Điểm không được âm.");
        }
    }
}
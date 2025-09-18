using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DAO;
using DTO;

namespace BLL
{
    public class EmployeeBL
    {
        private EmployeeDL employeeDL;

        public EmployeeBL()
        {
            employeeDL = new EmployeeDL();
        }

        public List<EmployeeDTO> GetAllEmployees()
        {
            return employeeDL.GetAllEmployees();
        }

        public bool AddEmployee(EmployeeDTO employee)
        {
            if (!ValidateEmployee(employee))
                return false;

            return employeeDL.AddEmployee(employee);
        }

        public bool UpdateEmployee(EmployeeDTO employee)
        {
            if (!ValidateEmployee(employee))
                return false;

            return employeeDL.UpdateEmployee(employee);
        }

        public bool DeleteEmployee(string employeeID)
        {
            if (string.IsNullOrEmpty(employeeID))
                throw new ArgumentException("Mã nhân viên không được để trống.");

            return employeeDL.DeleteEmployee(employeeID);
        }

        public List<EmployeeDTO> SearchEmployees(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
                return employeeDL.GetAllEmployees();

            return employeeDL.SearchEmployees(keyword);
        }

        public string GenerateEmployeeID()
        {
            var employees = GetAllEmployees();
            int maxID = employees.Any() ? employees.Max(e => int.Parse(e.EmployeeID.Replace("NV", ""))) : 0;
            return $"NV{(maxID + 1):D3}";
        }

        private bool ValidateEmployee(EmployeeDTO employee)
        {
            if (string.IsNullOrEmpty(employee.EmployeeID) || string.IsNullOrEmpty(employee.Name) ||
                string.IsNullOrEmpty(employee.Address) || string.IsNullOrEmpty(employee.Phone))
            {
                throw new ArgumentException("Vui lòng điền đầy đủ thông tin nhân viên.");
            }

            if (!Regex.IsMatch(employee.Phone, @"^\d{10}$"))
            {
                throw new ArgumentException("Số điện thoại phải có đúng 10 chữ số.");
            }

            if (employee.Salary <= 0)
            {
                throw new ArgumentException("Lương phải lớn hơn 0.");
            }

            if (employee.BirthDate > DateTime.Now.AddYears(-18))
            {
                throw new ArgumentException("Nhân viên phải từ 18 tuổi trở lên.");
            }

            if (employee.HireDate > DateTime.Now)
            {
                throw new ArgumentException("Ngày nhận việc không thể ở tương lai.");
            }

            return true;
        }
    }
}
namespace DTO
{
    public class AccountDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string EmployeeId { get; set; }
        public bool Status { get; set; }
        public bool IsRole { get; set; } 
        public string EmployeeName { get; set; }

        public AccountDTO()
        {
        }

        public AccountDTO(string username, string password, string employeeId, bool status, bool isRole, string employeeName = null)
        {
            Username = username;
            Password = password;
            EmployeeId = employeeId;
            Status = status;
            IsRole = isRole;
            EmployeeName = employeeName;
        }
    }
}
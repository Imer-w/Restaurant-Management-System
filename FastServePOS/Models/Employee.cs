namespace FastServePOS.Models
{
    public sealed class Employee
    {
        public int EmployeeId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string PinCode { get; set; }
        public string RfidCardId { get; set; }
        public UserRole Role { get; set; }
        public decimal Salary { get; set; }
        public string ShiftName { get; set; }
        public bool IsActive { get; set; }
    }
}

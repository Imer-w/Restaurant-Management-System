using System;

namespace FastServePOS.Models
{
    public sealed class UserSession
    {
        public int UserId { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public UserRole Role { get; set; }
        public DateTime LoginTime { get; set; }
        public string ShiftName { get; set; }
    }
}

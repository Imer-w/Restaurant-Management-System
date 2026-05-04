using System.Collections.Generic;
using FastServePOS.Models;

namespace FastServePOS.Repositories
{
    public sealed class UserRepository : BaseRepository
    {
        public IList<Employee> GetActiveUsers()
        {
            var employeeRepository = new EmployeeRepository();
            return employeeRepository.GetAllEmployees();
        }

        public UserSession FindUserSession(string username)
        {
            var authRepository = new AuthRepository();
            return authRepository.LoginByUsername(username);
        }
    }
}

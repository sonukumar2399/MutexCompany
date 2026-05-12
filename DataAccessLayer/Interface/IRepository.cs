using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interface
{
    public interface IRepository
    {
        public Task<bool> Authenticate(Admin admin);
        public Task<bool> AddEmployee(Employee newEmployee);
        public Task<Employee> GetDetails(int id);
        public Task<List<Employee>> GetEmployees();

    }
}

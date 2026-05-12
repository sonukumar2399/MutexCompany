using DataAccessLayer.Interface;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class EmployeeService :IRepository
    {
        public readonly EmployeeContext _context;
        public EmployeeService(EmployeeContext context)
        {
            _context = context;
        }
        public async Task<bool> Authenticate(Admin admin)
        {
            var res = await (from e in _context.Admin select e).AnyAsync(x => x.Email == admin.Email && x.Password == admin.Password);
            return res;
        }
        public async Task<bool> AddEmployee(Employee newEmployee)
        {
            await _context.Employee.AddAsync(newEmployee);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<Employee> GetDetails(int id)
        {
            var res = await (from e in _context.Employee select e).FirstOrDefaultAsync(x => x.Id == id);
            return res;
        }
        public async Task<List<Employee>> GetEmployees()
        {
            var res = await (from e in _context.Employee select e).ToListAsync();
            return res;
        }
    }
}

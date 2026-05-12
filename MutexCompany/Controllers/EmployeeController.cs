using DataAccessLayer.Interface;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace MutexCompany.Controllers
{
    public class EmployeeController : Controller
    {
        public readonly IRepository _repo;
        public EmployeeController(IRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(Admin userDetail)
        {
            var res = new DataAccessLayer.Models.Admin
            {
                Email = userDetail.Email,
                Password = userDetail.Password,
            };
            var result = await _repo.Authenticate(res);
            if (result)
            {
                return RedirectToAction("Show");
            }
            return View(userDetail);
        }
        [HttpGet]
        public async Task<IActionResult> Show()
        {
            var res = await _repo.GetEmployees();
            return View(res);
        }

        [HttpGet]
        public async Task<IActionResult> MoreDetails(int id)
        {
            var res = await _repo.GetDetails(id);
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Employee data)
        {
            var res = new DataAccessLayer.Models.Employee
            {
                EmpName = data.EmpName,
                EmpDept = data.EmpDept,
                EmpSalary = data.EmpSalary,
                Location = data.Location
            };
            var result = await _repo.AddEmployee(res);
            if (result)
            {
                return RedirectToAction("Show");
            }
            return View(data);
        }
        public IActionResult Homepage()
        {
            return View();
        }
    }
}

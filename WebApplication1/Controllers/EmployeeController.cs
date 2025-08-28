using BL.DTO;
using BL.Service;
using DAL.Model;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;

        public EmployeeController(IEmployeeService employeeService, IDepartmentService departmentService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
        }

        public IActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees().ToList();
            return View(employees);
        }




        // GET: Create
        public IActionResult Create()
        {
            PopulateDepartmentsDropDown();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeResponse employeeDto)
        {
            if (ModelState.IsValid)
            {
                var employee = new Employee
                {
                    Name = employeeDto.Name,
                    Salary = employeeDto.Salary,
                    DepartmentId = employeeDto.DepartmentId
                };

                _employeeService.AddEmployee(employee);
                return RedirectToAction(nameof(Index));
            }

            PopulateDepartmentsDropDown(employeeDto.DepartmentId);
            return View(employeeDto);
        }



        // GET: Edit
        public IActionResult Edit(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();

            var employeeDto = new EmployeeResponse
            {
                Id = employee.Id,
                Name = employee.Name,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId
            };

            PopulateDepartmentsDropDown(employee.DepartmentId);
            return View(employeeDto);
        }


        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EmployeeResponse employeeDto)
        {
            if (ModelState.IsValid)
            {
                var employee = new Employee
                {
                    Id = employeeDto.Id,
                    Name = employeeDto.Name,
                    Salary = employeeDto.Salary,
                    DepartmentId = employeeDto.DepartmentId
                };

                _employeeService.UpdateEmployee(employee);
                return RedirectToAction(nameof(Index));
            }

            PopulateDepartmentsDropDown(employeeDto.DepartmentId);
            return View(employeeDto);
        }


        // Delete
        // Delete
        public IActionResult Delete(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();

            var employeeDto = new EmployeeResponse
            {
                Id = employee.Id,
                Name = employee.Name,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId
            };

            return View(employeeDto);
        }

        // Details
        public IActionResult Details(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null) return NotFound();

            var department = _departmentService.GetDepartmentById(employee.DepartmentId);

            var employeeDto = new EmployeeResponse
            {
                Id = employee.Id,
                Name = employee.Name,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,
                Department = new DepartmentResponse
                {
                    id = department.id,
                    name = department.name
                }
            };

            return View(employeeDto);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _employeeService.DeleteEmployee(id);
            return RedirectToAction(nameof(Index));
        }

      
        private void PopulateDepartmentsDropDown(object selectedDepartment = null)
        {
            var departments = _departmentService.GetAllDepartments()
                                .Select(d => new { d.id, d.name })
                                .ToList();
            ViewBag.Departments = new SelectList(departments, "id", "name", selectedDepartment);
        }

        

    }
}

using BL.DTO;
using BL.Service;
using DAL.Model;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        public IActionResult Index()
        {
            var departments = _departmentService.GetAllDepartments(); 
            return View(departments); 
        }

        public IActionResult Details(int id)
        {
            var department = _departmentService.GetDepartmentById(id); 
            if (department == null) return NotFound();
            return View(department); 
        }


        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartmentResponse department)
        {
            if (ModelState.IsValid)
            {
             
                var dept = new Department { Name = department.name };
                _departmentService.AddDepartment(dept);
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }


        // GET: Edit
        public IActionResult Edit(int id)
        {
            var department = _departmentService.GetDepartmentById(id);
            if (department == null) return NotFound();

            var deptDto = new DepartmentResponse
            {
                id = department.id,
                name = department.name
            };

            return View(deptDto);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DepartmentResponse department)
        {
            if (ModelState.IsValid)
            {
                var dept = new Department
                {
                    Id = department.id,
                    Name = department.name
                };

                _departmentService.UpdateDepartment(dept);
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }


        public IActionResult Delete(int id)
        {
            var department = _departmentService.GetDepartmentById(id);
            if (department == null) return NotFound();

            var deptDto = new DepartmentResponse
            {
                id = department.id,
                name = department.name
            };

            return View(deptDto);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _departmentService.DeleteDepartment(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

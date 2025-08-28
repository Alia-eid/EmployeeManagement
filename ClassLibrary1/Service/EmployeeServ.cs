using BL.DTO;
using BL.Extansions;
using DAL.Model;
using DAL.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service
{
    public class EmployeeServ : IEmployeeService
    {

         IEmployeeRepo _employeeRepo;

        public EmployeeServ(IEmployeeRepo employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        public IEnumerable<EmployeeResponse> GetAllEmployees()
        {
            return _employeeRepo.GetAll().Select(e => e.ToResponse());
        }

        public EmployeeResponse GetEmployeeById(int id)
        {
            var employee = _employeeRepo.GetById(id);
            if (employee == null) return null; 
            return employee.ToResponse();
        }

        public void AddEmployee(Employee employee)
        {
            _employeeRepo.Add(employee);
        }

        public void UpdateEmployee(Employee employee)
        {
            _employeeRepo.Update(employee);
        }

        public void DeleteEmployee(int id)
        {
            _employeeRepo.Delete(id);
        }
    }
}


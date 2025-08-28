using DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repo
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public EmployeeRepo(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public IEnumerable<Employee> GetAll()
        {
            return _applicationDbContext.Employees.Include(e => e.Department).ToList();
        }

        public Employee GetById(int id)
        {
            return _applicationDbContext.Employees
                .Include(e => e.Department)
                .FirstOrDefault(e => e.Id == id);
        }

        public void Add(Employee employee)
        {
            _applicationDbContext.Employees.Add(employee);
            _applicationDbContext.SaveChanges();
        }

        public void Update(Employee employee)
        {
            _applicationDbContext.Employees.Update(employee);
            _applicationDbContext.SaveChanges();
        }

        public void Delete(int id)
        {
            var employee = _applicationDbContext.Employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                _applicationDbContext.Employees.Remove(employee);
                _applicationDbContext.SaveChanges();
            }
        }
    }
}

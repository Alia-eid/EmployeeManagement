using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repo
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public DepartmentRepo(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        // Get all departments
        public IEnumerable<Department> GetAll()
        {
            return _applicationDbContext.Departments.ToList();
        }

        // Get department by Id
        public Department? GetById(int id)
        {
            return _applicationDbContext.Departments.FirstOrDefault(d => d.Id == id);
        }

        // Add department
        public int Add(Department department)
        {
            _applicationDbContext.Departments.Add(department);
            return _applicationDbContext.SaveChanges();
        }

        // Update department
        public int Update(Department department)
        {
            _applicationDbContext.Departments.Update(department);
            return _applicationDbContext.SaveChanges();
        }

        // Delete department
        public int Delete(int id)
        {
            var dept = _applicationDbContext.Departments.FirstOrDefault(d => d.Id == id);
            if (dept != null)
            {
                _applicationDbContext.Departments.Remove(dept);
                return _applicationDbContext.SaveChanges();
            }
            return 0; // مفيش ديبارتمنت بالـ Id ده
        }
    }
}
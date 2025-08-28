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
    public class DepartmentServ : IDepartmentService
    {
        IDepartmentRepo _departmentRepo;

        public DepartmentServ(IDepartmentRepo departmentRepo)
        {
            _departmentRepo = departmentRepo;
        }
        public IEnumerable<DepartmentResponse> GetAllDepartments()
        {
            return _departmentRepo.GetAll().Select(d => d.ToResponse());
        }

        public DepartmentResponse GetDepartmentById(int id)
        {
            var department = _departmentRepo.GetById(id);
            if (department == null)
                return null; 
            return department.ToResponse();
        }


        public void AddDepartment(Department department)
        {
            _departmentRepo.Add(department);
        }

        public void UpdateDepartment(Department department)
        {
            _departmentRepo.Update(department);
        }

        public void DeleteDepartment(int id)
        {
            _departmentRepo.Delete(id);
        }

    }
}

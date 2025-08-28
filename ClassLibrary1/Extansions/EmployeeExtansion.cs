using BL.DTO;
using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Extansions
{
    public static class EmployeeExtansion
    {

        public static EmployeeResponse ToResponse(this Employee employee)
        {
            return new()
            {
                Id = employee.Id,
                Name = employee.Name,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,
                Department = employee.Department?.ToResponse() 
            };
        }
    }
}

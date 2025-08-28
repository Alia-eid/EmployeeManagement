using BL.DTO;
using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Extansions
{
    internal static class DepartmentExtansion
    {
        public static DepartmentResponse ToResponse(this Department department) {
            return new()
            {
                id=department.Id,
                name=department.Name
                
            };
        }
       
    }
}

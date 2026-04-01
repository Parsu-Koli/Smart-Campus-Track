using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCT_BLL.DTOs.Department
{
    public class DepartmentReadDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public bool IsActive { get; set; }
    }
}

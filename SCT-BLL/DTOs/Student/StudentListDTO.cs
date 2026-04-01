using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCT_BLL.DTOs.Student
{
    public class StudentListDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string RollNumber { get; set; } = null!;
        public int Attendance { get; set; }
        public bool IsActive { get; set; }
    }
}

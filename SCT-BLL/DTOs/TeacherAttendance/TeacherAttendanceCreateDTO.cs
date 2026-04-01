using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCT_BLL.DTOs.TeacherAttendance
{
    public class TeacherAttendanceCreateDTO
    {
        [Required] 
        public int TeacherId { get; set; }

        [Required] 
        public int ClassId { get; set; }

        [Required][DataType(DataType.Date)] 
        public DateTime Date { get; set; }

        [Required][DataType(DataType.DateTime)] 
        public DateTime CheckInTime { get; set; }

        [DataType(DataType.DateTime)] 
        public DateTime? CheckOutTime { get; set; }

        public int ScheduleId { get; set; }

       
    }
}

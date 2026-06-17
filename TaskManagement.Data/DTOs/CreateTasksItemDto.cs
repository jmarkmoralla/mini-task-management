using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Data.DTOs
{
    public class CreateTasksItemDto
    {
        public int TaskId { get; set; }
        public string ItemName { get; set; }
        public int? EmployeeId { get; set; }
    }
}

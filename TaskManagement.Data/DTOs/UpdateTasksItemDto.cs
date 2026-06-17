using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Data.DTOs
{
    public class UpdateTasksItemDto
    {
        public string ItemName { get; set; }
        public string Status { get; set; }
        public int? EmployeeId { get; set; }
    }
}

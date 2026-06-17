using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Data.DTOs
{
    public class TasksItemDto
    {
        public int TaskItemId { get; set; }
        public int TaskId { get; set; }
        public string ItemName { get; set; }
        public string Status { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

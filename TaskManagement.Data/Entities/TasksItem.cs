using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Data;

namespace TaskManagement.Data.Entities
{
    public class TasksItem
    {
        public int TaskItemId { get; set; }
        public int TaskId { get; set; }
        public virtual Tasks Task { get; set; }
        public string ItemName { get; set; }
        public TaskItemStatus Status { get; set; }
        public int? EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

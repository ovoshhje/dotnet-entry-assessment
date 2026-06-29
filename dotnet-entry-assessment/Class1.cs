using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotnet_entry_assessment
{
    public enum Status
        { 
        New,
        Done
    }
    public class TaskItem
    {
        public TaskItem(String name, DateTime deadLine)
        {
            id = Guid.NewGuid();
            Name = name;
            Status = Status.New;
            deadLine = deadLine;
        }
        public Guid id { get; set; }
        public String Name { get; set; }
        public Status Status { get; set; }
        public DateTime Deadline { get; set; }
    }

}


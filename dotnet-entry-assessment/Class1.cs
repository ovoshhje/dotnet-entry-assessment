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
        Guid id;
        string Name;
        Status Status;
        DateTime Deadline;
    }
}

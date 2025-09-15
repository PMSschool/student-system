using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_8.models
{
    internal class Student
    {
        public int StudentId { get; set; }
        public DateTime Birthday { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }

        public DateTime RegisteredOn { get; set; }

        public List<Course>? courses { get; set; }
        public List<HomeworkSubmissions>? homeworkSubmissions { get; set; }
    }
}

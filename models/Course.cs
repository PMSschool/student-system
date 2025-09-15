using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_8.models
{
    internal class Course
    {
        public int CourseId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal price { get; set; }
        public List<Student>? students { get; set; }
        public List<Resources>? resources { get; set; }
        public List<HomeworkSubmissions>? homeworkSubmissions { get; set; }

    }
}

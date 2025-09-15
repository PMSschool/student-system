using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_8.models
{
    [PrimaryKey(nameof(StudentId), nameof(CourseId))]
    internal class StudentCourses
    {
        public int StudentId { get; set; }
        public Student? student { get; set; }
        public int CourseId { get; set; }
        public Course? courses { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_8.models
{
    enum contentType
    {
        Application,
        PDF,
        ZIP
    }
    internal class HomeworkSubmissions
    {
        public int HomeworkId { get; set; }
        public int Content { get; set; }
        public  contentType contentType { get; set; }
        public DateTime SubmissionTime { get; set; }
        public int StudentId { get; set; }
    }
}

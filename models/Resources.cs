using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_8.models
{
    enum ResourceType
    {
        video,
        presentation,
        document,
        other
    }
    internal class Resources
    {
        public int ResourcesId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string URL { get; set; }
        public ResourceType resourceType { get; set; }
        public int CourseId { get; set; }
    }
}

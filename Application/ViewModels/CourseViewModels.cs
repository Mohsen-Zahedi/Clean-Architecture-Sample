using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    public class CourseViewModels
    {
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
    }
}

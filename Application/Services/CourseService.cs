using Application.Interfaces;
using Application.ViewModels;
using Domain.Interfaces;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }
        public CourseViewModels GetCourses()
        {
            return new CourseViewModels()
            {
                Courses = _courseRepository.GetCourses()
            };

        }

        public Course GetSingleCourseById(int courseId)
        {
            var course = _courseRepository.GetSingleCourse(courseId);
            return course;
        }
    }
}

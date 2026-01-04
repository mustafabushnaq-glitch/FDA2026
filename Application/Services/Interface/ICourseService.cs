using Application.DTOs.Course;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interface
{
    public interface ICourseService
    {
        Task CreateCourse(CreateCourseDto input);
        Task UpdateCourse(int courseId, CreateCourseDto input);
        Task DeleteCourse(int courseId);

        Task<CourseListDto> GetCourseByName(string CourseName);
        Task<CourseListDto> GetCourseByCategory(string CourseCategory);
        Task<List<CourseListDto>> GetCourseList();
        Task<CourseListDto> GetCourseById(int courseId);
        Task StudentCourses(StudentCoursesDto input);
    }
}

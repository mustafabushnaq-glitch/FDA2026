using Application.DTOs.Course;
using Application.Repositories.Interface;
using Application.Services.Interface;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly IGenericRepository<Course> _courseRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CourseService(IGenericRepository<Course> courseRepo,IHttpContextAccessor httpContextAccessor)
        {
            _courseRepo = courseRepo;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task CreateCourse(CreateCourseDto input)
        {
            var newCourse = new Course
            {
                Title = input.Title,
                Description = input.Description,
                StartDate = input.StartDate,
                EndDate = input.EndDate,
                Category = input.Category
            };
            await _courseRepo.Insert(newCourse);
            await _courseRepo.SaveChanges();
        }
        public async Task UpdateCourse(int courseId, CreateCourseDto input)
        {
            var existingCourse = await _courseRepo.GetById(courseId);
            if (existingCourse == null)
            {
                throw new Exception("Course not found");
            }
            if (existingCourse.StartDate <= DateTime.Now)
            {
                throw new Exception(" Updateing is not allowed.");
            }
            existingCourse.Title = input.Title;
            existingCourse.Description = input.Description;
            existingCourse.StartDate = input.StartDate;
            existingCourse.EndDate = input.EndDate;
            existingCourse.Category = input.Category;


            _courseRepo.Update(existingCourse);
            await _courseRepo.SaveChanges();
        }

        public async Task DeleteCourse(int courseId)
        {
            var existingCourse = await _courseRepo.GetAll()
                .Include(x => x.Enrollments).FirstOrDefaultAsync(x => x.Id == courseId);
            if (existingCourse == null)
            {
                throw new Exception("Course not found");
            }
            if (existingCourse.StartDate <= DateTime.Now)
            {
                throw new Exception("Deleting is not allowed.");
            }
            if (existingCourse.Enrollments.Any())
            {
                throw new Exception("Cannot delete course with enrolled students.");
            }
            await _courseRepo.Delete(existingCourse);
            await _courseRepo.SaveChanges();
        }
       

        public async Task<CourseListDto> GetCourseByName(string CourseName)
        {
            var courses = await _courseRepo.GetAll()
                .FirstOrDefaultAsync(c => c.Title.Trim().ToLower() == CourseName.Trim().ToLower());
            if (courses == null)
            {
                throw new Exception("Course not found");

            }
            var courseDto = new CourseListDto
            {
                Id = courses.Id,
                Title = courses.Title,
                Description = courses.Description,
                StartDate = courses.StartDate,
                EndDate = courses.EndDate,
                Category = courses.Category
            };
            return courseDto;

        }

        public async Task<CourseListDto> GetCourseByCategory(string CourseCategory)
        {
            var courses = await _courseRepo.GetAll()
                .FirstOrDefaultAsync(c => c.Category.ToString().Trim().ToLower() == CourseCategory.Trim().ToLower());
            if (courses == null)
            {
                throw new Exception("Course not found");
            }
            var courseDto = new CourseListDto
            {
                Id = courses.Id,
                Title = courses.Title,
                Description = courses.Description,
                StartDate = courses.StartDate,
                EndDate = courses.EndDate,
                Category = courses.Category
            };
            return courseDto;



        }

        public Task<List<CourseListDto>> GetCourseList()
        {
            var courses = _courseRepo.GetAll().Select(c => new CourseListDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Category = c.Category
            }).ToListAsync();
            return courses;
        }
        public async Task<CourseListDto> GetCourseById(int courseId)
        {
            var course = await _courseRepo.GetById(courseId);
            if (course == null)
            {
                throw new Exception("Course not found");
            }
            var courseDto = new CourseListDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                StartDate = course.StartDate,
                EndDate = course.EndDate,
                Category = course.Category
            };
            return courseDto;
        }

        public Task StudentCourses(StudentCoursesDto input)
        {
            throw new NotImplementedException();
        }

        //public Task<List<CourseListDto>> GetMyCourses()
        //{
        //    var userIdClaim = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    var userId = Convert.ToInt32(userIdClaim);
        //    var courses = _courseRepo.GetAll().Where(c => c.studentId == courseId)
        //        .Select(c => new CourseListDto
        //    {
        //        Id = c.Id,
        //        Title = c.Title,
        //        Description = c.Description,
        //        StartDate = c.StartDate,
        //        EndDate = c.EndDate,
        //        Category = c.Category
        //    }).ToListAsync();
        //    return courses;
        //}
    }
}






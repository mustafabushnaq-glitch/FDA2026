using Application.DTOs.Auth;
using Application.DTOs.Student;
using Application.Repositories.Interface;
using Application.Services.Interface;
using Application.Services.Interface;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Application.Services
{
    public class StudantService : IStudentService
    {
        private readonly IHttpContextAccessor _IHttpCintextAccesser;
        private readonly IGenericRepository<User> _userRepo;
        private readonly IGenericRepository<Student> _studantRepo;
        private readonly IGenericRepository<Role> _roleRepo;

        public StudantService(IHttpContextAccessor httpCintextAccesser, IGenericRepository<User> userRepo, IGenericRepository<Student> studantRepo, IGenericRepository<Role> roleRepo)
        {
            _IHttpCintextAccesser = httpCintextAccesser;
            _userRepo = userRepo;
            _studantRepo = studantRepo;
            _roleRepo = roleRepo;
        }

        public async Task CreateStudent(RegisterStudentDto input)
        { 
             var newstudent = await _studantRepo.GetAll()
                .AnyAsync(s => s.User.Name == input.Name);
            if (newstudent) {
                throw new Exception("Student with this email already exists");
            }
            var student = new Student
            {
                User = new User
                {
                    Name = input.Name,
                    Email = input.Email,
                    PhoneNumber = input.PhoneNumber,
                    Password = input.Password,
                },
                BirthDate = input.BirthDate,
                UniversityName = input.UniversityName,
            };
            await _studantRepo.Insert(student);
            await _studantRepo.SaveChanges();

        }

        public async Task DeleteUser(int id)
        {
            var student = await  _studantRepo.GetAll()
                .FirstOrDefaultAsync(s => s.UserId == id);
            if (student == null)
                {
                throw new Exception("Student not found");
            }
            _studantRepo.Delete(student);
            await _studantRepo.SaveChanges();

        }

        public Task<List<ListOfStudentsDto>> GetAllStudents()
        {
            var studentslist = _studantRepo.GetAll().Select(x => new ListOfStudentsDto
            {
                Id = x.Id,
                Name = x.User.Name,
                Email = x.User.Email,
                PhoneNumber = x.User.PhoneNumber,
            }).ToListAsync();
             
            return studentslist;
        }

        public async Task<ListOfStudentsDto> GetStudentById(int id)
        {
          var student = await _studantRepo.GetById(id);
            if (student == null)
            {
                throw new Exception("Student not found");
            }
            var studentDto = new ListOfStudentsDto
            {
                Id = student.Id,
                Name = student.User.Name,
                Email = student.User.Email,
                PhoneNumber = student.User.PhoneNumber,
            };
            return studentDto;


        }

        public async Task RegisterStudentAccessor(RegisterStudentDto input)
        {
            string passwordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
            bool passwordValidate = Regex.IsMatch(input.Password, passwordPattern);
            if (!passwordValidate)
            {
                throw new Exception("Passowrd is weaks");
            }

            string emailPattern = @"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[A-Za-z]{2,}$";
            bool emailValidate = Regex.IsMatch(input.Email, emailPattern);
            if (!emailValidate)
            {
                throw new Exception("Email is not valid");
            }

            string mobilePattern = @"^(?:\+?962|00962)?0?7[7-9]\d{7}$";
            bool phoneValidate = Regex.IsMatch(input.PhoneNumber, mobilePattern);
            if (!phoneValidate)
            {
                throw new Exception("Phone number is not valid");
            }

            var studantRoleId = (await _roleRepo.GetAll()
                .FirstOrDefaultAsync(r => r.code == SystemRole.Student))?.Id;

            var userobj = new User();
            userobj.Name = input.Name;
            userobj.Email = input.Email;
            userobj.PhoneNumber = input.PhoneNumber;
            userobj.RoleId = studantRoleId.Value;


            var passwordHasher = new PasswordHasher<User>();
            userobj.Password = passwordHasher.HashPassword(userobj, input.Password);

            await _userRepo.Insert(userobj);
            await _userRepo.SaveChanges();

            await _studantRepo.Insert(new Student
            {
                UserId = userobj.Id,
                BirthDate = input.BirthDate,
                UniversityName = input.UniversityName,
            });

            await _studantRepo.SaveChanges();
        }
        public async Task UpdateStudent(int id, UpdateStudentDto input)
        {
            var student = await _studantRepo.GetById(id);
            if (student == null)
            {
                throw new Exception("Student not found");
            }
            student.User.Name = input.Name;
            student.User.Email = input.Email;
            student.User.PhoneNumber = input.PhoneNumber;
            student.BirthDate = input.BirthDate;
            student.UniversityName = input.UniversityName;

            _studantRepo.Update(student);
            await _studantRepo.SaveChanges();

        }




    }

}


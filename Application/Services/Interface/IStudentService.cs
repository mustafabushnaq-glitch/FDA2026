using Application.DTOs.Student;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interface
{
    public interface IStudentService
    {
        Task RegisterStudentAccessor(RegisterStudentDto input);
        Task UpdateStudent(int id, UpdateStudentDto user);
        Task DeleteUser(int id);
        Task CreateStudent(RegisterStudentDto input); 
         Task<ListOfStudentsDto> GetStudentById(int id);
        Task<List<ListOfStudentsDto>> GetAllStudents();

    }
}

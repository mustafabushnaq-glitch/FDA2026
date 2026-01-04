using Application.DTOs.Student;
using Application.DTOs.User;
using Application.Repositories.Interface;
using Application.Services.Interface;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class UserService : IUserservice
    {
        private readonly IGenericRepository<User> _userRepo;

        public UserService(IGenericRepository<User> userRepo)
        {
            _userRepo = userRepo;
        }


        
        

        public async Task UpdateUser(int id, UpdateStudentDto user)
        {

            var newUser = await _userRepo.GetById(id);

            newUser.Name = user.Name;
            newUser.Email = user.Email;
            newUser.PhoneNumber = user.PhoneNumber;


            _userRepo.Update(newUser);
            await _userRepo.SaveChanges();
        }
    }
}

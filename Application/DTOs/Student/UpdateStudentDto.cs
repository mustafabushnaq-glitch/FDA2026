using Application.DTOs.User;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Student
{
    public class UpdateStudentDto 
    {
        public string Name { get; set; }
        [MaxLength(200)]
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }
       
        public DateTime BirthDate { get; set; }
        public string UniversityName { get; set; }
    }
}

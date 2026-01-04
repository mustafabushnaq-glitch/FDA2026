using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Student
{
    public class ListOfStudentsDto
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

       
    }
}

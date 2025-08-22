using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_College_Management.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        public String Phone {  get; set; }
        public string Email { get; set; }
        public string Grade { get; set; }
        
        public List<Subject> Subjects { get; set; } = new List<Subject>();
    }
}

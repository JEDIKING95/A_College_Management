using A_College_Management.Data;
using A_College_Management.Models;
using A_College_Management.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_College_Management.Services
{
    public class StudentService
    {
        private readonly StudentRepository _repository = new StudentRepository();
        public StudentService()
        {
        }

        public List<Student> GetAll()
        {
            var students = _repository.GetAll();
            if (students == null)
            {
                Console.WriteLine("No Student Found");
                return new List<Student>();
            }
            return students;

        }   
           


        
        public Student GetById(int id)
        {
            var student = _repository.GetById(id);
            if(student != null)
            {
                return student;
            }
            else
            {
                Console.WriteLine("Invalid Student ID");
                return null;
            }


        }

        public bool Add(Student student, out string message)
        {
            if(string.IsNullOrWhiteSpace(student.FirstName))
            {
                message = "First Name is Required";
                return false;
            }
            if (string.IsNullOrWhiteSpace(student.LastName))
            {
                message = "Last Name is required";
                return false ;
            }
            if(string.IsNullOrWhiteSpace(student.Email))  
            {
               message = "Email is required";
                return false ;
            }
            if(string.IsNullOrWhiteSpace(student.Phone))
            {
                message = "Phone Number can not be Empty";
                return false ;
            }
            if(string.IsNullOrWhiteSpace(student.Address))
            {
                message = "Address is required";
                return false ;
            }

            if (student.DateOfBirth == default(DateTime))
            {
                message = "Date of Birth is required";
                return false;
            }
            

                _repository.Add(student);
                message = "Student added successfully!";
                return true;
            


        }

        public bool Update(Student student, out string message)
        {
           
             if(string.IsNullOrWhiteSpace(student.FirstName))
            {
               message = "First Name Is Required ";
                return false ;
            }
             if (string.IsNullOrWhiteSpace(student.LastName))
            {
                message = "Last Name is Required";
                return false ;
            }
             var existingStudent = _repository.GetById(student.Id);
            if (existingStudent == null)
            {
                message = "Student Does not exist";
            }
            else
            {
                _repository.Update(student);

                message = "Student Updated Successfully";
               
            }
            return true;

        }

        public bool Delete(int id)
        {
            var existingStudent = _repository.GetById(id);
            if(existingStudent == null)
            {
                Console.WriteLine($"Student with ID {id}, does not exist");
                return false ;
            }

            if(existingStudent.Id == id)
            {
                Console.WriteLine($"The Student with Id: {id} exist");
               
            }
            _repository.Delete(id);
            return true;


        }


    }
}

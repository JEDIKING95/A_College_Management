using A_College_Management.Data;
using A_College_Management.Models;
using A_College_Management.Repository;
using A_College_Management.Services;

namespace A_College_Management
{
    public class Program
    {
         static void Main(string[] args)

                            
        {
            var subjectService = new SubjectService();
            var studentService = new StudentService();

                           

                 
            {
              ////  Console.WriteLine("Welcome to the College Management System!");

              ////  Console.WriteLine("------------------------------------------------------------------------------------------------");

              //// Console.WriteLine("This application allows you to manage students and subjects in a college database.");

              //// Console.WriteLine("Please enter the details of the student you want to add.");

              ////  Console.WriteLine("------------------------------------------------------------------------------------------------");

              ////Console.WriteLine("Enter Student ID (or leave blank to auto-generate):");
              ////string inputId = Console.ReadLine();

                Console.Write("Enter student first Name: ");
                string firstName = Console.ReadLine().Trim();
                Console.Write("Enter Student Last Name: ");
                string lastName = Console.ReadLine().Trim();
                Console.Write("Enter Student Grade: ");
                
                string grade = Console.ReadLine().Trim();
                Console.Write("Enter Student Email: ");
                string email = Console.ReadLine().Trim();
                Console.Write("Enter Student Phone: ");
                string phone = Console.ReadLine().Trim();
                Console.Write("Enter Student Address: ");
                string address = Console.ReadLine().Trim();
                Console.Write("Enter Student Date of Birth (yyyy-mm-dd): ");
                DateTime dateOfBirth;
                while (!DateTime.TryParse(Console.ReadLine(), out dateOfBirth))
                {
                    Console.WriteLine("Invalid date format. Please enter the date in yyyy-mm-dd format.");
                }

                 bool result = studentService.Add(new Student 
                    
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Grade = grade,
                    Email = email,
                    Phone = phone,
                    Address = address,
                    DateOfBirth = dateOfBirth
                },out string message);

                if (result)
                {
                    Console.WriteLine("Student added Successfully: ");
                    Console.WriteLine($"Name: {firstName} {lastName}, Grade: {grade}, Email: {email}, Phone: {phone}, Address: {address}, Date of Birth: {dateOfBirth.ToShortDateString()}");

                }
                else
                {
                    Console.WriteLine(message);

                }

               
               


               Console.Write("Enter subject Title");
                string title = Console.ReadLine();
                Console.Write("Enter Subject discreption");
                string description = Console.ReadLine();

              
                bool _result= subjectService.Add(new Subject
                {
                    Title = title,
                    Description = description,
                }, out message);

                if(_result)
                {
                    Console.WriteLine("Subject added successfully!: ");
                    Console.WriteLine($"Title: {title}, Description: {description}");
                }
                else
                {
                    Console.WriteLine(message);
                }
      
               
               
                // Retrieve all students

              Console.WriteLine("Retrieving all students from the database:");
               var students = studentService.GetAll();
                foreach (var s in students)
                {
                    Console.WriteLine($"{s.Id}: {s.FirstName} {s.LastName}, Grade: {s.Grade}");
                }

                // Retrieve all subjects

                Console.WriteLine("Retrieving all subjects from the database:");
                var subjects = subjectService.GetAll();
                foreach (var sub in subjects)
                {
                    Console.WriteLine($"{sub.Id}: {sub.Title}, Description: {sub.Description}");
                }

                // Update a student

                Console.WriteLine("Updating a student:");
                var studentToUpdate = studentService.GetById(1);
                Console.WriteLine("Enter the Student First Name to update:");
                string newFirstName = Console.ReadLine();
                Console.WriteLine("Enter the Student Last Name to update:");
                string newLastName = Console.ReadLine();

               

                if (studentToUpdate != null)
                {

                   studentToUpdate.FirstName = newFirstName;
                    studentToUpdate.LastName = newLastName;
                  studentService.Update(studentToUpdate, out  message);
                   message = ($"Updated Student: {studentToUpdate.FirstName} {studentToUpdate.LastName}");
                }
                else
                {
                    Console.WriteLine("Student not found.");
                }



                //// Delete Operation

                Console.WriteLine("Deleting a student:");
                Console.WriteLine("Enter the Student ID to delete:");
                if (int.TryParse(Console.ReadLine(), out int studentId))
                {
                    studentService.Delete(studentId);
                    Console.WriteLine($"Deleted Student with ID: {studentId}");
                }
                else
                {
                   Console.WriteLine("Invalid Student ID.");
                }









            }

        }
    }
}

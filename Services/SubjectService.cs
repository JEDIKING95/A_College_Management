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
    public class SubjectService
    {
        private readonly SubjectRepository _repository = new SubjectRepository();
        


        public SubjectService()
        {
            
        }
        public List<Subject>GetAll()
        {
            var subject = _repository.GetAll();
            if(subject == null || !subject.Any())
            {
                Console.WriteLine("No Subject Found");
                return new List<Subject>();
            }
            return subject;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Subject GetSubject(int id)
        {
            var subject = _repository.GetById(id);
            if(subject != null)
            {
                return subject;
            }
            else
            {
                Console.WriteLine("No subject Id");
                return null;

            }
        }

        /// <summary>
        /// This method creates a new subject in the database
        /// </summary>
        /// <param name="subject">the subject object</param>
        /// <param name="message">the message</param>
        /// <returns>It returns true if subject was created successfully else it returns false.</returns>
        public bool Add(Subject subject, out string message)
        {
            if (string.IsNullOrWhiteSpace(subject.Title))
            {
                message = "Title is required";
                return false;
            }
            if(string.IsNullOrWhiteSpace(subject.Description))
            {
                message = "Description is required";
                return false;
            }
            else
            {
                _repository.Add(subject);
                message = "Created successfully";
                
            }
            return true;


        }

        /// <summary>
        /// This method updates an existing subject in the database.
        /// </summary>
        /// <param name="subject">The Subject Object</param>
        /// <param name="message">The</param>
        /// <returns></returns>
        public bool Update(Subject subject, out string message)
        {
            
            if(string.IsNullOrWhiteSpace(subject.Title))
            {
                message = "subject title is required";
                return false;
            }
            var existingSubject = _repository.GetById(subject.Id);
            if(existingSubject != null)
            {
                message = "The subject Id existed";
                return true;
            }
            else
            {
                _repository.Update(subject);
                message = "Updated Successfully";
                
                return true;
            }
             
          
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Delete(int id)
        {
            var existingSubject = _repository.GetById(id);
            if(existingSubject == null)
            {
                Console.WriteLine($"Subject with id {id} does not exist");
                return false ;
            }
            if(existingSubject != null)
            _repository.Delete(id);
            return true ;

            
        }

    }
}

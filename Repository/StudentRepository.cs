using A_College_Management.Data;
using A_College_Management.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_College_Management.Repository
{
    public class StudentRepository
    {
      private readonly ApplicationContext _context = new ApplicationContext();
        public StudentRepository()
        {
        }

        public List<Student> GetAll()
        {
            return _context.Students.Include(s => s.Subjects).ToList();
        }

        public Student GetById(int id)
        {
            return _context.Students.Include(s => s.Subjects).FirstOrDefault(s => s.Id == id);
        }
        public void Add(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }
        public void Update(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
    }
}

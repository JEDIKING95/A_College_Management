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
    public class SubjectRepository
    {
        private readonly ApplicationContext _context = new ApplicationContext();
        public SubjectRepository()
        {
          
        }

        public List<Subject> GetAll()
        {
            return _context.Subjects.Include(s => s.Students).ToList();

        }
        public Subject GetById(int id)
        {
            return _context.Subjects.Include(s => s.Students).FirstOrDefault(s => s.Id == id);
        }
        public void Add(Subject subject)
        {
            _context.Subjects.Add(subject);
            _context.SaveChanges();
        }
        public void Update(Subject subject)
        {
            _context.Subjects.Update(subject);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var subject = _context.Subjects.Find(id);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
                _context.SaveChanges();
            }
        }

    }
}

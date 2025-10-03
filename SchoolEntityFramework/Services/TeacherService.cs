using SchoolEntityFramework.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolEntityFramework.TeacherService
{
    public class TeacherService
    {
        private readonly SchoolContext _db;
        public TeacherService(SchoolContext db)
        {
            _db = db;
        }

        public Teacher[] GetAllTeachersByStudent(string studentName)
        {
            return _db.Teachers
                      .Where(t => t.Pupils.Any(p => p.FirstName == studentName))
                      .ToArray();
        }
    }
}

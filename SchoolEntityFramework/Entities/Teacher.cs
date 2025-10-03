using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolEntityFramework.Entities
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public char Gender { get; set; }
        public string Subject { get; set; } = string.Empty;

        public ICollection<Pupil> Pupils { get; set; } = new HashSet<Pupil>();
    }
}

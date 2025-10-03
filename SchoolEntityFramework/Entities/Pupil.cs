using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolEntityFramework.Entities
{
    public class Pupil
    {
        public int PupilId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public char Gender { get; set; }
        public string Class { get; set; } = string.Empty;

        public ICollection<Teacher> Teachers { get; set; } = new HashSet<Teacher>();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudebtInformationSystem.Models
{
    internal class StudentModel
    {
        public int Id { get; set; }
        public string StudentNo { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Sex { get; set; }
        public DateTime BirthDate { get; set; }
        public string ContactNo { get; set; }
        public string EmailAddress { get; set; }

        public string CompleteName 
        {
            get{ return $"{LastName}, {FirstName} {MiddleName}".Trim();}
        }
    }
}

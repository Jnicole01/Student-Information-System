using StudebtInformationSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace StudebtInformationSystem.Services
{
    internal class StudentService
    {
        public static List<StudentModel> StudentList = new List<StudentModel>();

        public void AddStudent(StudentModel student) 
        { 
            StudentList.Add(student);
        }

        public static Dictionary<string, string> GetSexItems()
        {
            Dictionary<string, string> sexItems = new Dictionary<string, string>();
            sexItems.Add("select sex", "--SELECT SEX--");
            sexItems.Add("MALE", "MALE");
            sexItems.Add("FEMALE", "FEMALE");
            return sexItems;
        }
    }
}

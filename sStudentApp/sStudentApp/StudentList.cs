using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StudentApp
{
    public class Student
    {
        private string name;
        //private int semeter;
        //CourseType courseType;
        [Range(1, 8, ErrorMessage = "Semeter must in Range 1-8")]
        public int Semester { get; set; }
        public CourseType Course { get; set; }
        public Student()
        {
            id = string.Empty;
            name = string.Empty;
            Semester = 1;
            //courseType = null;
            Course = CourseType.CSharp;
        }
        public Student(string id, string name, int semester, CourseType courseType)
        {
            Id = id;
            Name = name;
            Semester = semeter;
            CourseType = courseType;
        }
        public string Id
        {
            get
            {
                return id;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Id cannot be empty");
                id = value;
            }
        }
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if ((name == null) || (name.Length == 0))
                {
                    throw new ArgumentException("Name is invalid");
                    name = value;
                }
            }
        }
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Student other = (Student)obj;
            return Id == other.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}



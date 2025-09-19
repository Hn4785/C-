using StudentApp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace sStudentApp
{
    internal class ClassSubject
    {
        //ArrayList lsv = new ArrayList();
        public List<Student> StudentList { get; set; }
        //students = new List<Student>();
        public String fileName { get; set; }
        private Dictionary<String, int> report = new Dictionary<string, int>();
        public ClassSubject()
        {
            StudentList = new List<Student>();
            FileName = "StudentList.txt";
            report = new Dictionary<string, int>();
        }
        public ClassSubject(string fileName)
        {
            StudentList = new List<Student>();
            FileName = fileName;
            report = new Dictionary<string, int>();
        }
        public bool Add(Student sv)
        {
            if (this.StudentList.Contains(sv)) return false;
            StudentList.Add(sv);
            return true;
        }
        public bool Cancel(Student sv)
        {
            return StudentList.Remove(sv);
        }
        public Boolean IsDuplicate(Student sv)
        {
            return StudentList.Contains(sv);
        }
        public void ReadFile()
        {
            //StreamReader fr;
            try
            {
                if(!File.Exists(FileName))
                    return;
                using(StreamReader fr = new StreamReader(FileName));
                {
                    //fr = new StreamReader(FileName);
                    StudentList.Clear();
                    while (!fr.EndOfStream)
                    {
                        string line = fr.ReadLine();
                        string[] s = line.Split(',');
                        if ((s.Length != 4)
                            continue;
                        Student student = new Student();
                        {
                            Id = s[0].Trim(),
                            Name = s[1].Trim(),
                            Semester = int.Parse(s[2].Trim())
                        };
                        //student.Name = s[0];
                        //student.Semeter = int.Parse(s[2]);
                        switch (s[1].Trim().ToLower())
                        {
                            case "python":
                                student.Course = CourseType.Python;
                                break;
                            case "java":
                                student.Course = CourseType.Java;
                                break;
                            case "csharp":
                                student.Course = CourseType.CSharp;
                                break;
                            default:
                                throw new Exception("Course name is invalid");

                        }
                        StudentList.Add(student);
                    }
                }
            }

            catch (Exception ex)
            {
                throw new Exception(Exception.Message);
            }
        }
        public void GenerateReport()
        {
            report.Clear();
            foreach (Student student in StudentList)
            {
                string key = student.Name + "," + student.Course;
                if (report.ContainsKey(key))
                    report(key) = report(key) + 1;
                else
                    report(key) = 1;
            }
        }
        public void Print()
        {
            Console.WriteLine("Student List: ");
            Console.WriteLine("Id | Name | Semester | Course");
            foreach(Student student in StudentList)
            {
                Console.WriteLine($"{student.Id,-4} | {student.Name,-12} | {student.Semester,-8} | {student.Course}");
            }
        }
        public void WriteFile()
        {
            try
            {
                using (StreamWriter fw = new StreamWriter(FileName))
                {
                    foreach (Student student in StudentList)
                    {
                        fw.WriteLine($"{student.Id},{student.Name},{student.Semester},{student.Course}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error writing file: {ex.Message}");
            }
        }

        public Student GetByStudentName(string studentName)
        {
            return StudentList.Find(s => s.Name.Equals(studentName, StringComparison.OrdinalIgnoreCase));
        }

        public Student GetByStudentId(string studentId)
        {
            return StudentList.Find(s => s.Id.Equals(studentId, StringComparison.OrdinalIgnoreCase));
        }
        public void PrintReport()
        {
            GenerateReport();
            Console.WriteLine("\nCourse Registration Report:");
            Console.WriteLine("Student Name | Course | Total of Course");
            Console.WriteLine("-------------------------------------");
            foreach (var entry in report)
            {
                string[] parts = entry.Key.Split(',');
                Console.WriteLine($"{parts[0],-12} | {parts[1],-7} | {entry.Value}");
            }
        }
        public bool UpdateStudent(string id, Student updatedStudent)
        {
            Student existingStudent = GetByStudentId(id);
            if (existingStudent == null)
                return false;

            existingStudent.Name = updatedStudent.Name;
            existingStudent.Semester = updatedStudent.Semester;
            existingStudent.Course = updatedStudent.Course;
            return true;
        }
    }


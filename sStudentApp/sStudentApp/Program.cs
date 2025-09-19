using System;

namespace StudentApp
{
    class Program
    {
        static void Main(string[] args)
        {
            ClassSubject classSubject = new ClassSubject();
            classSubject.ReadFile();

            while (true)
            {
                Console.WriteLine("\nStudent Management System");
                Console.WriteLine("1. Add new student");
                Console.WriteLine("2. Search student by ID");
                Console.WriteLine("3. Search student by Name");
                Console.WriteLine("4. Update student");
                Console.WriteLine("5. Delete student");
                Console.WriteLine("6. Show all students");
                Console.WriteLine("7. Generate course registration report");
                Console.WriteLine("8. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        try
                        {
                            Console.Write("Enter student ID: ");
                            string id = Console.ReadLine();
                            Console.Write("Enter student name: ");
                            string name = Console.ReadLine();
                            Console.Write("Enter semester (1-8): ");
                            int semester = int.Parse(Console.ReadLine());
                            Console.Write("Enter course (Java/CSharp/Python): ");
                            string courseInput = Console.ReadLine().ToLower();

                            CourseType course = courseInput switch
                            {
                                "java" => CourseType.Java,
                                "csharp" => CourseType.CSharp,
                                "python" => CourseType.Python,
                                _ => throw new Exception("Invalid course name")
                            };

                            Student newStudent = new Student(id, name, semester, course);
                            if (classSubject.Add(newStudent))
                            {
                                classSubject.WriteFile();
                                Console.WriteLine("Student added successfully!");
                            }
                            else
                            {
                                Console.WriteLine("Student already exists!");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case "2":
                        Console.Write("Enter student ID to search: ");
                        string searchId = Console.ReadLine();
                        Student foundById = classSubject.GetByStudentId(searchId);
                        if (foundById != null)
                        {
                            Console.WriteLine($"Found: {foundById.Id} | {foundById.Name} | {foundById.Semester} | {foundById.Course}");
                        }
                        else
                        {
                            Console.WriteLine("Student not found!");
                        }
                        break;

                    case "3":
                        Console.Write("Enter student name to search: ");
                        string searchName = Console.ReadLine();
                        Student foundByName = classSubject.GetByStudentName(searchName);
                        if (foundByName != null)
                        {
                            Console.WriteLine($"Found: {foundByName.Id} | {foundByName.Name} | {foundByName.Semester} | {foundByName.Course}");
                        }
                        else
                        {
                            Console.WriteLine("Student not found!");
                        }
                        break;

                    case "4":
                        try
                        {
                            Console.Write("Enter student ID to update: ");
                            string updateId = Console.ReadLine();
                            Console.Write("Enter new name: ");
                            string newName = Console.ReadLine();
                            Console.Write("Enter new semester (1-8): ");
                            int newSemester = int.Parse(Console.ReadLine());
                            Console.Write("Enter new course (Java/CSharp/Python): ");
                            string newCourseInput = Console.ReadLine().ToLower();

                            CourseType newCourse = newCourseInput switch
                            {
                                "java" => CourseType.Java,
                                "csharp" => CourseType.CSharp,
                                "python" => CourseType.Python,
                                _ => throw new Exception("Invalid course name")
                            };

                            Student updatedStudent = new Student(updateId, newName, newSemester, newCourse);
                            if (classSubject.UpdateStudent(updateId, updatedStudent))
                            {
                                classSubject.WriteFile();
                                Console.WriteLine("Student updated successfully!");
                            }
                            else
                            {
                                Console.WriteLine("Student not found!");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case "5":
                        Console.Write("Enter student ID to delete: ");
                        string deleteId = Console.ReadLine();
                        Student studentToDelete = classSubject.GetByStudentId(deleteId);
                        if (studentToDelete != null && classSubject.Cancel(studentToDelete))
                        {
                            classSubject.WriteFile();
                            Console.WriteLine("Student deleted successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Student not found!");
                        }
                        break;

                    case "6":
                        classSubject.Print();
                        break;

                    case "7":
                        classSubject.PrintReport();
                        break;

                    case "8":
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
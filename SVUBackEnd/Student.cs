using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace SVUBackEnd
{
    public class Student : Person, IReportable
    {
        public  Dictionary<string, double> CourseGrades = new Dictionary<string, double>();

        public Student(string name, string email) : base(name, email)
        {
        }

        public void AddCourseGrade()
        {
            Console.Write("Enter course name: ");
            string key = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(key))
            {
                Console.WriteLine("Course name cannot be empty.");
                return;
            }
            Console.Write("Enter course grade: ");
            double value = double.Parse(Console.ReadLine() ?? "0");

            if (value < 0 || value > 100)
            {
                Console.WriteLine("the mark is invalid");
                return;
            }
            //هي تم تصحيحها بستعانة الذكاء الاصطناعي
            if (!CourseGrades.TryAdd(key, value))
            {
                Console.WriteLine("Course already exists.");
            }
            //
        }


        
        public bool EnrollInCourse(string courseCode)
        {
            return CourseGrades.TryAdd(courseCode, 0);
        }

        
        public bool SetGrade(string courseCode, double grade)
        {
            if (grade < 0 || grade > 100)
            {
                throw new ArgumentException("Grade must be between 0 and 100.");
            }

            if (!CourseGrades.ContainsKey(courseCode))
            {
                return false;
            }

            CourseGrades[courseCode] = grade;
            return true;
        }

        
        public double CalculateGPA()
        {
            if (CourseGrades.Count == 0)
            {
                return 0;
            }
            return CourseGrades.Values.Average();
        }

        public bool IsHonorRoll()
        {
            return CalculateGPA() > 85;
        }


        public override string GetRoleDescription()
        {
            return "Student";
        }



        public override void DisplayProfile()
        {
            base.DisplayProfile();
            Console.WriteLine("Courses and Grades:");
            if (CourseGrades.Count == 0)
            {
                Console.WriteLine("No courses recorded yet.");
                return;
            }
            foreach (var course in CourseGrades)
            {
                Console.WriteLine($"Course: {course.Key}, Grade: {course.Value}");
            }
            Console.WriteLine($"Enrolled: {CourseGrades.Count} Courses | GPA: {CalculateGPA():F2}%");
        }


        public string GenerateSummaryReport()
        {
            string status = IsHonorRoll() ? "Honor Roll" : "Regular";
            return $"[Student] ID: {Id} | Name: {FullName} | Email: {Email} | " +
                   $"Enrolled: {CourseGrades.Count} Courses | GPA: {CalculateGPA():F2}% | Status: {status}";
        }
    }
}

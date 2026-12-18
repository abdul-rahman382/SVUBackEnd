using System;
using System.Collections.Generic;
using System.Text;

namespace SVUBackEnd
{
    public class PlatformManager
    {
        public Dictionary<int, Person> Users { get; } = new Dictionary<int, Person>();
        public Dictionary<string, Course> Courses { get; } = new Dictionary<string, Course>();

        public List<string> ActivityLogs { get; } = new List<string>();

        private void Log(string message)
        {
            ActivityLogs.Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
        }

        public Student? FindStudent(int id)
        {
            if (Users.TryGetValue(id, out Person? person) && person is Student student)
            {
                return student;
            }
            return null;
        }

        public Instructor? FindInstructor(int id)
        {
            if (Users.TryGetValue(id, out Person? person) && person is Instructor instructor)
            {
                return instructor;
            }
            return null;
        }

        public bool AddUser(Person person)
        {
            if (!Users.TryAdd(person.Id, person))
            {
                Console.WriteLine("A user with this ID already exists.");
                return false;
            }

            Log($"Added {person.GetRoleDescription()} '{person.FullName}' (ID {person.Id})");
            return true;
        }

        public bool AddCourse(Course course)
        {
            if (FindInstructor(course.AssignedInstructor.Id) == null)
            {
                Console.WriteLine("Instructor is not registered in the system.");
                return false;
            }

            if (!Courses.TryAdd(course.CourseCode, course))
            {
                Console.WriteLine("A course with this code already exists.");
                return false;
            }

            course.AssignedInstructor.AssignedCourseCodes.Add(course.CourseCode);
            Log($"Created course {course.CourseCode} ({course.Title}) for {course.AssignedInstructor.FullName}");
            return true;
        }

        public bool EnrollStudent(int studentId, string courseCode)
        {
            Student? student = FindStudent(studentId);
            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return false;
            }

            if (!Courses.TryGetValue(courseCode, out Course? course))
            {
                Console.WriteLine("Course not found.");
                return false;
            }

            if (student.CourseGrades.ContainsKey(courseCode))
            {
                Console.WriteLine("Student is already enrolled in this course.");
                return false;
            }

            if (course is LiveCourse live)
            {
                if (!live.HasFreeSeats())
                {
                    Console.WriteLine("No free seats in this live course.");
                    return false;
                }
                live.AddStudent();
            }

            student.EnrollInCourse(courseCode);
            Log($"Enrolled {student.FullName} in {courseCode}");
            return true;
        }

        public bool SetStudentGrade(int studentId, string courseCode, double grade)
        {
            Student? student = FindStudent(studentId);
            if (student == null)
            {
                Console.WriteLine("Student not found.");
                return false;
            }

            if (!student.SetGrade(courseCode, grade))
            {
                Console.WriteLine("Student is not enrolled in this course.");
                return false;
            }

            Log($"Grade of {student.FullName} in {courseCode} set to {grade}");
            return true;
        }

        public bool ApplyCourseDiscount(string courseCode, decimal percentage)
        {
            if (!Courses.TryGetValue(courseCode, out Course? course))
            {
                Console.WriteLine("Course not found.");
                return false;
            }

            IDiscountable discountable = course;
            decimal before = course.CalculateFinalPrice();
            decimal after = discountable.ApplyDiscount(percentage); 

            Console.WriteLine($"Price before discount: {before:F2}");
            Console.WriteLine($"Price after {percentage}% discount: {after:F2}");
            Log($"Applied {percentage}% discount on {courseCode}");
            return true;
        }

        public void ShowReports()
        {
            Console.WriteLine("=== SmartEdu System - Comprehensive Report ===");

            foreach (Person user in Users.Values)
            {
                if (user is IReportable reportable)
                {
                    Console.WriteLine(reportable.GenerateSummaryReport());
                }
                user.DisplayProfile();
                Console.WriteLine();
            }

            foreach (Course course in Courses.Values)
            {
                Console.WriteLine(course.GenerateSummaryReport());
            }

            Console.WriteLine("----------------------------------------------");

            Console.WriteLine("Honor Roll Students:");
            bool foundAny = false;
            foreach (Person user in Users.Values)
            {
                if (user is Student student && student.IsHonorRoll())
                {
                    Console.WriteLine($"- {student.FullName} (GPA: {student.CalculateGPA():F2}%)");
                    foundAny = true;
                }
            }
            if (!foundAny)
            {
                Console.WriteLine("No honor roll students yet.");
            }

            Console.WriteLine("----------------------------------------------");
            Console.WriteLine($"Recent Activity Logs: {ActivityLogs.Count} operations recorded.");
            foreach (string log in ActivityLogs)
            {
                Console.WriteLine(log);
            }
        }
    }
}

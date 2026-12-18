namespace SVUBackEnd
{
    internal class Program
    {
        static PlatformManager manager = new PlatformManager();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1": AddUser(); break;
                        case "2": CreateCourse(); break;
                        case "3": EnrollStudent(); break;
                        case "4": SetGrade(); break;
                        case "5": ApplyDiscount(); break;
                        case "6": manager.ShowReports(); break;
                        case "0": running = false; break;
                        default: Console.WriteLine("Invalid choice, try again."); break;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            Console.WriteLine("Goodbye!");
        }

        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== SmartEdu Menu =====");
            Console.WriteLine("1. Add user (student / instructor)");
            Console.WriteLine("2. Create course (live / recorded)");
            Console.WriteLine("3. Enroll student in course");
            Console.WriteLine("4. Set student grade");
            Console.WriteLine("5. Apply discount on course");
            Console.WriteLine("6. Show reports");
            Console.WriteLine("0. Exit");
            Console.Write("Your choice: ");
        }


        static string ReadText(string message)
        {
            Console.Write(message);
            string text = (Console.ReadLine() ?? "").Trim();
            while (text == "")
            {
                Console.Write("Cannot be empty. " + message);
                text = (Console.ReadLine() ?? "").Trim();
            }
            return text;
        }

        static int ReadInt(string message)
        {
            Console.Write(message);
            int number;
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Please enter a valid whole number. " + message);
            }
            return number;
        }

        static double ReadDouble(string message)
        {
            Console.Write(message);
            double number;
            while (!double.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Please enter a valid number. " + message);
            }
            return number;
        }

        static decimal ReadDecimal(string message)
        {
            Console.Write(message);
            decimal number;
            while (!decimal.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Please enter a valid number. " + message);
            }
            return number;
        }

        static void AddUser()
        {
            string type = ReadText("Type (1 = Student, 2 = Instructor): ");
            if (type != "1" && type != "2")
            {
                Console.WriteLine("Invalid type.");
                return;
            }

            string name = ReadText("Full name: ");
            string email = ReadText("Email: ");

            Person person;
            if (type == "1")
            {
                person = new Student(name, email);
            }
            else
            {
                string specialization = ReadText("Specialization: ");
                double salary = ReadDouble("Base salary: ");
                person = new Instructor(name, email)
                {
                    Specialization = specialization,
                    BaseSalary = salary
                };
            }

            if (manager.AddUser(person))
            {
                Console.WriteLine($"User added. Assigned ID: {person.Id}");
            }
        }

        static void CreateCourse()
        {
            string type = ReadText("Type (1 = Live, 2 = Recorded): ");
            if (type != "1" && type != "2")
            {
                Console.WriteLine("Invalid type.");
                return;
            }

            int instructorId = ReadInt("Instructor ID: ");
            Instructor? instructor = manager.FindInstructor(instructorId);
            if (instructor == null)
            {
                Console.WriteLine("Instructor not found.");
                return;
            }

            string code = ReadText("Course code (e.g. CS-101): ");
            string title = ReadText("Title: ");
            decimal price = ReadDecimal("Base price: ");

            Course course;
            if (type == "1")
            {
                int seats = ReadInt("Max seats: ");
                int hours = ReadInt("Live hours: ");
                course = new LiveCourse(code, title, price, seats, hours);
            }
            else
            {
                int videos = ReadInt("Total videos: ");
                string lifetime = ReadText("Lifetime access? (y/n): ");
                course = new RecordedCourse(code, title, price, videos, lifetime.ToLower() == "y");
            }

            if (manager.AddCourse(course))
            {
                Console.WriteLine("Course created.");
            }
        }

        static void EnrollStudent()
        {
            int studentId = ReadInt("Student ID: ");
            string code = ReadText("Course code: ");

            if (manager.EnrollStudent(studentId, code))
            {
                Console.WriteLine("Enrolled successfully.");
            }
        }

        static void SetGrade()
        {
            int studentId = ReadInt("Student ID: ");
            string code = ReadText("Course code: ");
            double grade = ReadDouble("Grade (0-100): ");

            if (manager.SetStudentGrade(studentId, code, grade))
            {
                Console.WriteLine("Grade saved.");
            }
        }

        static void ApplyDiscount()
        {
            string code = ReadText("Course code: ");
            decimal percentage = ReadDecimal("Discount percentage (0-100): ");

            manager.ApplyCourseDiscount(code, percentage);
        }
    }
}

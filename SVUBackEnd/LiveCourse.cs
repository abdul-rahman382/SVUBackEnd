using System;
using System.Collections.Generic;
using System.Text;

namespace SVUBackEnd
{
      public class LiveCourse : Course
    {
        public int MaxSeats { get; set; }
        public int LiveHours { get; set; }

        public int EnrolledCount { get;  set; }

        public LiveCourse(string code, string title, decimal basePrice, int maxSeats, int liveHours) : base(code, title, basePrice)

        {
            MaxSeats = maxSeats;
            LiveHours = liveHours;
        }

        public bool HasFreeSeats()
        {
            return EnrolledCount < MaxSeats;
        }

        public void AddStudent()
        {
            EnrolledCount++;
        }

        public override decimal CalculateFinalPrice()
        {
            return BasePrice + (BasePrice * 0.10m);
        }

        public override string GenerateSummaryReport()
        {
            return $"[LiveCourse] Code: {CourseCode} | Title: {Title} | Instructor: {AssignedInstructor.FullName} | " +
                   $"Seats: {EnrolledCount}/{MaxSeats} | Hours: {LiveHours} | Final Price: {CalculateFinalPrice():F2}";
        }
    }
}

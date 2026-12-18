using System;
using System.Collections.Generic;
using System.Text;

namespace SVUBackEnd
{
    public class RecordedCourse : Course
    {
        public int TotalVideosCount { get; set; }
        public bool HasLifetimeAccess { get; set; }

        public RecordedCourse(string code, string title, decimal basePrice, int totalVideosCount, bool hasLifetimeAccess)
            : base(code, title, basePrice)
        {
            TotalVideosCount = totalVideosCount;
            HasLifetimeAccess = hasLifetimeAccess;
        }

        public override decimal CalculateFinalPrice()
        {
            if (HasLifetimeAccess)
            {
                return BasePrice + 20;
            }
            return BasePrice;
        }

        public override string GenerateSummaryReport()
        {
            return $"[RecCourse] Code: {CourseCode} | Title: {Title} | Instructor: {AssignedInstructor.FullName} | " +
                   $"Videos: {TotalVideosCount} | Lifetime: {HasLifetimeAccess} | Final Price: {CalculateFinalPrice():F2}";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace SVUBackEnd
{
    
    public abstract class Course : IReportable, IDiscountable
    {
       
        public string CourseCode { get; set; }
        public string Title { get; set; }
        public Instructor AssignedInstructor { get; set; }
 
        private decimal _basePrice;
        public decimal BasePrice
        {
            get { return _basePrice; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine ("Price cannot be negative.");
                }
                _basePrice = value;
            }
        }

        protected Course(string code, string title, decimal basePrice)
        {
            CourseCode = code;
            Title = title;
            BasePrice = basePrice;
        }

        public abstract decimal CalculateFinalPrice();

        public abstract string GenerateSummaryReport();

        public decimal ApplyDiscount(decimal percentage)
        {
            if (percentage < 0 || percentage > 100)
            {
                Console.WriteLine("Discount must be between 0 and 100.");
            }

            decimal price = CalculateFinalPrice();
            return price - (price * percentage / 100);
        }
    }
}

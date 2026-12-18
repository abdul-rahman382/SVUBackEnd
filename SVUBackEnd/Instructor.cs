using System;
using System.Collections.Generic;
using System.Text;

namespace SVUBackEnd
{
    public class Instructor: Person , IReportable
    {
        public Instructor(string name, string email) : base(name, email)
        {
        }

        public string Specialization { get; set; }
        public double BaseSalary { get; set; }
        public List<string> AssignedCourseCodes { get; set; } = new List<string>();
        public override string GetRoleDescription() { return "Instructor";}

        public double calculateSalary() { return BaseSalary + AssignedCourseCodes.Count * 150; }

        public string GenerateSummaryReport()
        {
            double totalSalary = calculateSalary();
            return $"[Instructor Report] ID: {Id} | Name: {FullName} | Email: {Email} |\n " +
                   $"Specialization: {Specialization} | Base Salary: {BaseSalary} | Total Salary: {totalSalary} |" +
                   $"\n Total Courses Assigned: {AssignedCourseCodes.Count}";
        }
    }
}

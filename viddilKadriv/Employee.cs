using System;

namespace viddilKadriv
{
    public class Employee
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public int Experience { get; set; }
        public string Benefits { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}

namespace EmployeeManagement.Models
{
    public class Employee
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public long PhoneNo { get; set; }
        public int Age { get; set; }
        //public string Designation { get; set; } = string.Empty;
        public double Salary { get; set; }
    }
}


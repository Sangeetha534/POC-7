using Dapper;
using EmployeeManagement.Models;
using EmployeeManagement.Repository.Interface;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net.Cache;
namespace EmployeeManagement.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDbConnection _db;

        public EmployeeRepository(IConfiguration configuration)
        {
            _db = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        }

        public List<Employee> GetAll()
        {
            string sql = "SELECT * FROM Employees";
            List<Employee> employees = _db.Query<Employee>(sql).ToList();
            return employees;
            
        }

        public Employee GetById(int id)
        {
            string sql = "SELECT * FROM Employees WHERE Id=@Id";
            Employee employee = _db.Query<Employee>(sql, new {@Id=id}).SingleOrDefault();
            return employee;
        }

        public int Add(Employee employee)
        {
            string sql = "INSERT INTO Employees (Name,EmailAddress,PhoneNo,Age,Salary) " +
                "VALUES (@Name,@EmailAddress,@PhoneNo,@Age,@Salary)" + "SELECT CAST(SCOPE_IDENTITY() as INT)";
            int id = _db.Query<int>(sql, new
            {
                @Name = employee.Name,
                @EmailAddress = employee.EmailAddress,
                @PhoneNo = employee.PhoneNo,
                @Age = employee.Age,
                @Salary = employee.Salary

            }).Single();
            return id;
        }

        public void Update(Employee employee)
        {
            string sql = "UPDATE Employees SET Name=@Name, EmailAddress=@EmailAddress,PhoneNo=@PhoneNo,Age=@Age, Salary=@Salary WHERE Id=@Id";
            _db.Execute(sql, employee);
        }

        public void Delete(int id)
        {
            string sql = "DELETE FROM Employees WHERE Id=@Id";
            _db.Execute(sql, new { @Id = id });
        }

    

        
    }
}

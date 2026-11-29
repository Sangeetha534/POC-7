using EmployeeManagement.Models;
using EmployeeManagement.Repository.Interface;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet]
        public ActionResult Get()
        {
            var result = _employeeRepository.GetAll();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult Details(int id)
        {
            var result = _employeeRepository.GetById(id);
            return Ok(result);
        }

        [HttpPost]
        public ActionResult Create(Employee employee)
        {
            var result = _employeeRepository.Add(employee);
            return Ok(result);
        }

        [HttpPut]
        public ActionResult Update(Employee employee)
        {
            _employeeRepository.Update(employee);
            return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _employeeRepository.Delete(id);
            return NoContent();
        }













        /*static List<Employee> employees = new List<Employee>
        {
            new Employee{Id=1,Name="Arun",Designation="Analyst",Salary=20000},
            new Employee{Id=2,Name="Kavi",Designation="Developer",Salary=30000},
            new Employee{Id=3,Name="Karthik",Designation="Tester",Salary=40000},
            new Employee{Id=4,Name="Jeeva",Designation="HR",Salary=50000}
        };

        [HttpGet]
        public IActionResult GetEmployee()
        {
            return Ok(employees);
        }

       
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employeeById = employees.FirstOrDefault(e => e.Id == id);
            if(employeeById==null)
            {
                return NotFound();
            }
            return Ok(employeeById);
        }

 
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            employee.Id = employees.Max(e => e.Id) + 1;
            employees.Add(employee);
            return Ok(employee);

        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id,Employee employee)
        {
            var oldEmployee = employees.FirstOrDefault(e => e.Id == id);
            if(oldEmployee==null)
            {
                return NotFound();
            }
            oldEmployee.Name = employee.Name;
            oldEmployee.Designation = employee.Designation;
            oldEmployee.Salary = employee.Salary;
            return NoContent();

        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var deleteEmployee = employees.FirstOrDefault(e => e.Id == id);
            if (deleteEmployee == null)
            {
                return NotFound();
            }
            employees.Remove(deleteEmployee);
            
            return NoContent();
        }*/
    }
}

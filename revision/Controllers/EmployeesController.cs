
using Microsoft.AspNetCore.Mvc;
using revision.Models;
namespace revision.Controllers


{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        public static List<Employee> emp = new List<Employee>
        {
            new Employee
            {
                Id = 1,
                Name = "Ahsana",
                Age = 20,
                Salary = 12000
            },
             new Employee
             {
                 Id = 2,
                 Name = "Fathah",
                 Age = 26,
                 Salary = 20000
             }
        };


        [HttpGet]
        public IActionResult GetEmployees()
        {
            return Ok(emp);
        }

        [HttpPost]
        public IActionResult PostEmployees( Employee employee)
        {

            employee.Id = emp.Count == 0 ? 1 : emp.Max(s => s.Id) + 1;

            emp.Add(employee);
            return Ok(employee);
        }

        [HttpPut("{Id}")]
        public IActionResult PutEmployees(int Id ,Employee employee)
        {
            var existingEmployee = emp.FirstOrDefault(e => e.Id == Id);

            if (existingEmployee == null)
            {
                return NotFound("Employee not found");

            }

            existingEmployee.Name = employee.Name;
            existingEmployee.Age = employee.Age;
            existingEmployee.Salary = employee.Salary;
            return Ok(existingEmployee);
        }

        [HttpDelete("{Id}")]
        public IActionResult DeleteEmployee(int Id)
        {
            var existingEmployee = emp.FirstOrDefault(e => e.Id == Id);

            if(existingEmployee == null)
            {
                return NotFound("Employee not found");
            }

            emp.Remove(existingEmployee);
            return Ok("Employee deletd successfully");
        }

    }
}

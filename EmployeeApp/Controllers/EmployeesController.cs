using Microsoft.AspNetCore.Mvc;
using EmployeeApp.Models;
using System.Collections.Generic;

namespace EmployeeApp.Controllers
{
    public class EmployeesController : Controller
    {
        public IActionResult Index()
        {
            var employees = new List<Employee>
            {
                new Employee { Id = 1, FirstName = "John", LastName = "Doe", Address = "123 Main St", Email = "john.doe@example.com", PhoneNumber = "555-1234" },
                new Employee { Id = 2, FirstName = "Jane", LastName = "Smith", Address = "456 Oak Ave", Email = "jane.smith@example.com", PhoneNumber = "555-5678" },
                new Employee { Id = 3, FirstName = "Peter", LastName = "Jones", Address = "789 Pine Ln", Email = "peter.jones@example.com", PhoneNumber = "555-9012" }
            };
            return View(employees);
        }

        [HttpPost]
        public IActionResult CreateEmployee([FromBody] Employee employee)
        {
            // In a real application, you would save the new employee to the database.
            // For now, we'll just simulate a successful response.
            // We'll also simulate assigning a new ID.
            employee.Id = new Random().Next(100, 1000);
            return Json(new { success = true, employee });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee employee)
        {
            // In a real application, you would find the employee by ID and update their details.
            // For now, we'll just simulate a successful response.
            employee.Id = id;
            return Json(new { success = true, employee });
        }
    }
}

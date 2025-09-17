using Api.Databases;
using Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeDbContext employeeDbContext;

        public EmployeesController(EmployeeDbContext employeeDbContext)
        {
            this.employeeDbContext = employeeDbContext;
        }
        [HttpGet]
        public async Task<IActionResult> getEmployees()
        {
           var employeeList = await employeeDbContext.Employees.ToListAsync();
            return Ok(employeeList);
        }
        [HttpPost]
        public async Task<IActionResult> createEmployees([FromBody]Employee employee)
        {
            employee.id = new Guid();
            await employeeDbContext.Employees.AddAsync(employee);
            await employeeDbContext.SaveChangesAsync();

            return Ok(employee);
        }
        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> updateEmployee([FromRoute] Guid id,[FromBody] Employee employee)
        {
            var emp = await employeeDbContext.Employees.FirstOrDefaultAsync(a => a.id==id);

            if (emp != null)
            {

                emp.name = employee.name;
                emp.email = employee.email;
                await employeeDbContext.SaveChangesAsync();
                return Ok(emp);
            }
            else { 
                return NotFound("Employee mismatched");
            }
        }


        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> deleteEmployee([FromRoute] Guid id)
        {
            var emp = await employeeDbContext.Employees.FirstOrDefaultAsync(a => a.id == id);

            if (emp != null)
            {
                employeeDbContext.Employees.Remove(emp);    
                await employeeDbContext.SaveChangesAsync();
                return Ok(emp);
            }
            else
            {
                return NotFound("Employee mismatched");
            }
        }
    }
}

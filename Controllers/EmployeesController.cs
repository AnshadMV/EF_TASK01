using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YourNamespace.Data;
using YourNamespace.Models;


namespace YourNamespace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // =======================
        // 1. Get ALL Employees
        // =======================
        // GET: api/employees
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            var employees = await _context.Employees.ToListAsync();
            return Ok(employees);
        }

        // =======================
        // 2. Get Employee by Id
        // =======================
        // GET: api/employees/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound(); // 404
            }

            return Ok(employee);   // 200
        }

        // =================================
        // 3. Filter Employees by Salary
        // =================================
        // GET: api/employees/by-salary?minSalary=30000&maxSalary=60000
        [HttpGet("by-salary")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesBySalary(
            [FromQuery] decimal? minSalary,
            [FromQuery] decimal? maxSalary)
        {
            var query = _context.Employees.AsQueryable();

            if (minSalary.HasValue)
            {
                query = query.Where(e => e.Salary >= minSalary.Value);
            }

            if (maxSalary.HasValue)
            {
                query = query.Where(e => e.Salary <= maxSalary.Value);
            }

            var result = await query.ToListAsync();
            return Ok(result);
        }

        // =======================
        // 4. Add New Employee
        // =======================
        // POST: api/employees
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] Employee employee)
        {
            // Simple validation (you can also use [Required] attributes)
            if (string.IsNullOrWhiteSpace(employee.Name))
            {
                return BadRequest("Name is required.");
            }

            // Optional: If JoiningDate is default, set to today
            if (employee.JoiningDate == default)
            {
                employee.JoiningDate = DateTime.UtcNow;
            }

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Returns 201 with location header
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
        }

        // =======================
        // 5. Update Employee
        // =======================
        // PUT: api/employees/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest("Id in URL and body do not match.");
            }

            var existingEmployee = await _context.Employees.FindAsync(id);

            if (existingEmployee == null)
            {
                return NotFound();
            }

            // Update fields
            existingEmployee.Name = employee.Name;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.JoiningDate = employee.JoiningDate;

            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }

        // =======================
        // 6. Delete Employee
        // =======================
        // DELETE: api/employees/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

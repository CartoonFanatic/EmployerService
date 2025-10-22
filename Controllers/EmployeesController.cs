using Microsoft.AspNetCore.Mvc;
using EmployerService.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using EmployerService.models;


namespace EmployerService.Controllers
{
    [Route("api/[controller]/{action}")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDBContext _context;


        public EmployeesController(ApplicationDBContext context)
        {
            _context = context;
        }

        //GET: api/Employees
        [HttpGet]

        public IActionResult GetAll()
        {
            return Ok(_context.Employees);
        }

        [HttpGet("{id}")]

        public IActionResult GetById(int? id)
        {
            var employees = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (employees == null)
                return Problem(detail: "Employee with id " + id + " is not found.", statusCode: 404);

            return Ok(employees);
        }

        [HttpGet("{gender}")]

        public IActionResult GetByGender(string? gender = "All")
        {
            switch (gender.ToLower())
            {
                case "all":
                    return Ok(_context.Employees);
                case "male":
                    return Ok(_context.Employees.Where(e => e.Gender.ToLower() == "male"));
                case "female":
                    return Ok(_context.Employees.Where(e => e.Gender.ToLower() == "female"));
                default:
                    return Problem(detail: "Employee with gender " + gender + "is not found.", statusCode: 404);
            }
        }
        [HttpPost]
        public IActionResult Post(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();

            return CreatedAtAction("GetAll", new { id = employee.Id }, employee);
        }

        [HttpPut]

        public IActionResult Put(int? id, Employee employee)
        {
            var entity = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (entity == null)
                return Problem(detail: "Employee with id " + id + " is not found.", statusCode: 404);

            entity.FirstName = employee.FirstName;
            entity.LastName = employee.LastName;
            employee.Gender = employee.Gender;
            employee.Salary = employee.Salary;

            _context.SaveChanges();

            return Ok(entity);
        }

        [HttpDelete]
        public IActionResult Delete(int? id, Employee employee)
        {
            var entity = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (entity == null)
                return Problem(detail: "Employee with id " + id + " is not found.", statusCode: 404);

            _context.Employees.Remove(entity);
            _context.SaveChanges();

            return Ok(entity);
        }
    }
}

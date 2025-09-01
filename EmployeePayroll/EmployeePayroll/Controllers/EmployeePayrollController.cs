using CommonLayer.Model;
using ManagerLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EmployeePayroll.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeePayrollController : ControllerBase
    {
        private readonly IEmployeePayrollManager _manager;

        public EmployeePayrollController(IEmployeePayrollManager manager)
        {
            _manager = manager;
        }

        [HttpGet]
        public ActionResult<List<Employee>> GetAll() => Ok(_manager.GetAll());

        [HttpGet("{id}")]
        public ActionResult<Employee> GetById(int id)
        {
            var emp = _manager.GetById(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost]
        public ActionResult<Employee> Create(Employee employee)
        {
            var created = _manager.Create(employee);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public ActionResult<Employee> Update(int id, Employee employee)
        {
            var updated = _manager.Update(id, employee);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var ok = _manager.Delete(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}

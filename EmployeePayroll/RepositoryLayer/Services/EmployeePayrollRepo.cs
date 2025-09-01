using System.Collections.Generic;
using System.Linq;
using CommonLayer.Model;
using RepositoryLayer.Context;
using RepositoryLayer.Interfaces;

namespace RepositoryLayer.Services
{
    public class EmployeePayrollRepo : IEmployeePayrollRepo
    {
        private readonly EmployeePayrollDBContext _db;

        public EmployeePayrollRepo(EmployeePayrollDBContext db)
        {
            _db = db;
        }

        public List<Employee> GetAll() => _db.Employees.ToList();

        public Employee GetById(int id) => _db.Employees.FirstOrDefault(e => e.Id == id);

        public Employee Add(Employee employee)
        {
            _db.Employees.Add(employee);
            _db.SaveChanges();
            return employee;
        }

        public Employee Update(Employee employee)
        {
            var existing = _db.Employees.FirstOrDefault(e => e.Id == employee.Id);
            if (existing == null) return null;

            existing.Name = employee.Name;
            existing.Gender = employee.Gender;
            existing.Department = employee.Department;
            existing.Salary = employee.Salary;
            existing.StartDate = employee.StartDate;
            existing.ProfileImage = employee.ProfileImage;
            existing.Notes = employee.Notes;

            _db.SaveChanges();
            return existing;
        }

        public bool Delete(int id)
        {
            var emp = _db.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return false;

            _db.Employees.Remove(emp);
            _db.SaveChanges();
            return true;
        }
    }
}

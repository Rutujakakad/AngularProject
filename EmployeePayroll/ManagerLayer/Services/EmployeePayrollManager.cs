using System.Collections.Generic;
using CommonLayer.Model;
using ManagerLayer.Interfaces;
using RepositoryLayer.Interfaces;

namespace ManagerLayer.Services
{
    public class EmployeePayrollManager : IEmployeePayrollManager
    {
        private readonly IEmployeePayrollRepo _repo;

        public EmployeePayrollManager(IEmployeePayrollRepo repo)
        {
            _repo = repo;
        }

        public List<Employee> GetAll() => _repo.GetAll();

        public Employee GetById(int id) => _repo.GetById(id);

        public Employee Create(Employee employee) => _repo.Add(employee);

        public Employee Update(int id, Employee updated)
        {
            updated.Id = id;
            return _repo.Update(updated);
        }

        public bool Delete(int id) => _repo.Delete(id);
    }
}

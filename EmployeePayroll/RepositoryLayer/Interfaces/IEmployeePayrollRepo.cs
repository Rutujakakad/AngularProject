using System.Collections.Generic;
using CommonLayer.Model;

namespace RepositoryLayer.Interfaces
{
    public interface IEmployeePayrollRepo
    {
        List<Employee> GetAll();
        Employee GetById(int id);
        Employee Add(Employee employee);
        Employee Update(Employee employee);
        bool Delete(int id);
    }
}

using System.Collections.Generic;
using CommonLayer.Model;

namespace ManagerLayer.Interfaces
{
    public interface IEmployeePayrollManager
    {
        List<Employee> GetAll();
        Employee GetById(int id);
        Employee Create(Employee employee);
        Employee Update(int id, Employee updated);
        bool Delete(int id);
    }
}

using EmpManagement.DTOs;
using EmpManagement.Models;

namespace EmpManagement.Services
{
    public interface IEmployeeService
    {
        Task<bool> AddEmployee(EmployeeReqDTO employee);
        Task<bool> DeleteEmployee(int id);
        Task<bool> UpdateEmployee(EmployeeReqDTO employee, int id);
        Task<List<Employee>> GetAllEmployees();
        Task<Employee> GetEmployeeById(int id);
    }
}

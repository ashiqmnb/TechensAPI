using EmpManagement.Data;
using EmpManagement.DTOs;
using EmpManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmpManagement.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddEmployee(EmployeeReqDTO employee)
        {
            try
            {
                if (employee == null)
                {
                    throw new ArgumentNullException("Employee cannot be null");
                }

                var newEmp = new Employee
                {
                    Name = employee.Name,
                    Email = employee.Email,
                    DateOfJoin = employee.DateOfJoin,
                    Department = employee.Department
                };

                await _context.Employees.AddAsync(newEmp);
                await _context.SaveChangesAsync();
                return true;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            try
            {
                var emp = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
                if (emp == null)
                {
                    throw new Exception("Employee is not exist with this id");
                }
                
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            try
            {
                var employees = await _context.Employees.ToListAsync();
                return employees;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<Employee> GetEmployeeById(int id)
        {
            try
            {
                var emp = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
                if (emp == null)
                {
                    throw new Exception("Employee is not exist with this id");
                }
                return emp;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<bool> UpdateEmployee(EmployeeReqDTO newEmp, int id)
        {
            try
            {
                var emp = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
                if (emp == null)
                {
                    throw new Exception("Employee is not exist with this id");
                }
                
                emp.Name = newEmp.Name;
                emp.Email = newEmp.Email;
                emp.Department = newEmp.Department;
                emp.DateOfJoin = newEmp.DateOfJoin;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

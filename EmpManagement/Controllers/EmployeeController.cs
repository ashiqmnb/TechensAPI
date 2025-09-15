using EmpManagement.DTOs;
using EmpManagement.Models;
using EmpManagement.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmpManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        public readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }


        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeReqDTO employee)
        {
            try
            {
                var res = await _employeeService.AddEmployee(employee);
                if (res)
                {
                    return Ok("Employee added successfuly");
                }
                return BadRequest("Something went wrong!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            try
            {
                var res = await _employeeService.GetAllEmployees();
                if (res != null)
                {
                    return Ok(res);
                }
                return BadRequest("Something went wrong!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            try
            {
                var res = await _employeeService.GetEmployeeById(id);
                if (res != null)
                {
                    return Ok(res);
                }
                return BadRequest("Something went wrong!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeReqDTO employee)
        {
            try
            {
                var res = await _employeeService.UpdateEmployee(employee, id);
                if (res)
                {
                    return Ok("Employee updated successfuly");
                }
                return BadRequest("Something went wrong!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var res = await _employeeService.DeleteEmployee(id);
                if (res)
                {
                    return Ok("Employee deleted successfuly");
                }
                return BadRequest("Something went wrong!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        
    }
}

using System.ComponentModel.DataAnnotations;

namespace EmpManagement.DTOs
{
    public class EmployeeResDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Email { get; set; }
        public string Deartment { get; set; }
        public DateOnly DateOfJoin { get; set; }
    }
}

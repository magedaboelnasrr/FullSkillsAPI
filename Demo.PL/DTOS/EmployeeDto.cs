using Demo.PL.Entities;

namespace Demo.PL.DTOS
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }        
        public IFormFile Image { get; set; }
        public string ImageUrl { get; set; }
    }
}

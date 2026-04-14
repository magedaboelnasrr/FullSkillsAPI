using Demo.PL.Entities;
using Demo.PL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentsController(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }
        [HttpGet("GetAllDepartments")]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await departmentRepository.GetAllDepartmentsAsync();
            return Ok(departments);
        }
        [HttpGet("GetDepartmentById/{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var department = await departmentRepository.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            return Ok(department);
        }
        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartment(Department department)
        {
            var addedDepartment = await departmentRepository.AddDepartmentAsync(department);
            return Ok(addedDepartment);
        }
        [HttpPut("UpdateDepartment")]
        public async Task<IActionResult> UpdateDepartment(Department department)
        {
            var updatedDepartment = await departmentRepository.UpdateDepartmentAsync(department);
            if (updatedDepartment == null)
            {
                return NotFound();
            }
            return Ok(updatedDepartment);
        }
        [HttpDelete("DeleteDepartment/{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var deletedDepartment = await departmentRepository.DeleteDepartmentAsync(id);
            if (deletedDepartment == null)
            {
                return NotFound();
            }
            return Ok(deletedDepartment);
        }
    }
}

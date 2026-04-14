using Demo.PL.DTOS;
using Demo.PL.Entities;
using Demo.PL.Interfaces;
using Demo.PL.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeesController(IEmployeeRepository employeeRepository)
        {
            this._employeeRepository = employeeRepository;
        }
        [HttpGet("GetAllEmployees")]
        public async Task<IActionResult> GetAllEmployees([FromQuery] PaginationParams pagination)
        {
            // 👇 نجيب إجمالي عدد الموظفين
            var totalCount = await _employeeRepository.GetTotalCountAsync();

            // 👇 نجيب البيانات بالـ pagination
            var employees = await _employeeRepository
                .GetAllEmployeesAsync(pagination.PageNumber, pagination.PageSize);

            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            var result = employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Salary = e.Salary,
                ImageUrl = string.IsNullOrEmpty(e.ImagePath)
                    ? null
                    : $"{baseUrl}/images/employees/{e.ImagePath}"
            });

            // 👇 رجع كل حاجة مع بعض
            return Ok(new
            {
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                Data = result
            });
        }
        [HttpGet("GetEmployeeById/{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var e = await _employeeRepository.GetEmployeeByIdAsync(id);

            if (e == null)
                return NotFound();

            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            var result = new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Salary = e.Salary,
                ImageUrl = string.IsNullOrEmpty(e.ImagePath)
                    ? null
                    : $"{baseUrl}/images/employees/{e.ImagePath}"
            };

            return Ok(result);
        }
        [HttpPost("AddEmployee")]
        public async Task<IActionResult> AddEmployee([FromForm] EmployeeDto employeeDto)
        {
            string imageName = null;
            if(employeeDto.Image != null)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "employees");
                if(!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                imageName = Guid.NewGuid().ToString() + Path.GetExtension(employeeDto.Image.FileName);
                var filePath = Path.Combine(folderPath, imageName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await employeeDto.Image.CopyToAsync(stream);
                }
            }
            var employee = new Employee
            {
                Name = employeeDto.Name,
                Salary = employeeDto.Salary,
                DepartmentId = employeeDto.DepartmentId,
                ImagePath = imageName
            };
            var addedEmployee = await _employeeRepository.AddEmployeeAsync(employee);
            return Ok(addedEmployee);
        }
        [HttpPut("UpdateEmployee")]
        public async Task<IActionResult> UpdateEmployee([FromForm] EmployeeDto dto)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(dto.Id);

            if (employee == null)
                return NotFound();

            // ✅ تحديث البيانات العادية
            employee.Name = dto.Name;
            employee.Salary = dto.Salary;
            employee.DepartmentId = dto.DepartmentId;

            // ✅ لو فيه صورة جديدة
            if (dto.Image != null)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "employees");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // 🔥 حذف الصورة القديمة
                if (!string.IsNullOrEmpty(employee.ImagePath))
                {
                    var oldPath = Path.Combine(folderPath, employee.ImagePath);

                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                // 🔥 حفظ الصورة الجديدة
                var newImageName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Image.FileName);
                var newFilePath = Path.Combine(folderPath, newImageName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                employee.ImagePath = newImageName;
            }

            await _employeeRepository.UpdateEmployeeAsync(employee);

            return Ok(employee);
        }
        [HttpDelete("DeleteEmployee/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deletedEmployee = await _employeeRepository.DeleteEmployeeAsync(id);
            if (deletedEmployee == null)
            {
                return NotFound();
            }
            return Ok(deletedEmployee);
        }
    }
}

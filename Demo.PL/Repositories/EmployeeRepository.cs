using Demo.PL.Context;
using Demo.PL.Entities;
using Demo.PL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Demo.PL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            var data = await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }
        

        public async Task<Employee> DeleteEmployeeAsync(int id)
        {
            var deleted = await _context.Employees.FindAsync(id); 
            _context.Employees.Remove(deleted);
            await _context.SaveChangesAsync();
            return deleted;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync(int pageNumber, int pageSize)
        {
            return await _context.Employees.Include(d => d.Department).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<Employee> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees.Include(d => d.Department).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Employees.CountAsync();
        }

        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            var updatedEmployee = await _context.Employees.FindAsync(employee.Id);
            _context.Employees.Update(updatedEmployee);
            await _context.SaveChangesAsync();
            return updatedEmployee;
        }
    }
}

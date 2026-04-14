using Demo.PL.Context;
using Demo.PL.Entities;
using Demo.PL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Demo.PL.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Department> AddDepartmentAsync(Department department)
        {
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task<Department> DeleteDepartmentAsync(int id)
        {
            var department = _context.Departments.Find(id);
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
        {
            return await _context.Departments.Include(e => e.Employees).ToListAsync();
        }

        public async Task<Department> GetDepartmentByIdAsync(int id)
        {
            return await _context.Departments.Include(e => e.Employees).FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Department> UpdateDepartmentAsync(Department department)
        {
            var updatedDepartment = await _context.Departments.FindAsync(department.Id);
            _context.Departments.Update(updatedDepartment);
            await _context.SaveChangesAsync();
            return updatedDepartment;
        }
    }
}

using Demo.PL.Context;
using Demo.PL.Entities;

namespace Demo.PL.SeedData
{
    public static class DatabaseInitilzer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (!context.Departments.Any())
            {
                var departments = new List<Department>
                {
                    new Department { Name = "HR", Code = 101 },
                    new Department { Name = "IT", Code = 102 },
                    new Department { Name = "Finance", Code = 103 }
                };
                context.Departments.AddRange(departments);
                context.SaveChanges();
            }
            if (!context.Employees.Any())
            {
                var employees = new List<Employee>
                {
                    new Employee { Name = "Maged", Salary = 50000, DepartmentId = 1 },
                    new Employee { Name = "Mohamed", Salary = 60000, DepartmentId = 2 },
                    new Employee { Name = "Wael", Salary = 55000, DepartmentId = 3 }
                };
                context.Employees.AddRange(employees);
                context.SaveChanges();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqAssignment8
{
    // Step 2: Model classes
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Step 3: Create collections
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 },
                new Employee { Id = 2, Name = "Sarah", Department = "HR", Salary = 50000, DepartmentId = 2 },
                new Employee { Id = 3, Name = "Steve", Department = "IT", Salary = 70000, DepartmentId = 1 },
                new Employee { Id = 4, Name = "Anna", Department = "Finance", Salary = 80000, DepartmentId = 3 },
                new Employee { Id = 5, Name = "Mike", Department = "Finance", Salary = 65000, DepartmentId = 3 },
                new Employee { Id = 6, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 } // Duplicate name
            };

            List<Department> departments = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" },
                new Department { DepartmentId = 3, DepartmentName = "Finance" }
            };

            // 1. Filtering Data (Where)
            Console.WriteLine("1. Employees with Salary > 60000:");
            var highSalaryEmployees = employees.Where(e => e.Salary > 60000);
            foreach (var emp in highSalaryEmployees)
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            Console.WriteLine();

            // 2. Projection (Select)
            Console.WriteLine("2. Employee Names and Salaries:");
            var nameSalary = employees.Select(e => new { e.Name, e.Salary });
            foreach (var emp in nameSalary)
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            Console.WriteLine();

            // 3. Sorting
            Console.WriteLine("3A. Employees Sorted by Name (Ascending):");
            var sortedByName = employees.OrderBy(e => e.Name);
            foreach (var emp in sortedByName)
                Console.WriteLine($"{emp.Name}");
            Console.WriteLine();

            Console.WriteLine("3B. Employees Sorted by Salary (Descending):");
            var sortedBySalary = employees.OrderByDescending(e => e.Salary);
            foreach (var emp in sortedBySalary)
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            Console.WriteLine();

            // 4. Grouping (GroupBy)
            Console.WriteLine("4. Grouped by Department:");
            var groupedByDept = employees.GroupBy(e => e.Department);
            foreach (var group in groupedByDept)
            {
                Console.WriteLine($"{group.Key} Department:");
                foreach (var emp in group)
                    Console.WriteLine($" - {emp.Name}");
            }
            Console.WriteLine();

            // 5A. Inner Join
            Console.WriteLine("5A. Joined Data (Employee + Department):");
            var innerJoin = employees.Join(
                departments,
                emp => emp.DepartmentId,
                dept => dept.DepartmentId,
                (emp, dept) => new { emp.Name, dept.DepartmentName }
            );
            foreach (var result in innerJoin)
                Console.WriteLine($"{result.Name} - {result.DepartmentName}");
            Console.WriteLine();

            // 5B. Group Join
            Console.WriteLine("5B. GroupJoin (Departments with Employees):");
            var groupJoin = departments.GroupJoin(
                employees,
                dept => dept.DepartmentId,
                emp => emp.DepartmentId,
                (dept, emps) => new { dept.DepartmentName, Employees = emps }
            );

            foreach (var deptGroup in groupJoin)
            {
                Console.WriteLine($"{deptGroup.DepartmentName} Department:");
                foreach (var emp in deptGroup.Employees)
                    Console.WriteLine($" - {emp.Name}");
            }
            Console.WriteLine();

            // 6. Distinct Elements
            Console.WriteLine("6. Distinct Employee Names:");
            var distinctNames = employees.Select(e => e.Name).Distinct();
            Console.WriteLine(string.Join(", ", distinctNames));
            Console.WriteLine();

            // 7. Pagination (Skip, Take)
            Console.WriteLine("7. Pagination (Page 2):");
            int pageSize = 2;
            int pageNumber = 2;
            var page2 = employees.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            for (int i = 0; i < page2.Count; i++)
                Console.WriteLine($"Employee {(pageNumber - 1) * pageSize + i + 1}: {page2[i].Name}");
        }
    }
}
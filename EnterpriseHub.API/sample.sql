Select DB_NAME() as DatabaseName;

Select * from sys.tables;

Select Id, Name, Department,Salary, DepartmentId from dbo.Employees;

Select * from dbo.Departments;

Select * from dbo.__EFMigrationsHistory;

Select * from dbo.Employees e Left join dbo.Departments d on e.DepartmentId = d.Id;


Select * from dbo.Employees e LEFT JOIN dbo.Departments d ON e.DepartmentId=d.Id;

Select Id, Name, DepartmentId, Salary from dbo.Employees e where e.DepartmentId = 1 ORDER BY e.Salary DESC;

select * from dbo.Employees e where e.DepartmentId = 1 ORDER BY e.Salary DESC;

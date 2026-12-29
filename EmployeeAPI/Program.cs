
using EmployeeAPI.models;

var builder = WebApplication.CreateBuilder(args);

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Initial employee details
List<Employee> employees = new List<Employee>
{
    new Employee
    {
        Id = 1,
        Name = "Arun",
        Department = "IT",
        Email = "arun@gmail.com",
        Salary = 25000
    },
    new Employee
    {
        Id = 2,
        Name = "Priya",
        Department = "HR",
        Email = "priya@gmail.com",
        Salary = 30000
    },
    new Employee
    {
        Id = 3,
        Name = "Kumar",
        Department = "Finance",
        Email = "kumar@gmail.com",
        Salary = 35000
    }
};

// GET - Get all employees
app.MapGet("/api/employees", () =>
{
    return Results.Ok(employees);
});

// GET - Get employee by ID
app.MapGet("/api/employees/{id:int}", (int id) =>
{
    var employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee == null)
        return Results.NotFound("Employee not found");

    return Results.Ok(employee);
});

// POST - Add employee
app.MapPost("/api/employees", (Employee employee) =>
{
    employee.Id = employees.Count == 0
        ? 1
        : employees.Max(e => e.Id) + 1;

    employees.Add(employee);

    return Results.Created(
        $"/api/employees/{employee.Id}",
        employee
    );
});

// PUT - Update employee
app.MapPut("/api/employees/{id:int}", (int id, Employee updatedEmployee) =>
{
    var employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee == null)
        return Results.NotFound("Employee not found");

    employee.Name = updatedEmployee.Name;
    employee.Department = updatedEmployee.Department;
    employee.Email = updatedEmployee.Email;
    employee.Salary = updatedEmployee.Salary;

    return Results.Ok(employee);
});

// DELETE - Delete employee
app.MapDelete("/api/employees/{id:int}", (int id) =>
{
    var employee = employees.FirstOrDefault(e => e.Id == id);

    if (employee == null)
        return Results.NotFound("Employee not found");

    employees.Remove(employee);

    return Results.Ok("Employee deleted successfully");
});
app.MapGet("/api/addition", () =>
{
    int a = 10;
    int b = 20;

    int result = a -b;

    return Results.Ok(result);
});

app.Run();
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.Run(async (HttpContext context) =>
{
    if (context.Request.Method == "GET")
    {
        if (context.Request.Path == "/")
        {
            await context.Response.WriteAsync($"The method is: {context.Request.Method} \n");
            await context.Response.WriteAsync($"The Url is: {context.Request.Path} \n");

            await context.Response.WriteAsync($"Headers: \n");
            foreach (var key in context.Request.Headers.Keys)
            {
                await context.Response.WriteAsync($"  {key}: {context.Request.Headers[key]} \n");
            }
        }
        else if (context.Request.Path == "/employees")
        {
            //await context.Response.WriteAsync("This is the employees page.");
            var employees = EmployeesRepository.GetAllEmployees();
            await context.Response.WriteAsync("Employees:\n");
            foreach (var employee in employees)
            {
                await context.Response.WriteAsync($"{employee.Name} - {employee.Position}: ${employee.Salary:F2}\n");
            }
        }
        else
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsync("Page not found.");
        }
    }
    else if (context.Request.Method == "POST")
    {
        if (context.Request.Path.StartsWithSegments("/employees"))
        {
            using var reader = new StreamReader(context.Request.Body);
            var body = await reader.ReadToEndAsync();
            // Process the POST data (e.g., parse JSON, extract form fields)
            var employee = JsonSerializer.Deserialize<Employee>(body);

            EmployeesRepository.AddEmployee(employee);
        }
    }
    
    
});

app.Run();

static class EmployeesRepository
{
    private static List<Employee> employees = new List<Employee>
    {
        new Employee(1, "John Doe", "Engineer", 80000),
        new Employee(2, "Jane Smith", "Manager", 90000),
        new Employee(3, "Sam Brown", "Technician", 70000)
    };
    public static List<Employee> GetAllEmployees() => employees;

    public static void AddEmployee(Employee? employee)
    {
        if (employee != null)
        {
            employees.Add(employee);
        }
    }

}

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Position { get; set; }
    public double Salary { get; set; }

    public Employee(int id, string name, string position, double salary)
    {
        Id = id;
        Name = name;
        Position = position;
        Salary = salary;
    }
}

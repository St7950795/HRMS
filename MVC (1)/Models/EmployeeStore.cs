using System.Text.Json;

public class EmployeeStore(IWebHostEnvironment environment)
{
    private readonly string file = Path.Combine(environment.ContentRootPath, "App_Data", "staff.json");
    private readonly object gate = new();

    public class Records
    {
        public List<string> Roles { get; set; } = [];
        public List<string> Designations { get; set; } = [];
        public List<Employee> Employees { get; set; } = [];
    }

    public Records Read()
    {
        lock (gate)
        {
            return File.Exists(file) ? JsonSerializer.Deserialize<Records>(File.ReadAllText(file))! : new();
        }
    }

    public string? Add(Func<Records, string?> update)
    {
        lock (gate)
        {
            var data = Read();
            var error = update(data);
            if (error != null) return error;

            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file + ".tmp", JsonSerializer.Serialize(data));
            File.Move(file + ".tmp", file, true);
            return null;
        }
    }
}

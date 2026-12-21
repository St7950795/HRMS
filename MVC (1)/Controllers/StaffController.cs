using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

[AutoValidateAntiforgeryToken]
public class StaffController(EmployeeStore store) : Controller
{
    [HttpGet]
    public IActionResult AddEmployee() => EmployeeForm(new Employee());

    private IActionResult EmployeeForm(Employee employee)
    {
        var data = store.Read();
        ViewBag.Roles = new SelectList(data.Roles);
        ViewBag.Designations = new SelectList(data.Designations);
        return View("AddEmployee", employee);
    }

    [HttpPost]
    public IActionResult AddEmployee(Employee employee)
    {
        if (!ModelState.IsValid) return EmployeeForm(employee);

        var error = store.Add(data =>
        {
            if (!data.Roles.Contains(employee.Role) || !data.Designations.Contains(employee.Designation))
                return "Choose an existing role and designation.";
            if (data.Employees.Any(e => e.Email.Equals(employee.Email, StringComparison.OrdinalIgnoreCase)))
                return "An employee with this email already exists.";
            data.Employees.Add(employee);
            return null;
        });

        if (error == null) return Saved("Employee");
        ModelState.AddModelError("", error);
        return EmployeeForm(employee);
    }

    [HttpGet]
    public IActionResult AddRole() => View();

    [HttpPost]
    public IActionResult AddRole(string? name) => AddName(name, "Role", data => data.Roles);

    [HttpGet]
    public IActionResult AddDesignation() => View();

    [HttpPost]
    public IActionResult AddDesignation(string? name) => AddName(name, "Designation", data => data.Designations);

    private IActionResult AddName(string? name, string label, Func<EmployeeStore.Records, List<string>> select)
    {
        name = name?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 100)
        {
            ModelState.AddModelError("", "Enter a name of up to 100 characters.");
            return View();
        }

        var error = store.Add(data =>
        {
            var names = select(data);
            if (names.Contains(name, StringComparer.OrdinalIgnoreCase)) return label + " already exists.";
            names.Add(name);
            return null;
        });

        if (error == null) return Saved(label);
        ModelState.AddModelError("", error);
        return View();
    }

    private IActionResult Saved(string label)
    {
        TempData["Success"] = label + " added.";
        return RedirectToAction("Add" + label);
    }
}

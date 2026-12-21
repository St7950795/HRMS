var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<EmployeeStore>();

var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Staff}/{action=AddEmployee}");
app.Run();

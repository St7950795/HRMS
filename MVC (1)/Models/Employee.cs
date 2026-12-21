using System.ComponentModel.DataAnnotations;

public class Employee
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Role { get; set; } = "";

    [Required]
    public string Designation { get; set; } = "";
}

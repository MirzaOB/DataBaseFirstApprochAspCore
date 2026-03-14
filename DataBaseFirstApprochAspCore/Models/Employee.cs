using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DataBaseFirstApprochAspCore.Models;

public partial class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Employee name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must contain only letters")]
    public string EmployeeName { get; set; } = null!;

    [Required(ErrorMessage = "Gender is required")]
    public string Gender { get; set; } = null!;

    [Range(18, 65, ErrorMessage = "Age must be between 18 and 65")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Department is required")]
    [StringLength(50)]
    public string Department { get; set; } = null!;

    [Required(ErrorMessage = "Salary is required")]
    [Range(1000, 1000000, ErrorMessage = "Salary must be between 1000 and 1000000")]
    public decimal Salary { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Phone number must be exactly 10 digits")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Address is required")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 200 characters")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Joining date is required")]
    public DateTime? JoiningDate { get; set; }
}
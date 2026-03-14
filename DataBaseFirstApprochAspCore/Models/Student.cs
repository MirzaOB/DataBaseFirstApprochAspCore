using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DataBaseFirstApprochAspCore.Models;

public partial class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Student name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must contain only letters")]
    public string StudentName { get; set; } = null!;

    [Required(ErrorMessage = "Gender is required")]
    public string StudentGender { get; set; } = null!;

    [Range(5, 30, ErrorMessage = "Age must be between 5 and 30")]
    public int Age { get; set; }

    [Range(1, 12, ErrorMessage = "Standard must be between 1 and 12")]
    public int Standard { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Phone number must be 10 digits")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Address is required")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Address must be between 5 and 200 characters")]
    public string? Address { get; set; }
}
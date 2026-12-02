using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SchoolApp.Validation;

namespace SchoolApp.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [RegularExpression(@"^\d{4}-\d{4}$", ErrorMessage = "Student number must follow the format YYYY-NNNN (e.g., 2026-0001).")]
public string? StudentNo { get; set; }

        [Display(Name = "Full Name")]
[Required(ErrorMessage = "Please enter the student's name. - Lexine")]
[StringLength(100, ErrorMessage = "The name can't be longer than 100 characters.")]
public string? Name { get; set; }

[Display(Name = "Email Address")]
[Required(ErrorMessage = "Please enter an email address.")]
[EmailAddress(ErrorMessage = "Please enter a valid email, like ana@example.com.")]
public string? Email { get; set; }

[NotMapped]
[Display(Name = "Confirm Email Address")]
[Required(ErrorMessage = "Please confirm your email address.")]
[Compare("Email", ErrorMessage = "The email addresses do not match.")]
public string? ConfirmEmail { get; set; }

[Display(Name = "Phone Number")]
[Phone(ErrorMessage = "Please enter a valid phone number.")]
public string? Phone { get; set; }

[Range(16, 60, ErrorMessage = "Age must be from 16 to 60.")]
public int? Age { get; set; }

       [Display(Name = "Birth Date")]
[DataType(DataType.Date)]
[NotFutureDate(ErrorMessage = "Birth date can't be in the future.")]
public DateTime? BirthDate { get; set; }
    }
}
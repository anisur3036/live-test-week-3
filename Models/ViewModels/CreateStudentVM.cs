using System.ComponentModel.DataAnnotations;

namespace StudentMgmtSystem.Models.ViewModels
{
    public class CreateStudentVM
    {
        [Required]
        public required string FirstName { get; set; }
        [Required]
        public required string LastName { get; set; }
        [Required]
        [EmailAddress]
        public required string Email { get; set; }
        [Required]
        [Range(1, 100, ErrorMessage = "Age must be between 1 and 100.")]
        public int Age { get; set; }
    }
}
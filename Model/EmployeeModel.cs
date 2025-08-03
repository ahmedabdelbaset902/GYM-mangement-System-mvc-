using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ServiceStack;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Panal.Model
{
    public class EmployeeModel
    {
        [Key]
        [ValidateNever]
        public int Id { get; set; }
        [Required(ErrorMessage = "please enter employee name")]
        [StringLength(100, ErrorMessage = "name must be less than 100")]
        public string Name { get; set; } = "";
        [Required(ErrorMessage = "please enter title")]
        [StringLength(80, ErrorMessage = "title must be less than 80")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Please enter price")]
        [Range(1, int.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public int? Price { get; set; }

        [Required(ErrorMessage = "Please enter phone number")]
        [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "Phone number must be valid")]
        public string? PhoneNumber { get; set; }
    }

}


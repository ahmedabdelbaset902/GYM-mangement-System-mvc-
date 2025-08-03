using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Panal.Model
{
    public class Customers
    {
        [Key]
        [ValidateNever]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Please enter customer name")]
        [StringLength(100, ErrorMessage = "Name must be less than 100 characters")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Please enter price")]
        [Range(1, int.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public int? Price { get; set; }

        [Required(ErrorMessage = "Please enter phone number")]
        [RegularExpression(@"^01[0-9]{8,10}$", ErrorMessage = "Phone number must be valid")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please enter start date")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "Please enter end date")]
        public DateTime? EndDate { get; set; }

        [StringLength(200)]
        public string TypeTrainning { get; set; } = "";
    }
}

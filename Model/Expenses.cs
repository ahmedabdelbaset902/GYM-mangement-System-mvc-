using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ServiceStack;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Panal.Model
{
    public class Expenses
    {
        [Key]
        public int ExpenseId { get; set; }

        [Required(ErrorMessage = "اسم المصروف مطلوب")]
        public string ExpenseName { get; set; } = "";

        [Required(ErrorMessage = "المبلغ مطلوب")]
        [Range(1, double.MaxValue, ErrorMessage = "يجب أن يكون المبلغ أكبر من 0")]
        public int? Amount { get; set; }

        [Required(ErrorMessage = "التاريخ مطلوب")]
        public DateTime? Date { get; set; }

        public string? Notes { get; set; }
    }
}

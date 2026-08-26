using System.ComponentModel.DataAnnotations;

namespace ExpenseApplication.Models
{
    public class EmployeeExpenseFormModelView
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Please Enter Currency")]
        public string CurrencySign { get; set; }

        public string Reason { get; set; }

        public DateTime ApprovedDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public int FormStatusId { get; set; }

        public List<ExpensesModelView> ExpensesList { get; set; } = new List<ExpensesModelView>();

    }
}

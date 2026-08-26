namespace ExpenseApplication.Models
{
    public class EmployeeExpenseDetailViewModel
    {
        public int Id { get; set; }

        public int FormId { get; set; }

        public int ExpenseId { get; set; }

        public string ExpenseType { get; set; }

        public string CurrencySign { get; set; }

        public float Amount { get; set; }

        public string StatusName { get; set; }

        public DateTime? ApprovalDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public string Reason { get; set; }

        public List<EmployeeExpenseDetailViewModel> ExpenseList = new List<EmployeeExpenseDetailViewModel>();
    }
}

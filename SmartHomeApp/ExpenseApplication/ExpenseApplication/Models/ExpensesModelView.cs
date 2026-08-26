namespace ExpenseApplication.Models
{
    public class ExpensesModelView
    {
        public int Id { get; set; }

        public int EmployeeExpenseFormId { get; set; }

        public string ExpenseType { get; set; }

        public int Amount { get; set; }
    }
}

namespace ExpenseApplication.Models
{
    public class ExpenseHistoryModelView
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string FullName { get; set; }

        public string ExpenseType { get; set; }

        public string HistoryDescription { get; set; }

        public List<ExpenseHistoryModelView> expenseHistoryModelView = new List<ExpenseHistoryModelView>();
    }
}

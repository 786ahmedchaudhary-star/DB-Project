namespace ExpenseApplication.Models
{
    public class ReportListViewModel
    {
        public int Id { get; set; }

        public int FormStatusId { get; set; }

        public int RowCount { get; set; }

        public string ExpenseType { get; set; }

        public float Amount { get; set; }

    }
}

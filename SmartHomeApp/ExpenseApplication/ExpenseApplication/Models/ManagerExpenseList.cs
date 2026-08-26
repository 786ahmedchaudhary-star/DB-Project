namespace ExpenseApplication.Models
{
    public class ManagerExpenseList
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public  int FormId { get; set; }

        public int ExpenseId { get; set; }

        public string ExpenseType { get; set; }

        public string CurrencySign { get; set;}

        public float Amount { get; set; }

        public DateTime BillDate { get; set; }

        public int FormStatusId { get; set; }

        public List<ManagerExpenseList> managerExpenseLists = new List<ManagerExpenseList>();
    }
}

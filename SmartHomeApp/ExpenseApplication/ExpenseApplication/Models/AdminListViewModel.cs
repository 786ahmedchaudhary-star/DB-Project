namespace ExpenseApplication.Models
{
    public class AdminListViewModel
    {
        public int Id { get; set; }

        public int ExpenseId { get; set; }

        public string ExpenseType { get; set; }

        public string CurrencySign { get; set; }

        public float Amount { get; set; }

        public List<AdminListViewModel> adminListViewModel = new List<AdminListViewModel>();
    }
}

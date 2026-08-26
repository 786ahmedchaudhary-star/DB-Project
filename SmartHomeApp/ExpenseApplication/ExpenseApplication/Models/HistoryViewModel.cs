using System.Runtime.InteropServices;

namespace ExpenseApplication.Models
{
    public class HistoryViewModel
    {
        public int Id { get; set; }

        public int EmployeeId {  get; set; }
        
        public int ExpenseId { get; set; }

        public string HistoryDescription { get; set; }
    }
}

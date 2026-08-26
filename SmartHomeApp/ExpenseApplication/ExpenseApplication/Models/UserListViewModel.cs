namespace ExpenseApplication.Models
{
    public class UserListViewModel
    {
        public string u_id { get; set; }
        
        public string email { get; set; }

        public List<UserListViewModel> userListViewModel = new List<UserListViewModel>();
    }
}

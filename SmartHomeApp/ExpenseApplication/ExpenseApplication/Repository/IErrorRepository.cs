using ExpenseApplication.Models;

namespace ExpenseApplication.Repository
{
    public interface IErrorRepository
    {
        public Task<ErrorViewModel> insertError(string description);

    }
}

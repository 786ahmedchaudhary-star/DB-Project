using ExpenseApplication.Models;

namespace ExpenseApplication.Repository
{
    public interface ISharedRepository
    {
        public Task<HistoryViewModel> insertHistoryData(HistoryViewModel model);

    }
}

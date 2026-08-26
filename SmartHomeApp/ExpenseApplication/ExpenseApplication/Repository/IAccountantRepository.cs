using ExpenseApplication.Models;

namespace ExpenseApplication.Repository
{
    public interface IAccountantRepository
    {
        public Task<List<RoomListModelView>> getAllApprovedExpenses(string querySearch);

        public Task<EmployeeExpenseFormModelView> UpdateFormstatus(int employeeExpenseFormId, string userId, List<int> expenseId);

    }
}

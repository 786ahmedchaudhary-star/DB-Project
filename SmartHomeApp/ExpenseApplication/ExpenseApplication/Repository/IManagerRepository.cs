using ExpenseApplication.Models;

namespace ExpenseApplication.Repository
{
    public interface IManagerRepository
    {
        /// <summary>
        /// Used to show the list of pending expenses
        /// Used to show the list of expenses that are searched for
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="querySearch"></param>
        /// <returns></returns>
        public Task<List<ManagerExpenseList>> getAllManagerExpenses(string userId, string querySearch);

        /// <summary>
        /// Used to accept or reject an expense
        /// </summary>
        /// <param name="employeeExpenseFormId"></param>
        /// <param name="formStatusId"></param>
        /// <param name="reason"></param>
        /// <param name="expenseId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Task<EmployeeExpenseFormModelView> UpdateFormstatus(int employeeExpenseFormId,int formStatusId, string reason, List<int>expenseId, string userId);
    }
}

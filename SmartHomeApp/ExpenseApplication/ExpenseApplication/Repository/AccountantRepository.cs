using Dapper;
using ExpenseApplication.Models;
using ExpenseApplication.Service;
using System.Data;
using static Dapper.SqlMapper;

namespace ExpenseApplication.Repository
{
    public class AccountantRepository : IAccountantRepository
    {

        private readonly IDapper _dapper;
        private readonly ISharedRepository _sharedRepository;

        public AccountantRepository(IDapper dapper, ISharedRepository sharedRepository)
        {
            _dapper = dapper;
            _sharedRepository = sharedRepository;
        }

        /// <summary>
        /// Used to get employee id using user id from employee table
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public int GetAccountantId(string UserId)
        {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("UserId", UserId, DbType.String);
            int accountantId = Task.FromResult(_dapper.Get<int>("[dbo].[GetEmployeeEId]"
              , dynamicParameters,
              commandType: CommandType.StoredProcedure)).Result;
            return accountantId;
        }



      

        /// <summary>
        /// Used to show the list of pending expenses
        /// Used to show the list of expenses that are searched for
        /// </summary>
        /// <param name="querySearch"></param>
        /// <returns></returns>
        public async Task<List<RoomListModelView>> getAllApprovedExpenses(string querySearch)
        {
            var dynamicParameters = new DynamicParameters();
            if (querySearch != null)
            {
                dynamicParameters.Add("Search", 1, DbType.Int32);
                dynamicParameters.Add("SearchString", querySearch, DbType.String);
            }

            RoomListModelView viewModel = new RoomListModelView();
            viewModel.accountantLists = await Task.FromResult(_dapper.GetAll<RoomListModelView>("[dbo].[GetAccountantList]"
             , dynamicParameters,
             commandType: CommandType.StoredProcedure));
            return viewModel.accountantLists;
        }

        /// <summary>
        /// Used to Pay for the Expense
        /// </summary>
        /// <param name="employeeExpenseFormId"></param>
        /// <param name="userId"></param>
        /// <param name="expenseId"></param>
        /// <returns></returns>
        public async Task<EmployeeExpenseFormModelView> UpdateFormstatus(int employeeExpenseFormId, string userId, List<int> expenseId)
        {
            var dbParams = new DynamicParameters();
            dbParams.Add("EmployeeExpenseFormId", employeeExpenseFormId, DbType.Int32);
            dbParams.Add("FormStatusId", (int)FormStatusViewModel.Paid, DbType.Int32);
            EmployeeExpenseFormModelView result = await Task.FromResult(_dapper.Update<EmployeeExpenseFormModelView>("[dbo].[UpdateFormStatus]"
             , dbParams,
             commandType: CommandType.StoredProcedure));

            int accounatntId = GetAccountantId(userId);
            HistoryViewModel historyViewModel = new HistoryViewModel();
            historyViewModel.EmployeeId = accounatntId;
            historyViewModel.HistoryDescription = "Expense Paid By Accountant";

            foreach(var item in expenseId)
            {
                historyViewModel.ExpenseId = item;
                await _sharedRepository.insertHistoryData(historyViewModel);

            }
            return result;
        }

    }
}

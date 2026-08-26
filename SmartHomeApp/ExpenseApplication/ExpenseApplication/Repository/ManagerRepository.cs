using Dapper;
using ExpenseApplication.Models;
using ExpenseApplication.Service;
using System.Data;

namespace ExpenseApplication.Repository
{
    public class ManagerRepository : IManagerRepository
    {
        private readonly IDapper _dapper;
        private readonly ISharedRepository _sharedRepository;

        public ManagerRepository(IDapper dapper, ISharedRepository sharedRepository)
        {
            _dapper = dapper;
            _sharedRepository = sharedRepository;
        }

        /// <summary>
        /// Used to get employee id based on user id from employee table
        /// </summary>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public int GetManagerId(string UserId)
        {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("UserId", UserId, DbType.String);
            int managerId = Task.FromResult(_dapper.Get<int>("[dbo].[GetEmployeeEId]"
              , dynamicParameters,
              commandType: CommandType.StoredProcedure)).Result;
            return managerId;
        }

        /// <summary>
        /// Used to show the list of pending expenses
        /// Used to show the list of expenses that are searched for
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="querySearch"></param>
        /// <returns></returns>
        public async Task<List<ManagerExpenseList>> getAllManagerExpenses(string userId, string querySearch)
        {
            var dynamicParameters = new DynamicParameters();
            int managerId = GetManagerId(userId);
            dynamicParameters.Add("EmployeeId", managerId, DbType.Int32);
            dynamicParameters.Add("FormStatusId", (int)FormStatusViewModel.Pending, DbType.Int32);

            if(querySearch != null)
            {
                dynamicParameters.Add("Search", 1, DbType.Int32);
                dynamicParameters.Add("SearchString", querySearch, DbType.String);
            }


            ManagerExpenseList viewModel = new ManagerExpenseList();
            viewModel.managerExpenseLists = await Task.FromResult(_dapper.GetAll<ManagerExpenseList>("[dbo].[GetPendingExpenseList]"
              , dynamicParameters,
              commandType: CommandType.StoredProcedure));
            return viewModel.managerExpenseLists;
        }

        /// <summary>
        /// Used to accept or reject an expense
        /// </summary>
        /// <param name="employeeExpenseFormId"></param>
        /// <param name="formStatusId"></param>
        /// <param name="reason"></param>
        /// <param name="expenseId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<EmployeeExpenseFormModelView> UpdateFormstatus(int employeeExpenseFormId,int formStatusId,string reason, List<int> expenseId, string userId)
        {
            int managerId = GetManagerId(userId);
            var dbParams = new DynamicParameters();
            dbParams.Add("EmployeeExpenseFormId", employeeExpenseFormId, DbType.Int32);
            dbParams.Add("FormStatusId", formStatusId, DbType.Int32);

            HistoryViewModel viewModel= new HistoryViewModel();
            viewModel.EmployeeId = managerId;
            viewModel.HistoryDescription = "Expense Approved by Manager";

            if (formStatusId == 3)
            {
                dbParams.Add("Reason", reason, DbType.String);
                viewModel.HistoryDescription = "Expense Rejected by Manager";
            }

            foreach (var item in expenseId)
            {
                viewModel.ExpenseId = item;
                await _sharedRepository.insertHistoryData(viewModel);
            }

            EmployeeExpenseFormModelView result = await Task.FromResult(_dapper.Update<EmployeeExpenseFormModelView>("[dbo].[UpdateFormStatus]"
             , dbParams,
             commandType: CommandType.StoredProcedure));
            return result;
        }
    }
}

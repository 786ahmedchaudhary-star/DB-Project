using Dapper;
using ExpenseApplication.Models;
using ExpenseApplication.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Data;

namespace ExpenseApplication.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDapper _dapper;
        private readonly ISharedRepository _sharedRepository;

        public EmployeeRepository(IDapper dapper, ISharedRepository sharedRepository)
        {
            _dapper = dapper;
            _sharedRepository = sharedRepository;
        }

        public int GetEmployeeId(string UserId)
        {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("UserId", UserId, DbType.String);
            int employeeId  = Task.FromResult(_dapper.Get<int>("[dbo].[GetEmployeeEId]"
              , dynamicParameters,
              commandType: CommandType.StoredProcedure)).Result;
            return employeeId;
        }

        public async Task<List<RoomListModelView>> getAllRooms()
        {
            var dynamicParameters = new DynamicParameters();

            RoomListModelView viewModel = new RoomListModelView();
            viewModel.accountantLists = await Task.FromResult(_dapper.GetAll<RoomListModelView>("[dbo].[sp_GetAllRooms]"
             , dynamicParameters,
             commandType: CommandType.StoredProcedure));
            return viewModel.accountantLists;
        }





        public async Task<List<deviceListModelView>> getAllDevices()
        {
            var dynamicParameters = new DynamicParameters();
            deviceListModelView viewModel = new deviceListModelView();
            viewModel.deviceLists = await Task.FromResult(_dapper.GetAll<deviceListModelView>("[dbo].[sp_GetAllDevices]"
             , dynamicParameters,
             commandType: CommandType.StoredProcedure));
            return viewModel.deviceLists;
        }

        public async Task<List<RoomDeviceListModelView>> getAllUserDevices(string userid)
        {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@UserId", userid, DbType.String);
           
            RoomDeviceListModelView viewModel = new RoomDeviceListModelView();
            viewModel.roomDeviceList = await Task.FromResult(_dapper.GetAll<RoomDeviceListModelView>("[dbo].[sp_GetUserRoomDevice]"
             , dynamicParameters,
             commandType: CommandType.StoredProcedure));
            return viewModel.roomDeviceList;
        }


        public async Task<List<GetAddDeviceListViewModel>> GetDeviceList()
        {
            var dynamicParameters = new DynamicParameters();
            var result = await Task.FromResult(
                _dapper.GetAll<GetAddDeviceListViewModel>(
                    "[dbo].[sp_GetAddDevice]",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                )
            );

            return result.ToList();
        }









        public async Task<AddDevice> AddDevice(int r_id, int d_id,string u_id)
        {
            var dynamicParameters = new DynamicParameters();
             dynamicParameters.Add("@r_id", r_id, DbType.Int64);
            dynamicParameters.Add("@d_id", d_id, DbType.Int64);
            dynamicParameters.Add("@u_id", u_id, DbType.String);
            
            var result3 = await Task.FromResult(_dapper.Insert<AddDevice>("[dbo].[sp_AddDevice]"
                       , dynamicParameters,
                       commandType: CommandType.StoredProcedure));
            return result3;
        }

        public async Task<AddDevice> RemoveDevice(int r_d_pk, int r_id, int d_id, string u_id)
        {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@r_d_pk", r_d_pk, DbType.Int64);
            dynamicParameters.Add("@r_id", r_id, DbType.Int64);
            dynamicParameters.Add("@d_id", d_id, DbType.Int64);
            dynamicParameters.Add("@u_id", u_id, DbType.String);

            var result3 = await Task.FromResult(_dapper.Insert<AddDevice>("[dbo].[sp_RemoveDevice]"
                       , dynamicParameters,
                       commandType: CommandType.StoredProcedure));
            return result3;
        }






        public async Task<DeviceScheduleViewModel> DeviceScheduling(int r_d_pk, DateTime start_time, DateTime end_time)
        {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@r_d_pk", r_d_pk, DbType.Int64);
            dynamicParameters.Add("@start_time", start_time, DbType.DateTime);
            dynamicParameters.Add("@end_time", end_time, DbType.DateTime);

            var result3 = await Task.FromResult(_dapper.Insert<DeviceScheduleViewModel>("[dbo].[sp_DeviceScheduling]"
                       , dynamicParameters,
                       commandType: CommandType.StoredProcedure));
            return result3;
        }



        public async Task<List<GetRemoveDeviceListViewModel>> removeDeviceList(string userid)
        {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@UserId", userid, DbType.String);

            GetRemoveDeviceListViewModel viewModel = new GetRemoveDeviceListViewModel();
            viewModel.getRemoveDeviceList = await Task.FromResult(_dapper.GetAll<GetRemoveDeviceListViewModel>("[dbo].[sp_GetRemoveDeviceList]"
             , dynamicParameters,
             commandType: CommandType.StoredProcedure));
            return viewModel.getRemoveDeviceList;

        }



        public async Task<AddDevice> ToggleDevice(int r_d_pk, int r_id, int d_id, string u_id)
        {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@r_d_pk", r_d_pk, DbType.Int64);
            dynamicParameters.Add("@r_id", r_id, DbType.Int64);
            dynamicParameters.Add("@d_id", d_id, DbType.Int64);
            dynamicParameters.Add("@u_id", u_id, DbType.String);

            var result3 = await Task.FromResult(_dapper.Insert<AddDevice>("[dbo].[sp_ToggleDevice]"
                       , dynamicParameters,
                       commandType: CommandType.StoredProcedure));
            return result3;
        }

       










        public async Task<List<EmployeeExpenseDetailViewModel>> getAllExpenses(string userId, string querySearch)
        {
            var dynamicParameters = new DynamicParameters();
            int employeeId = GetEmployeeId(userId);
            dynamicParameters.Add("EmployeeId", employeeId, DbType.Int32);

            if (querySearch != null)
            {
                dynamicParameters.Add("Search", 1, DbType.Int32);
                dynamicParameters.Add("SearchString", querySearch, DbType.String);
            }

            EmployeeExpenseDetailViewModel viewModel = new EmployeeExpenseDetailViewModel();
            viewModel.ExpenseList = await Task.FromResult(_dapper.GetAll<EmployeeExpenseDetailViewModel>("[dbo].[GetEmployeeExpenseDetail]"
              , dynamicParameters,
              commandType: CommandType.StoredProcedure));
            return viewModel.ExpenseList;
        }

        public async Task<EmployeeExpenseFormModelView> insertEmployeeExpenseForm(string userId, EmployeeExpenseFormModelView expenseFormModelView)
        {
            var dynamicParameters = new DynamicParameters();
            int employeeId = GetEmployeeId(userId);
            dynamicParameters.Add("EmployeeId", employeeId, DbType.Int32);
            dynamicParameters.Add("CurrencySign", expenseFormModelView.CurrencySign, DbType.String);
            dynamicParameters.Add("FormStatusId", 1, DbType.Int32);
            HistoryViewModel viewModel = new HistoryViewModel();
            viewModel.EmployeeId = employeeId;


            var result1 = await Task.FromResult(_dapper.Insert<EmployeeExpenseFormModelView>("[dbo].[InsertExpenseEmployeeForm]"
            , dynamicParameters,
            commandType: CommandType.StoredProcedure));

            foreach (var expenses in expenseFormModelView.ExpensesList)
            {
                var dp = new DynamicParameters();
                dp.Add("ExpenseType", expenses.ExpenseType, DbType.String);
                dp.Add("Amount", expenses.Amount, DbType.Decimal);
                ExpensesModelView result2 = await Task.FromResult(_dapper.Insert<ExpensesModelView>("[dbo].[InsertExpenses]"
                , dp,
                commandType: CommandType.StoredProcedure));

                viewModel.ExpenseId = result2.Id;
                viewModel.HistoryDescription = "Expense Created With Id " + result2.Id;
                var historyResult = await _sharedRepository.insertHistoryData(viewModel);

            }

            return result1;
        }

        public async Task<int> updateAndEditFormstatus(EmployeeExpenseDetailViewModel model)
        {

            var dynamicParameters = new DynamicParameters();
          
                dynamicParameters.Add("FormId", model.FormId, DbType.Int32);
                dynamicParameters.Add("CurrencySign", model.CurrencySign, DbType.String);
                dynamicParameters.Add("ExpenseType", model.ExpenseType, DbType.String);
                dynamicParameters.Add("Amount", model.Amount, DbType.Int32);
                dynamicParameters.Add("ExpenseId", model.ExpenseId, DbType.Int32);

                var result = await Task.FromResult(_dapper.Update<EmployeeExpenseDetailViewModel>("[dbo].[UpdateAndEditEmployeeStatus]"
                , dynamicParameters, commandType: CommandType.StoredProcedure));

            return 1;
        }

        public async Task<List<EmployeeExpenseDetailViewModel>> getEditAndUpdateStatus(int formId)
       {
            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("FormId", formId, DbType.Int32);
            EmployeeExpenseDetailViewModel viewModel = new EmployeeExpenseDetailViewModel();
            viewModel.ExpenseList = await Task.FromResult(_dapper.GetAll<EmployeeExpenseDetailViewModel>("[dbo].[GetEditAndUpdateStatus]"
              , dynamicParameters,
              commandType: CommandType.StoredProcedure));
            return viewModel.ExpenseList;
        }

    }
}

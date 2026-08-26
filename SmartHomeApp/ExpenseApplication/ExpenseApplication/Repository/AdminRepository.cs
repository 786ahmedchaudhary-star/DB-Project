using Dapper;
using ExpenseApplication.Models;
using ExpenseApplication.Service;
using Microsoft.AspNetCore.Identity;
using System.Data;

namespace ExpenseApplication.Repository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly IDapper _dapper;

        public AdminRepository(IDapper dapper)
        {
            _dapper = dapper;
        }

        
        public async Task<List<AdminListViewModel>> getAdminExpenses(string querySearch)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("Search", 1, DbType.Int32);
            dynamicParameters.Add("SearchString", querySearch, DbType.String);
            AdminListViewModel viewModel = new AdminListViewModel();
            viewModel.adminListViewModel = await Task.FromResult(_dapper.GetAll<AdminListViewModel>("[dbo].[GetHistoryList]"
             , dynamicParameters,
             commandType: CommandType.StoredProcedure));
            return viewModel.adminListViewModel;
        }

        public async Task<List<ExpenseHistoryModelView>> getIndividualExpenses(AdminListViewModel model)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("Search", 0, DbType.Int32);
            dynamicParameters.Add("ExpenseId", model.ExpenseId, DbType.String);
            ExpenseHistoryModelView viewModel = new ExpenseHistoryModelView();
            viewModel.expenseHistoryModelView = await Task.FromResult(_dapper.GetAll<ExpenseHistoryModelView>("[dbo].[GetHistoryList]"
             , dynamicParameters,
             commandType: CommandType.StoredProcedure));
            return viewModel.expenseHistoryModelView;
        }

        public async Task<List<GetAddDeviceListViewModel>> getReportList(string querySearch, string currencySign)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("ReportName",querySearch, DbType.String);
            dynamicParameters.Add("CurrencySign", currencySign, DbType.String);
            List<GetAddDeviceListViewModel> viewModel = new List<GetAddDeviceListViewModel>();
            viewModel = await Task.FromResult(_dapper.GetAll<GetAddDeviceListViewModel>("[dbo].[GetReportLis]"
             , dynamicParameters,
             commandType: CommandType.StoredProcedure));
            return viewModel;
        }


        public async Task<SignUpViewModel> SignUp(string userName, string email, string Password, string Phonenumber, string Name, int role=1)
        {
            var user = new IdentityUser
            {
                UserName = userName,
                Email = email,
                PhoneNumber = Phonenumber
            };

     
            var passwordHasher = new PasswordHasher<IdentityUser>();
            string hashedPassword = passwordHasher.HashPassword(user, Password);

            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@userName", userName, DbType.String);
            dynamicParameters.Add("@Email", email, DbType.String);
            dynamicParameters.Add("@Password", hashedPassword, DbType.String);
            dynamicParameters.Add("Phonenumber", Phonenumber, DbType.String);
            dynamicParameters.Add("Name", Name, DbType.String);
            dynamicParameters.Add("Role", role, DbType.Int64);



            var result3 = await Task.FromResult(_dapper.Insert<SignUpViewModel>("[dbo].[sp_SignUp]"
                       , dynamicParameters,
                       commandType: CommandType.StoredProcedure));
            return result3;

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

        public async Task<deviceListModelView> addDevice(string d_name, string d_type, float base_energy_rate)
 {

            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@d_name", d_name, DbType.String);
            dynamicParameters.Add("@d_type", d_type, DbType.String);
            dynamicParameters.Add("@base_energy_rate", base_energy_rate, DbType.Decimal);
            



            var result3 = await Task.FromResult(_dapper.Insert<deviceListModelView>("[dbo].[sp_AddDeviceAdmin]"
                       , dynamicParameters,
                       commandType: CommandType.StoredProcedure));
            return result3;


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


        public async Task<RoomListModelView> addRoom(string r_name)
        {

            var dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@r_name", r_name, DbType.String);
            



            var result3 = await Task.FromResult(_dapper.Insert<RoomListModelView>("[dbo].[sp_AddRoomAdmin]"
                       , dynamicParameters,
                       commandType: CommandType.StoredProcedure));
            return result3;


        }


        public async Task<List<UserListViewModel>> GetAllUsers()
        {
            var dynamicParameters = new DynamicParameters();

          
            var users = await Task.FromResult(
                _dapper.GetAll<UserListViewModel>(
                    "[dbo].[sp_GetUsersList]",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                )
            );

            return users;
        }


    }
}

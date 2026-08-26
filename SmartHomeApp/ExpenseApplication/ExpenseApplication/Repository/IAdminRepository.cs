using ExpenseApplication.Models;

namespace ExpenseApplication.Repository
{
    public interface IAdminRepository
    {
        
        public Task<List<AdminListViewModel>> getAdminExpenses(string querySearch);

      
        public Task<List<ExpenseHistoryModelView>> getIndividualExpenses(AdminListViewModel model);

        
        public Task<List<GetAddDeviceListViewModel>> getReportList(string querySearch, string currencySign);

        public Task<SignUpViewModel> SignUp(string userName, string Email, string Password, string Phonenumber, string Name, int role);


        public Task<List<deviceListModelView>> getAllDevices();

        public Task<deviceListModelView> addDevice(string d_name, string d_type, float base_energy_rate);

        public Task<List<RoomListModelView>> getAllRooms();

        public Task<RoomListModelView> addRoom(string r_name);


        public Task<List<UserListViewModel>> GetAllUsers();
    }
}

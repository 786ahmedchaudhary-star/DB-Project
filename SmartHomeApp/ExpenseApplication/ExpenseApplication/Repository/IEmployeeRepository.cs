using ExpenseApplication.Models;

namespace ExpenseApplication.Repository
{
    public interface IEmployeeRepository
    {
       
        public Task<List<EmployeeExpenseDetailViewModel>> getAllExpenses(string userId, string querySearch);

      
        public Task<EmployeeExpenseFormModelView> insertEmployeeExpenseForm(string userId,EmployeeExpenseFormModelView expenseFormModelView);

      
        public Task<int> updateAndEditFormstatus(EmployeeExpenseDetailViewModel model);

       
        public Task<List<EmployeeExpenseDetailViewModel>> getEditAndUpdateStatus(int formId);


        
        public Task<List<RoomListModelView>> getAllRooms();

      
        public Task<List<deviceListModelView>> getAllDevices();

       
        public Task<List<RoomDeviceListModelView>> getAllUserDevices(string userid);

        
        public Task<List<GetAddDeviceListViewModel>> GetDeviceList();

        
        public Task<AddDevice> AddDevice( int r_id, int d_id, string u_id);


        
        public Task<AddDevice> RemoveDevice(int r_d_pk, int r_id, int d_id, string u_id);

        
        public Task<DeviceScheduleViewModel> DeviceScheduling(int r_d_pk, DateTime start_time, DateTime end_time);


        
        public Task<List<GetRemoveDeviceListViewModel>> removeDeviceList(string userid);

        
        public Task<AddDevice> ToggleDevice(int r_d_pk, int r_id, int d_id, string u_id);


       





    }
}

namespace ExpenseApplication.Models
{
    public class RoomDeviceListModelView
    {
        public string r_name { get; set; }
        public string d_name { get; set; }

        public int? r_d_pk { get; set; }
        public int? r_id { get; set; }
        public int? d_id { get; set; }
        public string? u_id { get; set; }


        public bool current_status { get; set; }

        public DeviceScheduleViewModel devSchedule= new DeviceScheduleViewModel();


        public List<RoomDeviceListModelView> roomDeviceList = new List<RoomDeviceListModelView>();
   
    }
}

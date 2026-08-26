namespace ExpenseApplication.Models
{
    public class GetAddDeviceListViewModel
    {
        public string r_name { get; set; }

        public string d_name { get; set; }

        public int r_id { get; set; }

        public int d_id { get; set; }

        //public bool IsAdded { get; set; }

        public List<GetAddDeviceListViewModel> GetAddDeviceList = new List<GetAddDeviceListViewModel>();
    }
}

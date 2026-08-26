namespace ExpenseApplication.Models
{
    public class GetRemoveDeviceListViewModel
    {
        public int r_d_pk {  get; set; }
        public int r_id { get; set; }
        public int d_id { get; set; }
        public string r_name { get; set; }
        public string d_name { get; set; }
        public bool current_status { get; set; }

        public List<GetRemoveDeviceListViewModel> getRemoveDeviceList = new List<GetRemoveDeviceListViewModel>();

    }
}

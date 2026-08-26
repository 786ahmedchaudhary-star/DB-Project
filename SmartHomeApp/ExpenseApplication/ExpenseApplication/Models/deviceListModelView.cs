namespace ExpenseApplication.Models
{
    public class deviceListModelView
    {
        public int d_id { get; set; }
        public string d_name { get; set; }

        public string d_type { get; set; }

        public float base_energy_rate { get; set; }

        public List<deviceListModelView> deviceLists = new List<deviceListModelView>();

    }
}

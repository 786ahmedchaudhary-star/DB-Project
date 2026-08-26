namespace ExpenseApplication.Models
{
    public class RoomListModelView
    {
        public int r_id { get; set; }
        public string r_name { get; set; }


        public List<RoomListModelView> accountantLists = new List<RoomListModelView>();

    }
}

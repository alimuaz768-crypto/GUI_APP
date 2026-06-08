namespace HotelManagement
{
    public class Room
    {
        private int roomID;
        private int roomNumber;
        private string roomType;

        public Room(int roomID, int roomNumber, string roomType)
        {
            this.roomID     = roomID;
            this.roomNumber = roomNumber;
            this.roomType   = roomType;
        }

        public int    getRoomID()     => roomID;
        public int    getRoomNumber() => roomNumber;
        public string getRoomType()   => roomType;
    }
}

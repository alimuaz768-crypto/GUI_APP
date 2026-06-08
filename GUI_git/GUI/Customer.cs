namespace HotelManagement
{
    public class Customer
    {
        private string name;
        private string email;
        private string password;
        private string paymentStatus;
        private int roomNumber;
        private int customerID;

        public Customer(string name, string email, string password)
        {
            this.name = name;
            this.email = email;
            this.password = password;
            this.paymentStatus = "unpaid";
            this.roomNumber = 0;
        }

        public string getName()        => name;
        public string getEmail()       => email;
        public string getPassword()    => password;
        public string getPaymentStatus() => paymentStatus;
        public int    getRoomNumber()  => roomNumber;
        public int    getCustomerID()  => customerID;

        public void setName(string name)               => this.name = name;
        public void setPassword(string password)       => this.password = password;
        public void setPaymentStatus(string status)    => this.paymentStatus = status;
        public void setRoomNumber(int room)            => this.roomNumber = room;
        public void setCustomerID(int id)              => this.customerID = id;
    }
}

namespace HotelManagement
{
    public class Booking
    {
        private int bookingID;
        private int customerID;
        private int roomID;
        private string paymentStatus;

        public Booking(int bookingID, int customerID, int roomID, string paymentStatus)
        {
            this.bookingID     = bookingID;
            this.customerID    = customerID;
            this.roomID        = roomID;
            this.paymentStatus = paymentStatus;
        }

        public int    getBookingID()     => bookingID;
        public int    getCustomerID()    => customerID;
        public int    getRoomID()        => roomID;
        public string getPaymentStatus() => paymentStatus;
    }
}

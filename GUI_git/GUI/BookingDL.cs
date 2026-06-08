using System;
using MySql.Data.MySqlClient;

namespace HotelManagement
{
    public class BookingDL
    {
        public static bool createBooking(int customerID, int roomID)
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();

            // Check if customer already has a booking
            MySqlCommand checkCmd1 = new MySqlCommand("SELECT COUNT(*) FROM Bookings WHERE CustomerID=@cid", con);
            checkCmd1.Parameters.AddWithValue("@cid", customerID);
            if (Convert.ToInt32(checkCmd1.ExecuteScalar()) > 0) { con.Close(); return false; }

            // Check if room is available
            MySqlCommand checkCmd2 = new MySqlCommand("SELECT IsAvailable FROM Rooms WHERE RoomID=@rid", con);
            checkCmd2.Parameters.AddWithValue("@rid", roomID);
            object result = checkCmd2.ExecuteScalar();
            if (result == null || Convert.ToBoolean(result) == false) { con.Close(); return false; }

            // Insert booking
            MySqlCommand insertCmd = new MySqlCommand("INSERT INTO Bookings (CustomerID,RoomID,PaymentStatus) VALUES (@cid,@rid,'unpaid')", con);
            insertCmd.Parameters.AddWithValue("@cid", customerID);
            insertCmd.Parameters.AddWithValue("@rid", roomID);
            insertCmd.ExecuteNonQuery();

            // Mark room unavailable
            MySqlCommand updateCmd = new MySqlCommand("UPDATE Rooms SET IsAvailable=FALSE WHERE RoomID=@rid", con);
            updateCmd.Parameters.AddWithValue("@rid", roomID);
            updateCmd.ExecuteNonQuery();

            con.Close();
            return true;
        }

        public static MySqlDataReader getBookings()
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT BookingID, CustomerID, RoomID, PaymentStatus FROM Bookings", con);
            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }
    }
}

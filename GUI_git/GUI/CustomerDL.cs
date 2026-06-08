using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace HotelManagement
{
    public class CustomerDL
    {
        private static string adminUser     = "admin";
        private static string adminPassword = "admin123";

        public static bool adminLogin(string username, string password)
        {
            return username == adminUser && password == adminPassword;
        }

        public static bool signup(Customer c)
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();

            string check = "SELECT COUNT(*) FROM Customers WHERE Email=@e";
            MySqlCommand checkCmd = new MySqlCommand(check, con);
            checkCmd.Parameters.AddWithValue("@e", c.getEmail());

            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
            {
                con.Close();
                return false;
            }

            string query = "INSERT INTO Customers (Name,Email,Password,PaymentStatus,RoomNumber) VALUES (@n,@e,@p,@pay,@r)";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@n",   c.getName());
            cmd.Parameters.AddWithValue("@e",   c.getEmail());
            cmd.Parameters.AddWithValue("@p",   c.getPassword());
            cmd.Parameters.AddWithValue("@pay", c.getPaymentStatus());
            cmd.Parameters.AddWithValue("@r",   c.getRoomNumber());
            cmd.ExecuteNonQuery();
            con.Close();
            return true;
        }

        public static Customer login(string email, string password)
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();

            string query = "SELECT * FROM Customers WHERE Email=@e AND Password=@p";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@p", password);

            MySqlDataReader r = cmd.ExecuteReader();
            if (r.Read())
            {
                Customer c = new Customer(r["Name"].ToString(), r["Email"].ToString(), r["Password"].ToString());
                c.setCustomerID(Convert.ToInt32(r["CustomerID"]));
                c.setPaymentStatus(r["PaymentStatus"].ToString());
                c.setRoomNumber(Convert.ToInt32(r["RoomNumber"]));
                con.Close();
                return c;
            }
            con.Close();
            return null;
        }

        public static List<Customer> getAllCustomers()
        {
            List<Customer> list = new List<Customer>();
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM Customers", con);
            MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                Customer c = new Customer(r["Name"].ToString(), r["Email"].ToString(), r["Password"].ToString());
                c.setCustomerID(Convert.ToInt32(r["CustomerID"]));
                c.setPaymentStatus(r["PaymentStatus"].ToString());
                c.setRoomNumber(Convert.ToInt32(r["RoomNumber"]));
                list.Add(c);
            }
            con.Close();
            return list;
        }

        public static List<Customer> getCustomersWithoutBooking()
        {
            List<Customer> list = new List<Customer>();
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();

            string query = "SELECT * FROM Customers c WHERE NOT EXISTS (SELECT 1 FROM Bookings b WHERE b.CustomerID = c.CustomerID)";
            MySqlCommand cmd = new MySqlCommand(query, con);
            MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                Customer c = new Customer(r["Name"].ToString(), r["Email"].ToString(), r["Password"].ToString());
                c.setCustomerID(Convert.ToInt32(r["CustomerID"]));
                list.Add(c);
            }
            con.Close();
            return list;
        }

        public static bool assignRoom(int id, int room)
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("UPDATE Customers SET RoomNumber=@r WHERE CustomerID=@id", con);
            cmd.Parameters.AddWithValue("@r",  room);
            cmd.Parameters.AddWithValue("@id", id);
            int res = cmd.ExecuteNonQuery();
            con.Close();
            return res > 0;
        }

        public static bool approvePayment(int id)
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("UPDATE Customers SET PaymentStatus='paid' WHERE CustomerID=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            int res = cmd.ExecuteNonQuery();
            con.Close();
            return res > 0;
        }

        public static bool deleteCustomer(int id)
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("DELETE FROM Customers WHERE CustomerID=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            int res = cmd.ExecuteNonQuery();
            con.Close();
            return res > 0;
        }

        public static bool updateCustomerProfile(int id, string name, string password)
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("UPDATE Customers SET Name=@n, Password=@p WHERE CustomerID=@id", con);
            cmd.Parameters.AddWithValue("@n",  name);
            cmd.Parameters.AddWithValue("@p",  password);
            cmd.Parameters.AddWithValue("@id", id);
            int res = cmd.ExecuteNonQuery();
            con.Close();
            return res > 0;
        }

        public static bool requestPayment(int id)
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("UPDATE Customers SET PaymentStatus='pending' WHERE CustomerID=@id AND PaymentStatus='unpaid'", con);
            cmd.Parameters.AddWithValue("@id", id);
            int res = cmd.ExecuteNonQuery();
            con.Close();
            return res > 0;
        }

        public static bool checkout(int customerID)
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("UPDATE Customers SET RoomNumber=0, PaymentStatus='unpaid' WHERE CustomerID=@id", con);
            cmd.Parameters.AddWithValue("@id", customerID);
            int res = cmd.ExecuteNonQuery();
            con.Close();
            return res > 0;
        }

        public static bool toggleDiscount()
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("UPDATE Settings SET DiscountActive = NOT DiscountActive WHERE SettingID=1", con);
            cmd.ExecuteNonQuery();
            con.Close();
            return true;
        }

        public static bool getDiscountStatus()
        {
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();
            MySqlCommand cmd = new MySqlCommand("SELECT DiscountActive FROM Settings WHERE SettingID=1", con);
            bool result = Convert.ToBoolean(cmd.ExecuteScalar());
            con.Close();
            return result;
        }
    }
}

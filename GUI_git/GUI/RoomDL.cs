using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace HotelManagement
{
    public class RoomDL
    {
        public static List<Room> getAvailableRooms()
        {
            List<Room> rooms = new List<Room>();
            MySqlConnection con = new MySqlConnection(DB.connectionString);
            con.Open();

            MySqlCommand cmd = new MySqlCommand("SELECT * FROM Rooms WHERE IsAvailable=TRUE", con);
            MySqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                rooms.Add(new Room(
                    Convert.ToInt32(r["RoomID"]),
                    Convert.ToInt32(r["RoomNumber"]),
                    r["RoomType"].ToString()
                ));
            }
            con.Close();
            return rooms;
        }
    }
}

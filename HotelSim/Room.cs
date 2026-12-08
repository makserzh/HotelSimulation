using Hotel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    public class Room
    {
        public int Id { get; }
        public RoomTypes Type { get; }
        public double PricePerDay { get; }
        public List<Reservation> Reservations { get; } = new List<Reservation>();
        public Room(int id, RoomTypes type, double pricePerDay)
        {
            Id = id;
            Type = type;
            PricePerDay = pricePerDay;
        }

        // Свободен ли номер ана интервал (from -> to)
        public bool IsFree(int from, int to)
        {
            foreach (var r in Reservations)
            {
                if (from < r.EndHour && r.StartHour < to) return false;
            }
            return true;
        }

        // Информация, кто проживает в номере в этот час
        public Reservation GetCurrent(int hour)
        {
            foreach (var r in Reservations)
            {
                if (r.StartHour <= hour && hour < r.EndHour) return r;
            }
            return null;
        }

        public bool FreeRooms(int hour)
        {
            return GetCurrent(hour) != null;
        }
    }
}

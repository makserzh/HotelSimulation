using Hotel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    // Счёт, который будет выписываться при выезде
    public class Bill
    {
        public int RoomId { get; }
        public RoomTypes ActualType { get; }
        public int Days { get; }
        public double PricePerDay { get; }
        public int CheckOutHour { get; }
        public double Total => Days * PricePerDay;

        public Bill(Reservation r, int checkOutHour)
        {
            RoomId = r.RoomId;
            ActualType = r.ActualType;
            Days = r.Days;
            PricePerDay = r.PricePerDay;
            CheckOutHour = checkOutHour;
        }

        public override string ToString()
        {
            return $"Счёт: номер {RoomId} ({ActualType.Title()}), {Days} сут. X {PricePerDay:F1} " +
                $"={Total:F1} руб. (выезд {TimeUtil.Format(CheckOutHour)})";
        }
    }
}

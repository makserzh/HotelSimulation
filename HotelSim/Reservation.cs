using Hotel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    public class Reservation
    {
        public int RoomId { get; set; }
        // В каком номере живут
        public RoomTypes ActualType { get; set; }
        // Какой номер заказывали
        public RoomTypes RequestedType { get; set; }
        // Время начала аренды
        public int StartHour { get; set; }
        // Время  окончания аренды
        public int EndHour { get; set; }
        // Цена за сутки
        public double PricePerDay { get; set; }
        // false = только бронь, true = уже живут
        public bool CheckRoom { get; set; }
        public int Days => (EndHour - StartHour) / 24;
        public double Total => Days * PricePerDay;
        // В будущем - сообщение подтверждения брони, сейчас просто для вывода информации
        public override string ToString()
        {
            string text =
                $"Номер {RoomId} ({ActualType.Title()}) {Days} сут. " +
                $"{PricePerDay:F1} руб/сутки, с {TimeUtil.Format(StartHour)} " +
                $"по {TimeUtil.Format(EndHour)}";
            if (ActualType != RequestedType) text += $" [заказывали {RequestedType.Title()}]";
            return text;
        }
    }
}

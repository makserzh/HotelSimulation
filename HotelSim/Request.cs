using Hotel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    public class Request
    {
        public int Id { get; set; }
        public RequestTypes type { get; set; }
        public RoomTypes RequestedType { get; set; }
        // На сколько суток бронь
        public int Days { get; set; }
        // Время, когда пришла заявка
        public int CreatedHour { get; set; }
        // Время начала проживания
        public int StartHour { get; set; }
        public override string ToString()
        {
            string req = type == RequestTypes.Booking ? "Бронь" : "заселение";
            return $"Заявка #{Id} ({type}): {RequestedType.Title()}, {Days} сут. " +
                    $"время заселения: {TimeUtil.Format(StartHour)}";
        }
    }

    public enum RequestTypes
    {
        // Бронирование на будущий срок
        Booking,
        // Заселение прямо сейчас
        LiveNow
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    public class ExactTypeStrategy : IRoomSelectionStrategy
    {
        public string Name => "Точное соответствие типу";

        public Room FindRoom(Hotel hotel, Request request)
        {
            // Ищем номер только того типа, который просит клиент
            foreach (var room in hotel.Rooms)
            {
                if (room.Type == request.RequestedType &&
                    room.IsFree(request.StartHour, request.StartHour + request.Days * 24))
                {
                    return room;
                }
            }
            return null;
        }
    }
}

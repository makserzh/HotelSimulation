using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    public class RequestGenerator
    {
        private readonly Random _random;
        private readonly SimulationParams _params;
        private int _requestIdCounter = 1;

        public RequestGenerator(SimulationParams p)
        {
            _random = new Random();
            _params = p;
        }

        // Случайный интервал между заявками (диапазон задаётся в параметрах)
        public int NextInterval()
        {
            return _random.Next(_params.MinIntervalHours, _params.MaxIntervalHours + 1);
        }

        // Генерирует новую заявку
        public Request Next(int currentHour)
        {
            // 50 на 50: бронь или заселение
            RequestTypes type = _random.Next(0, 2) == 0 ? RequestTypes.Booking : RequestTypes.LiveNow;

            // Случайный тип номера
            Array roomTypes = Enum.GetValues(typeof(RoomTypes));
            RoomTypes requestedType = (RoomTypes)roomTypes.GetValue(_random.Next(roomTypes.Length));

            // Срок проживания (диапазон задаётся в параметрах)
            int days = _random.Next(_params.MinStayDays, _params.MaxStayDays + 1);

            // Время начала
            int startHour;
            if (type == RequestTypes.LiveNow)
            {
                startHour = currentHour; // Заселение прямо сейчас
            }
            else
            {
                // Бронь на будущее: от текущего часа + 2 часа до + MaxBookingAheadDays суток
                startHour = currentHour + _random.Next(2, _params.MaxBookingAheadDays * 24);
            }

            return new Request
            {
                Id = _requestIdCounter++,
                type = type,
                RequestedType = requestedType,
                Days = days,
                CreatedHour = currentHour,
                StartHour = startHour
            };
        }
    }
}

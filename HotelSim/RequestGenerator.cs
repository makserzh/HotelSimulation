using Hotel;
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
        private int _requestIdCounter = 1;
        public RequestGenerator(int seed)
        {
            _random = new Random(seed);
        }
        // Генерирует случайный интервал между заявками (от 1 до 5 часов)
        public int NextInterval()
        {
            return _random.Next(1, 6);
        }

        // Генерирует новую заявку
        public Request Next(int currentHour)
        {
            // 50 на 50: бронь или заселение
            RequestTypes type = _random.Next(0, 2) == 0 ? RequestTypes.Booking : RequestTypes.LiveNow;

            // Случайный тип номера
            Array roomTypes = Enum.GetValues(typeof(RoomTypes));
            RoomTypes requestedType = (RoomTypes)roomTypes.GetValue(_random.Next(roomTypes.Length));

            // Срок проживания от 1 до 5 дней (в задании не указан точный диапазон, возьмем реалистичный)
            int days = _random.Next(1, 6);

            // Время начала
            int startHour;
            if (type == RequestTypes.LiveNow)
            {
                startHour = currentHour; // Заселение прямо сейчас
            }
            else
            {
                // Бронь на будущее: от текущего часа + 2 часа до + 5 дней
                startHour = currentHour + _random.Next(2, 120);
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

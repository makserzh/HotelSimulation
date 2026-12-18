using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    public class Hotel
    {
        public List<Room> Rooms { get; } = new List<Room>();
        private readonly IRoomSelectionStrategy _strategy;

        public Hotel(IRoomSelectionStrategy strategy)
        {
            _strategy = strategy;
        }

        // Добавление номера в фонд
        public void AddRoom(Room room)
        {
            Rooms.Add(room);
        }

        // Обработка заявки (поиск номера + расчет цены)
        public Reservation ProcessRequest(Request request)
        {
            var room = _strategy.FindRoom(this, request);

            if (room == null)
                return null; // Отказ

            double pricePerDay = CalculatePrice(room, request);

            var reservation = new Reservation
            {
                RoomId = room.Id,
                ActualType = room.Type,
                RequestedType = request.RequestedType,
                StartHour = request.StartHour,
                EndHour = request.StartHour + (request.Days * 24),
                PricePerDay = pricePerDay,
                CheckRoom = false
            };

            room.Reservations.Add(reservation);
            return reservation;
        }

        // Доля стоимости, которую платит гость, если его поселили в номер класса выше (по ТЗ - 70%)
        private const double UpgradeFactor = 0.7;

        // Логика расчета цены за сутки
        private double CalculatePrice(Room room, Request request)
        {
            // Поселили в номер того класса, который просили - полная цена
            if (room.Type == request.RequestedType)
                return room.PricePerDay;

            // Поселили в номер класса выше - 70% его стоимости
            // (например, один человек в двухместном номере вместо одноместного)
            return room.PricePerDay * UpgradeFactor;
        }

        // Заселение тех, у кого наступило время
        public void CheckInArrived(int currentHour, ILogger logger)
        {
            foreach (var room in Rooms)
            {
                foreach (var res in room.Reservations)
                {
                    if (!res.CheckRoom && res.StartHour <= currentHour && currentHour < res.EndHour)
                    {
                        res.CheckRoom = true;
                        logger.Log($"[ЗАСЕЛЕНИЕ] Номер {room.Id} ({room.Type.Title()}) заселен по брони. Время: {TimeUtil.Format(currentHour)}");
                    }
                }
            }
        }

        // Выселение и выписка счета
        public void CheckOut(int currentHour, ILogger logger, Statistics stats)
        {
            foreach (var room in Rooms)
            {
                // Ищем тех, кто выселяется
                var expired = room.Reservations.Where(r => r.CheckRoom && r.EndHour <= currentHour).ToList();

                foreach (var res in expired)
                {
                    var bill = new Bill(res, currentHour);
                    logger.Log($"[ВЫСЕЛЕНИЕ] {bill.ToString()}");
                    stats.AddBill(bill);
                    room.Reservations.Remove(res); // Освобождаем номер
                }
            }
        }
    }
}

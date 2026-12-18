using System;
using System.Collections.Generic;

namespace HotelSim
{
    public class Statistics
    {
        public int TotalRequests { get; private set; }
        public int AcceptedRequests { get; private set; }
        public int RejectedRequests { get; private set; }
        public double TotalRevenue { get; private set; }
        public int TotalBills { get; private set; }

        // Для расчета загрузки
        public int TotalOccupiedHours { get; private set; }
        public int TotalPossibleHours { get; private set; }

        // Загрузка по категориям: сколько часов номера были заняты / сколько могли быть заняты
        private readonly Dictionary<RoomTypes, int> _occupiedByType = new Dictionary<RoomTypes, int>();
        private readonly Dictionary<RoomTypes, int> _possibleByType = new Dictionary<RoomTypes, int>();

        public void AddRequest() => TotalRequests++;
        public void AddAccepted() => AcceptedRequests++;
        public void AddRejected() => RejectedRequests++;

        public void AddBill(Bill bill)
        {
            TotalBills++;
            TotalRevenue += bill.Total;
        }

        // Учёт одного номера за один шаг моделирования
        public void AddRoomHours(RoomTypes type, bool occupied, int hours)
        {
            if (!_possibleByType.ContainsKey(type))
            {
                _possibleByType[type] = 0;
                _occupiedByType[type] = 0;
            }

            _possibleByType[type] += hours;
            TotalPossibleHours += hours;

            if (occupied)
            {
                _occupiedByType[type] += hours;
                TotalOccupiedHours += hours;
            }
        }

        // Загрузка категории в процентах
        public double GetLoad(RoomTypes type)
        {
            if (!_possibleByType.ContainsKey(type) || _possibleByType[type] == 0) return 0;
            return _occupiedByType[type] * 100.0 / _possibleByType[type];
        }

        // Загрузка гостиницы в целом в процентах
        public double TotalLoad
        {
            get
            {
                if (TotalPossibleHours == 0) return 0;
                return TotalOccupiedHours * 100.0 / TotalPossibleHours;
            }
        }

        public void Print(ILogger logger)
        {
            logger.Log("\n================ СТАТИСТИКА ================");
            logger.Log($"Всего заявок: {TotalRequests}");
            logger.Log($"Принято (успешно): {AcceptedRequests}");
            logger.Log($"Отклонено: {RejectedRequests}");
            logger.Log($"Выписано счетов: {TotalBills}");
            logger.Log($"Общая выручка: {TotalRevenue:F2} руб.");
            logger.Log($"Средняя загрузка гостиницы: {TotalLoad:F2}%");
            logger.Log("Загрузка по категориям:");
            foreach (RoomTypes t in Enum.GetValues(typeof(RoomTypes)))
            {
                logger.Log($"  {t.Title()}: {GetLoad(t):F1}%");
            }
            logger.Log("============================================\n");
        }
    }
}

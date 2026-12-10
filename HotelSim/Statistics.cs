using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public void AddRequest() => TotalRequests++;
        public void AddAccepted() => AcceptedRequests++;
        public void AddRejected() => RejectedRequests++;

        public void AddBill(Bill bill)
        {
            TotalBills++;
            TotalRevenue += bill.Total;
        }

        public void AddOccupied(int count, int hours)
        {
            TotalOccupiedHours += count * hours;
        }

        public void Print(ILogger logger)
        {
            logger.Log("\n================ СТАТИСТИКА ================");
            logger.Log($"Всего заявок: {TotalRequests}");
            logger.Log($"Принято (успешно): {AcceptedRequests}");
            logger.Log($"Отклонено: {RejectedRequests}");
            logger.Log($"Выписано счетов: {TotalBills}");
            logger.Log($"Общая выручка: {TotalRevenue:F2} руб.");

            if (TotalPossibleHours > 0)
            {
                double load = (double)TotalOccupiedHours / TotalPossibleHours * 100;
                logger.Log($"Средняя загрузка гостиницы: {load:F2}%");
            }
            logger.Log("============================================\n");
        }
    }
}

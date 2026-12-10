using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSim
{
    public class Simulation
    {
        private readonly Hotel _hotel;
        private readonly RequestGenerator _generator;
        private readonly Statistics _stats;
        private readonly ILogger _logger;
        private readonly SimulationParams _params;

        public Simulation(Hotel hotel, RequestGenerator generator, Statistics stats, ILogger logger, SimulationParams p)
        {
            _hotel = hotel;
            _generator = generator;
            _stats = stats;
            _logger = logger;
            _params = p;
        }

        public void Run()
        {
            _logger.Log($"Запуск симуляции на {_params.Days} дней (шаг: {_params.StepHours} ч.).");
            _logger.Log($"Стратегия: {_params.StrategyName}\n");

            int currentHour = 0;
            int maxHour = _params.Days * 24;
            int nextRequestTime = 0;

            while (currentHour < maxHour)
            {
                // 1. Генерируем заявки, если пришло время
                if (currentHour >= nextRequestTime)
                {
                    var req = _generator.Next(currentHour);
                    _stats.AddRequest();

                    var res = _hotel.ProcessRequest(req);

                    if (res != null)
                    {
                        _stats.AddAccepted();
                        // Логируем успешную бронь (для отладки, чтобы не засорять консоль, можно закомментировать)
                        // _logger.Log($"[БРОНЬ] {req} -> Номер {res.RoomId} ({res.ActualType.Title()})");
                    }
                    else
                    {
                        _stats.AddRejected();
                        // _logger.Log($"[ОТКАЗ] {req}");
                    }

                    nextRequestTime += _generator.NextInterval();
                }

                // 2. Проверяем заселения
                _hotel.CheckInArrived(currentHour, _logger);

                // 3. Проверяем выселения
                _hotel.CheckOut(currentHour, _logger, _stats);

                // 4. Собираем статистику по загрузке (раз в сутки для оптимизации)
                if (currentHour % 24 == 0 && currentHour > 0)
                {
                    int occupiedNow = 0;
                    foreach (var room in _hotel.Rooms)
                    {
                        if (room.GetCurrent(currentHour) != null) occupiedNow++;
                    }
                    // Добавляем в статистику: сколько номеров занято * 24 часа
                    _stats.AddOccupied(occupiedNow, 24);
                }

                currentHour += _params.StepHours;
            }

            // Добавляем общее количество возможных часов для расчета загрузки
            // (Кол-во номеров * дни * 24)
            // В Statistics мы это не передаем, но можем вычислить здесь или добавить метод.
            // Упростим: просто выведем общую статистику.
            _stats.Print(_logger);
        }
    }



    public class SimulationParams
    {
        public int K { get; set; } = 20; // Кол-во номеров (20-30)
        public int Days { get; set; } = 15; // Период моделирования (12-30)
        public int StepHours { get; set; } = 1; // Шаг (несколько часов)
        public string StrategyName { get; set; } = "Upgrade";
    }
}

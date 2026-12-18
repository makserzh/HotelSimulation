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

        private int _currentHour = 0;
        private int _nextRequestTime = 0;
        private readonly int _maxHour;

        public Simulation(Hotel hotel, RequestGenerator generator, Statistics stats, ILogger logger, SimulationParams p)
        {
            _hotel = hotel;
            _generator = generator;
            _stats = stats;
            _logger = logger;
            _params = p;
            _maxHour = p.Days * 24;
        }

        // Текущий час модели, последний час и признак "моделирование закончено"
        public int CurrentHour => _currentHour;
        public int MaxHour => _maxHour;
        public bool IsFinished => _currentHour >= _maxHour;

        // Запуск целиком (для консоли и тестов)
        public void Run()
        {
            Start();
            while (!IsFinished)
            {
                Step();
            }
            Finish();
        }

        // Приветствие в журнал
        public void Start()
        {
            _logger.Log($"Запуск симуляции на {_params.Days} дней (шаг: {_params.StepHours} ч.).\n");
        }

        // Один шаг моделирования (окно вызывает его по таймеру)
        public void Step()
        {
            // 1. Генерируем заявки, если пришло время.
            // while, а не if: при шаге в несколько часов за один шаг может прийти несколько заявок
            while (_currentHour >= _nextRequestTime)
            {
                var req = _generator.Next(_currentHour);
                _stats.AddRequest();

                var res = _hotel.ProcessRequest(req);

                if (res != null)
                {
                    _stats.AddAccepted();
                    _logger.Log($"[ЗАЯВКА ПРИНЯТА] {req} -> номер {res.RoomId} ({res.ActualType.Title()})");
                }
                else
                {
                    _stats.AddRejected();
                    _logger.Log($"[ОТКАЗ] {req}");
                }

                _nextRequestTime += _generator.NextInterval();
            }

            // 2. Проверяем заселения
            _hotel.CheckInArrived(_currentHour, _logger);

            // 3. Проверяем выселения
            _hotel.CheckOut(_currentHour, _logger, _stats);

            // 4. Статистика загрузки: каждый номер, на каждом шаге
            foreach (var room in _hotel.Rooms)
            {
                bool occupied = room.GetCurrent(_currentHour) != null;
                _stats.AddRoomHours(room.Type, occupied, _params.StepHours);
            }

            _currentHour += _params.StepHours;
        }

        // Итоги в журнал
        public void Finish()
        {
            _stats.Print(_logger);
        }
    }

    public class SimulationParams
    {
        public int K { get; set; } = 20; // Кол-во номеров (20-30)
        public int Days { get; set; } = 15; // Период моделирования (12-30)
        public int StepHours { get; set; } = 3; // Шаг (несколько часов)

        // Характеристики случайных величин (ТЗ: "следует включить в параметры")
        public int MinIntervalHours { get; set; } = 1;  // интервал между заявками, часов: от
        public int MaxIntervalHours { get; set; } = 5;  // ... до
        public int MinStayDays { get; set; } = 1;       // срок проживания, суток: от
        public int MaxStayDays { get; set; } = 5;       // ... до
        public int MaxBookingAheadDays { get; set; } = 5; // на сколько суток вперёд можно бронировать
    }
}

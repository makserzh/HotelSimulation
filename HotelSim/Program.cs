using Hotel;
using System;
using System.Collections.Generic;

namespace HotelSim
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1. Настройка параметров
            var simParams = new SimulationParams
            {
                K = 25, // Например, 25 номеров
                Days = 15,
                StepHours = 1,
                StrategyName = "Upgrade"
            };

            // 2. Создание логгера
            ILogger logger = new ConsoleLogger();

            // 3. Выбор стратегии
            IRoomSelectionStrategy strategy = new UpgradeStrategy(); // Или new ExactTypeStrategy()

            // 4. Инициализация гостиницы
            var hotel = new Hotel(strategy);
            InitRooms(hotel, simParams.K);

            // 5. Генератор заявок (Seed = 42, чтобы результаты были воспроизводимы)
            var generator = new RequestGenerator(42);

            // 6. Статистика
            var stats = new Statistics();

            // 7. Запуск симуляции
            var simulation = new Simulation(hotel, generator, stats, logger, simParams);
            simulation.Run();

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        // Вспомогательный метод для заполнения гостиницы номерами
        private static void InitRooms(Hotel hotel, int count)
        {
            // Распределение номеров (примерное)
            // 30% - Одноместные (Single)
            // 30% - Двухместные (Double)
            // 20% - Люкс (Lux)
            // 15% - Двухместный Люкс (DoubleLux)
            // 5% - Президентский (President)

            int singleCount = (int)(count * 0.3);
            int doubleCount = (int)(count * 0.3);
            int luxCount = (int)(count * 0.2);
            int doubleLuxCount = (int)(count * 0.15);
            int presidentCount = count - singleCount - doubleCount - luxCount - doubleLuxCount;

            int id = 1;
            for (int i = 0; i < singleCount; i++) hotel.AddRoom(new Room(id++, RoomTypes.Single, 100));
            for (int i = 0; i < doubleCount; i++) hotel.AddRoom(new Room(id++, RoomTypes.Double, 150));
            for (int i = 0; i < luxCount; i++) hotel.AddRoom(new Room(id++, RoomTypes.Lux, 200));
            for (int i = 0; i < doubleLuxCount; i++) hotel.AddRoom(new Room(id++, RoomTypes.DoubleLux, 250));
            for (int i = 0; i < presidentCount; i++) hotel.AddRoom(new Room(id++, RoomTypes.President, 500));
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;


namespace Firewatch
{
    class Program
    {
        // Вместо обобщённой лямбды C++ пишем обобщённый метод
        static void PrintCollection<T>(string title, IEnumerable<T> items)
        {
            Console.Write($"  {title}: ");
            foreach (var item in items)
            {
                Console.Write($"{item} | ");
            }
            Console.WriteLine();
        }


        static void Main()
        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("========== ЛР 7. Контейнеры, алгоритмы и лямбда-функции (C#) ==========\n");
            var drone = new Quadcopter("DRN-001", 80, 100, "BAT-001");
            //Quadcopter: массив ModeDrain, List<BaseSensor>, методы List/LINQ
            Console.WriteLine("\n===== 1. Коллекции и LINQ в Quadcopter =====");
            Console.WriteLine($"  Расход заряда в режиме Standard : {drone.CurrentDrain}%");
            drone.AddSensor(new TempSensor("TS-001", drone, 48.0));
            drone.AddSensor(new SmokeSensor("SS-001", drone, 0.75));
            drone.AddSensor(new FlameSensor("FS-001", drone, 85));
            var wornTemp = new TempSensor("TS-OLD", drone, 30.0);
            wornTemp.Break();
            drone.AddSensor(wornTemp);
            Console.WriteLine("  Датчики на борту до обслуживания:");
            drone.PrintSensors();
            Console.WriteLine($"  Есть неисправные датчики (Any): {drone.HasBrokenSensors()}");
            if (drone.FindSensor("SS-001") is { } found)
            {
                Console.WriteLine($"  Найден датчик (Find): {found.Serial} ({found.GetTypeName()})");
            }
            if (drone.GetWeakestSensor() is { } weakest)
            {
                Console.WriteLine($"  Минимальный ресурс (MinBy): {weakest.Serial} ({weakest.Durability})");
            }
            drone.SortSensorsByDurability();
            Console.WriteLine("  После сортировки по ресурсу (List.Sort):");
            drone.PrintSensors();
            int removedCount = drone.RemoveWornSensors(5);
            Console.WriteLine($"  Снято изношенных/сломанных датчиков (RemoveAll + this): {removedCount}");
            drone.PrintSensors();

            // FlightTask: List<PatrolPoint>, LinkedList<string>, ReadOnlySpan, LINQ
            Console.WriteLine("\n===== 2. Маршрут, очередь (LinkedList), Span и LINQ в FlightTask =====");
            var task = new FlightTask("ZONE-NORTH", drone, new SirenAlert());
            task.AddPatrolPoint(new PatrolPoint("Сектор-А", new RouteDistance(1, 500), 25, true));
            task.AddPatrolPoint(new PatrolPoint("Сектор-Б", new RouteDistance(3, 200), 85, false));
            task.AddPatrolPoint(new PatrolPoint("Сектор-В", new RouteDistance(2, 0), 70, false));
            task.AddPatrolPoint(new PatrolPoint("Сектор-Г", new RouteDistance(1, 100), 15, true));
            if (task.GetLongestSegment() is { } longest)
            {
                Console.WriteLine($"  Самый длинный участок (MaxBy): {longest.Sector} ({longest.Distance})");
            }
            var critical = task.GetCriticalPoints(60);
            Console.WriteLine($"  Критических точек с опасностью >= 60 (Where+ToList): {critical.Count}");
            var routeArchive = task.Route.ToList();
            Console.WriteLine($"  Архивная копия маршрута (ToList): {routeArchive.Count} точек");
            task.PrintDangerousSectors(60);
            var segments = task.Route.Select(p => p.Distance).ToList();
            ReadOnlySpan<RouteDistance> span = CollectionsMarshal.AsSpan(segments);
            Console.WriteLine($"  Общая дистанция маршрута (ReadOnlySpan):      {RouteDistance.TotalDistance(span)}");
            Console.WriteLine($"  Первые 2 участка маршрута (span[..2]):        {RouteDistance.TotalDistance(span[..2])}");
            task.EnqueueSector("Сектор-А");
            task.EnqueueSector("Сектор-Б");
            task.EnqueueSector("Сектор-В");
            task.CancelSector("Сектор-Б"); // удаление из середины двусвязного списка

            //Func<RouteDistance, int> в FlightTask
            Console.WriteLine("\n===== 3. Поле Func<RouteDistance, int> в FlightTask =====");
            Console.WriteLine($"  Оценка заряда (базовая формула): {task.EstimateRouteEnergy()}%");
            task.SetEnergyFormula(d => (int)(d.Meters / 250));
            Console.WriteLine($"  Оценка заряда (формула при шторме): {task.EstimateRouteEnergy()}%");
            var energies = task.CalculatePointEnergies();

            //SortedDictionary, захват переменной и обобщённый метод PrintCollection<T>
            Console.WriteLine("\n===== 4. SortedDictionary, захват переменной и обобщённый метод =====");
            var fleetMileage = new SortedDictionary<string, RouteDistance>
            {
                ["DRN-002"] = new RouteDistance(14, 400),
                ["DRN-001"] = RouteDistance.TotalDistance(span)
            };
            fleetMileage["DRN-003"] = new RouteDistance(5, 100);
            Console.WriteLine("  Налёт парка дронов (SortedDictionary):");
            foreach (var (code, dist) in fleetMileage)
            {
                Console.WriteLine($"    {code} -> {dist}");
            }
            // В C# лямбда захватывает саму переменную (видит её изменение, как [&] )
            int hazardLimit = 50;
            Func<PatrolPoint, bool> isHighHazard = p => p.HazardLevel > hazardLimit;
            Console.WriteLine($"  До изменения переменной (limit=50): {task.Route.Count(isHighHazard)}");
            hazardLimit = 80;
            Console.WriteLine($"  После изменения переменной (limit=80): {task.Route.Count(isHighHazard)}");
            //вызов обобщённого метода для разных коллекций (List<int> и LinkedList<string>)
            PrintCollection("Расход по точкам (List<int>)", energies);
            PrintCollection("Очередь секторов (LinkedList<string>)", task.SectorQueue);

            //abstract record + switch (аналог std::variant + std::visit)
            Console.WriteLine("\n===== 5. abstract record и switch-выражение =====");
            var actions = new List<AlertAction>
            {
                new LogRecord("Небольшое задымление в Секторе-А"),
                new SirenSignal(30),
                new EmercomDispatch("БРИГАДА-42", new RouteDistance(4, 700))
            };
            foreach (var action in actions)
            {
                AlertDispatcher.ProcessAlertAction(action);
            }

            Console.WriteLine("\n=== КОНЕЦ ===");

        }
    }
}

















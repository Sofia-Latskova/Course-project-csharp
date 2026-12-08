using System;
using System.Collections.Generic;

using SensorList = System.Collections.Generic.List<Firewatch.BaseSensor>;//псевдоним типа

namespace Firewatch
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("========== ЛР 6. Статический полиморфизм (C#) ==========\n");
            var drone = new Quadcopter("DRN-001", 80, 100, "BAT-001");
            var temp = new TempSensor("TS-001", drone, 45.0);
            var smoke = new SmokeSensor("SS-001", drone, 0.2);
            var flame = new FlameSensor("FS-001", drone, 10);

            //перегрузка методов
            Console.WriteLine("\n--- 1. Перегрузка FindSensor ---");
            var sensorList = new SensorList { temp, smoke, flame };
            if (BaseSensor.FindSensor(sensorList, "TS-001") is { } bySerial)
                Console.WriteLine($"  По серийному номеру: {bySerial.Serial}");
            if (BaseSensor.FindSensor(sensorList, 2) is { } byId)
                Console.WriteLine($"  По ID: {byId.Serial}");

            //RouteDistance и BaseSensor — операторы 
            Console.WriteLine("\n--- 2. Операторы (+, +=, *, <, ==, !=) ---");
            var leg = new RouteDistance(1, 500);
            var total = leg * 4 + new RouteDistance(0, 500);
            total += new RouteDistance(0, 200);
            Console.WriteLine($"  leg = {leg} (internal Meters = {leg.Meters})");
            Console.WriteLine($"  total = {total}");
            Console.WriteLine($"  leg < total: {leg < total}");
            Console.WriteLine($"  leg == leg:  {leg == new RouteDistance(1, 500)}");
            Console.WriteLine($"  temp == smoke: {temp == smoke}");
            Console.WriteLine($"  temp != smoke: {temp != smoke}");

            //обобщённый метод 
            Console.WriteLine("\n--- 3. Percent<T> ---");
            Console.WriteLine($"  Percent(3, 12) = {FirewatchMath.Percent(3, 12)}");
            Console.WriteLine($"  Percent(1.5, 6.0) = {FirewatchMath.Percent(1.5, 6.0)}");

            //обобщённый класс с двумя типами
            Console.WriteLine("\n--- 4. SensorModule<T> ---");
            var temps = new SensorModule<TempSensor>("Температурные");
            temps.Add(new TempSensor("TS-001", drone, 45.0));
            temps.Add(new TempSensor("TS-002", drone, 50.0));
            Console.WriteLine($"  Размер temps: {temps.Size}");
            temps.ScanAll();
            Console.WriteLine($"  temps[0]:\n{temps[0].Describe()}");

            var allSensors = new SensorModule<IScannable>("Все датчики");
            allSensors.Add(new SmokeSensor("SS-002", drone, 0.3));
            allSensors.MergeFrom(temps);
            Console.WriteLine($"  После MergeFrom: allSensors={allSensors.Size}, temps={temps.Size}");
        

            //Вывод иерархии BaseSensor через ToString()
            Console.WriteLine("\n--- 5. Вывод BaseSensor (ToString) ---");
            foreach (var s in sensorList)
                Console.WriteLine($"{s}\n");
        
            Console.WriteLine("\n=== КОНЕЦ ===");

        }
    }
}

















using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Firewatch
{
    public static class FirewatchMath
    {
        //oбобщённый метод с ограничением INumber<T> 
        public static double Percent<T>(T part, T whole) where T : INumber<T>
        {
            if (whole == T.Zero)
            {
                throw new ArgumentException("Percent: деление на ноль (whole == 0)");
            }
            return 100.0 * double.CreateChecked(part) / double.CreateChecked(whole);
        }
    }

    //Обобщённый класс с ограничением where T : IScannable
    public class SensorModule<T> where T : IScannable
    {
        private readonly string _name;
        private readonly List<T> _sensors = new();

        public SensorModule(string name)
        {
            _name = name;
        }

        //обычные методы 
        public void Add(T sensor) => _sensors.Add(sensor);

        public int Size => _sensors.Count;

        //индексатор вместо перегрузки 
        public T this[int index] => _sensors[index];

        public int ScanAll()
        {
            int successCount = 0;
            foreach (var sensor in _sensors)
            {
                try
                {
                    Console.WriteLine($"  [{_name}] {sensor.SensorSerial} -> {sensor.ReadValue():F2}");
                    successCount++;
                }
                catch (SensorFailure e)
                {
                    Console.WriteLine($"  [{_name}] Отказ: {e.Message}");
                }
            }
            return successCount;
        }

        public List<T> ReleaseAll()
        {
            var released = new List<T>(_sensors);
            _sensors.Clear();
            return released;
        }

        //метод со своим параметром типа U, ограниченным через where U : T
        public void MergeFrom<U>(SensorModule<U> other) where U : T
        {
            _sensors.AddRange(other.ReleaseAll().Cast<T>());
        }
    }
}
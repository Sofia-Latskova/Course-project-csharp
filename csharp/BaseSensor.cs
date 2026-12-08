using System;
using System.Collections.Generic;

namespace Firewatch
{
    public abstract class BaseSensor: IDiagnosable, IReportable
    {
        protected static readonly Random Rng = new Random(); //чтобы не было одинаковых чисел
        private static int _lastId = 0; //статический счетчик 

        // доступ у наследников
        protected string _serial;
        public Quadcopter Quadcopter { get; protected set; }

        public int Id { get; }
        public string Serial => _serial;
        public int Durability { get; private set; }
        public bool IsBroken { get; private set; }

        //конструктор
        protected BaseSensor(string serial, Quadcopter quadcopter)
        {
            Id = NextSensorId();
            _serial = serial;
            Quadcopter = quadcopter;
            Durability = Rng.Next(10, 51); // 10..50
            IsBroken = false;

            Console.WriteLine($"[BaseSensor] Создан: {_serial} (ID: {Id}, дрон: {Quadcopter.Number})");
        }
        public static int NextSensorId() => ++_lastId;

        // Виртуальный метод с реализацией
        public virtual string Describe()
        {
            return GetHeader() + "\n" +
                  $"ID: {Id} | Дрон: {Quadcopter.Number} [{Quadcopter.StateStr}]\n";
        }

        // protected метод 
        protected string GetHeader()
        {
            return $"--- Датчик [{_serial}] на {Quadcopter.Number} ---";
        }

        public void Break() => IsBroken = true;

        public bool WearDown()
        {
            if (IsBroken) return true;
            if (Durability > 0)
            {
                Durability--;
                if (Durability == 0)
                {
                    Break();
                    Console.WriteLine($"[BaseSensor] {_serial} сломался от износа!");
                    return true;
                }
            }
            return false;
        }

        public abstract BaseSensor Clone();

        public virtual BaseSensor ShallowCopy()
        {
            var copy = (BaseSensor)MemberwiseClone();
            return copy;
        }

        public override bool Equals(object? obj)
        {
            // Сравниваем по серийному номеру
            return obj is BaseSensor other && _serial == other._serial;
        }

        public override int GetHashCode()
        {
            return _serial.GetHashCode();
        }
        public static bool operator ==(BaseSensor? left, BaseSensor? right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }
        public static bool operator !=(BaseSensor? left, BaseSensor? right) => !(left == right);

        //IDiagnosable
        public bool IsOperational => !IsBroken && Durability > 0;
        public int HealthPercent => Durability;

        // Раннее/позднее связывание:
        public string GetKind() => "датчик";
        public virtual string GetTypeName() => "датчик";

        //IReportable
        public string ReportSection => "ДАТЧИКИ";
        public string ToReportLine() => $"{_serial};{GetTypeName()};{(IsOperational ? "OK" : "FAIL")}";

        public static BaseSensor? FindSensor(IEnumerable<BaseSensor> sensors, string serial)
        {
            foreach (var sensor in sensors)
            {
                if (sensor._serial == serial) return sensor;
            }
            return null;
        }

        public static BaseSensor? FindSensor(IEnumerable<BaseSensor> sensors, int id)
        {
            foreach (var sensor in sensors)
            {
                if (sensor.Id == id) return sensor;
            }
            return null;
        }
        public override string ToString() => Describe();
    }
}








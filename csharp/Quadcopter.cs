using System;
using System.Collections.Generic;
using System.Linq;

namespace Firewatch
{
    public class Quadcopter: IDiagnosable, IReportable
    {
        public enum State
        {
            OnBase,
            Flying,
            Scanning,
            Returning
        }
        public enum FlightMode
        {
            Eco,      // 1% заряда за точку
            Standard, // 2% заряда за точку
            Storm     // 4% заряда за точку
        }
        //аналог array
        public static readonly int[] ModeDrain = { 1, 2, 4 };

        public string Number { get; }
        public State CurrentState { get; private set; }
        public FlightMode Mode { get; set; } = FlightMode.Standard;
        public Battery Battery { get; }
        //аналог vector
        private readonly List<BaseSensor> _sensors = new();
        

        public Quadcopter()
        {
            Number = "DRN-000";
            CurrentState = State.OnBase;
            Battery = new Battery();
            Console.WriteLine($"[Quadcopter] Создан {Number}");
        }

        public Quadcopter(string number, int chargePercent, int capacityPercent, string batterySerial)
        {
            Number = number;
            CurrentState = State.OnBase;
            Battery = new Battery(chargePercent, capacityPercent, batterySerial);
            Console.WriteLine($"[Quadcopter] Создан {Number}");
        }

        public Quadcopter(Quadcopter other)
        {
            Number = other.Number;
            CurrentState = other.CurrentState;
            Mode = other.Mode;
            Battery = new Battery(other.Battery);
            foreach (var sensor in other._sensors)
            {
                _sensors.Add(sensor.Clone());
            }
            Console.WriteLine($"[Quadcopter] Копия: {Number}");
        }

        public int BatteryCharge => Battery.ChargePercent;
        public int CurrentDrain => ModeDrain[(int)Mode];
        public string StateStr
        {
            get
            {
                switch (CurrentState)
                {
                    case State.OnBase: return "на базе";
                    case State.Flying: return "в полёте";
                    case State.Scanning: return "сканирует";
                    case State.Returning: return "возвращается";
                    default: return "неизвестно";
                }
            }
        }

        public bool TakeOff()
        {
            if (!CanTakeOff)
            {
                throw new LowBatteryException(Battery.ChargePercent, Battery.MinCharge);
            }
            CurrentState = State.Flying;
            Console.WriteLine($"[Quadcopter] {Number} взлетел");
            return true;
        }

        public void Land()
        {
            CurrentState = State.OnBase;
            Console.WriteLine($"[Quadcopter] {Number} сел на базу");
        }

        public void Scan()
        {
            if (CurrentState != State.Flying)
            {
                throw new InvalidMissionStateException($"сканирование невозможно: дрон не в полёте (состояние: {StateStr})");
            }
            CurrentState = State.Scanning;
            Battery.Consume(2);
            Console.WriteLine($"[Quadcopter] {Number} снял показания, заряд={Battery.ChargePercent}%");
            if (Battery.ChargePercent < Battery.CriticalCharge)
            {
                CurrentState = State.Returning;
                throw new LowBatteryException(Battery.ChargePercent, Battery.CriticalCharge);
            }
            CurrentState = State.Flying;
        }

        public bool CanTakeOff => CurrentState == State.OnBase && Battery.ChargePercent >= Battery.MinCharge;

        //Методы работы с бортовыми датчиками

        public void AddSensor(BaseSensor sensor)
        {
            if (sensor != null) _sensors.Add(sensor);
        }

        public int SensorCount => _sensors.Count;

        //аналог std::any_of 
        public bool HasBrokenSensors() => _sensors.Any(s => !s.IsOperational);

        // аналог std::find_if 
        public BaseSensor? FindSensor(string serial) => _sensors.Find(s => s.Serial == serial);

        // аналог std::min_element
        public BaseSensor? GetWeakestSensor() => _sensors.MinBy(s => s.Durability);

        // аналог std::sort
        public void SortSensorsByDurability() =>
            _sensors.Sort((a, b) => b.Durability.CompareTo(a.Durability));

        // аналог std::remove_if + erase и захват this
        public int RemoveWornSensors(int minDurability)
        {
            // Лямбда неявно захватывает this (обращается к CurrentState)
            return _sensors.RemoveAll(s =>
                CurrentState == State.OnBase && (s.IsBroken || s.Durability < minDurability));
        }

        public void PrintSensors()
        {
            foreach (var s in _sensors)
            {
                Console.WriteLine($"    {s.Serial} ({s.GetTypeName()}) — ресурс: {s.Durability}" +
                                  (s.IsOperational ? " [OK]" : " [FAIL]"));
            }
        }

        public override string ToString()
        {
            return $"{Number}: {StateStr}, заряд {BatteryCharge}%";
        }

        public bool IsOperational => CurrentState == State.OnBase && Battery.ChargePercent >= Battery.MinCharge;
        public int HealthPercent => Battery.ChargePercent;
        public string ReportSection => "ДРОН";
        public string ToReportLine() => $"{Number};DRONE;{BatteryCharge}%;{StateStr}";

    }
}












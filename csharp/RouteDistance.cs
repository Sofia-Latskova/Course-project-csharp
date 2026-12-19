using System;

namespace Firewatch
{
    public readonly struct RouteDistance : IEquatable<RouteDistance>, IComparable<RouteDistance>
    {
        // internal открывает доступ всем классам внутри этой же сборки 
        internal long Meters { get; }

        public RouteDistance(long kilometers, int meters = 0)
        {
            Meters = kilometers * 1000 + meters;
        }

        private RouteDistance(long totalMeters)
        {
            Meters = totalMeters;
        }

        //арифметические операторы 
        public static RouteDistance operator +(RouteDistance left, RouteDistance right) =>
            new(left.Meters + right.Meters);

        public static RouteDistance operator *(RouteDistance segment, int count) =>
            new(segment.Meters * count);

        public static RouteDistance operator *(int count, RouteDistance segment) =>
            segment * count;

        //операторы сравнения 
        public static bool operator ==(RouteDistance left, RouteDistance right) =>
            left.Meters == right.Meters;

        public static bool operator !=(RouteDistance left, RouteDistance right) =>
            !(left == right);

        public static bool operator <(RouteDistance left, RouteDistance right) =>
            left.Meters < right.Meters;

        public static bool operator >(RouteDistance left, RouteDistance right) =>
            left.Meters > right.Meters;

        public static bool operator <=(RouteDistance left, RouteDistance right) =>
            left.Meters <= right.Meters;

        public static bool operator >=(RouteDistance left, RouteDistance right) =>
            left.Meters >= right.Meters;

        public bool Equals(RouteDistance other) => this == other;

        public override bool Equals(object? obj) =>
            obj is RouteDistance other && Equals(other);

        public override int GetHashCode() => Meters.GetHashCode();

        public int CompareTo(RouteDistance other) => Meters.CompareTo(other.Meters);

        public override string ToString() =>
            $"{Meters / 1000} км {Meters % 1000:D3} м";

        //7лр
        public static RouteDistance TotalDistance(ReadOnlySpan<RouteDistance> segments)
        {
            var sum = new RouteDistance(0);
            foreach (var seg in segments)
            {
                sum += seg;
            }
            return sum;
        }
    }
}
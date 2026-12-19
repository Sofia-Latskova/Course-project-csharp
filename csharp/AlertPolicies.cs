using System;
using System.Text;

namespace Firewatch
{
    public sealed class SirenAlert : IAlertPolicy
    {
        public string AlertChannel => "SIREN";
        public string FormatAlert(ScanResult scan)
        {
            var sb = new StringBuilder("[СИРЕНА] ТРЕВОГА! Показания: ");
            bool first = true;
            foreach (var r in scan.Readings)
            {
                if (!r.Reliable) continue;
                if (!first) sb.Append(", ");
                sb.Append($"{r.Kind}={r.Value}");
                first = false;
            }
            return sb.ToString();
        }
    }

    public sealed class SilentLogAlert : IAlertPolicy
    {
        public string AlertChannel => "SILENT_LOG";
        public string FormatAlert(ScanResult scan)
        {
            var sb = new StringBuilder("[ЛОГ] Отклонение: ");
            bool first = true;
            foreach (var r in scan.Readings)
            {
                if (!r.Reliable) continue;
                if (!first) sb.Append("; ");
                sb.Append($"{r.Serial} {r.Kind}={r.Value}");
                first = false;
            }
            return sb.ToString();
        }
    }

    public sealed class EmercomCallAlert : IAlertPolicy
    {
        public string AlertChannel => "CALL_EMERCOM";
        public string FormatAlert(ScanResult scan)
        {
            var sb = new StringBuilder("[МЧС] Вызов бригады. Показания: ");
            bool first = true;
            foreach (var r in scan.Readings)
            {
                if (!first) sb.Append(", ");
                sb.Append($"{r.Serial}({r.Kind})={r.Value}");
                if (!r.Reliable) sb.Append(" [НЕДОСТОВЕРНО]");
                first = false;
            }
            sb.Append(". Требуется выезд.");
            return sb.ToString();
        }
    }

    //ЛР 7

    //абстрактная запись
    public abstract record AlertAction;

    //три варианта реакции на тревогу со своими полями:
    public sealed record LogRecord(string Message) : AlertAction;
    public sealed record SirenSignal(int DurationSeconds) : AlertAction;
    public sealed record EmercomDispatch(string CrewCode, RouteDistance Distance) : AlertAction;

    public static class AlertDispatcher
    {
        // Обработка вариантов через switch-выражение (аналог std::visit)
        public static void ProcessAlertAction(AlertAction action)
        {
            string description = action switch
            {
                LogRecord log => $"[Record -> LogRecord] Запись в журнал: {log.Message}",
                SirenSignal siren => $"[Record -> SirenSignal] Сирена включена на {siren.DurationSeconds} сек.",
                EmercomDispatch dispatch => $"[Record -> EmercomDispatch] Выезд бригады {dispatch.CrewCode}, дистанция до очага: {dispatch.Distance}",
                _ => throw new ArgumentOutOfRangeException(nameof(action), "Неизвестный тип реакции")
            };
            Console.WriteLine($"  {description}");
        }
    }

}
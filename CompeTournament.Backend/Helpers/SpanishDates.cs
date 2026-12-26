namespace CompeTournament.Backend.Helpers
{
    using System;
    using System.Globalization;

    public static class SpanishDates
    {
        private static readonly CultureInfo Spanish = new CultureInfo("es-DO");

        public static string Day(DateTime date) => date.ToString("dddd d 'de' MMMM", Spanish);

        public static string Full(DateTime date) => date.ToString("d 'de' MMMM 'de' yyyy, h:mm tt", Spanish);

        public static string When(DateTime date, DateTime now)
        {
            var time = date.ToString("h:mm tt", Spanish);
            var days = (date.Date - now.Date).Days;
            return days switch
            {
                -1 => $"Ayer, {time}",
                0 => $"Hoy, {time}",
                1 => $"Mañana, {time}",
                > 1 and < 7 => $"{date.ToString("dddd d", Spanish)}, {time}",
                _ => $"{date.ToString("d 'de' MMMM", Spanish)}, {time}"
            };
        }
    }
}

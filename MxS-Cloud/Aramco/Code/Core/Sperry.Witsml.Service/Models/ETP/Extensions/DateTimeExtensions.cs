using System;

namespace Sperry.Witsml.Service.Models.ETP
{
    public static class DateTimeExtensions
    {
        private static readonly DateTimeOffset _epochTime = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
        private const long TicksToMicroSeconds = 10L;

        public static DateTimeOffset FromUnixTimeMicroseconds(long microseconds, TimeSpan? offset = null)
        {
            return new DateTimeOffset(ToUnixTicks(microseconds), offset ?? TimeSpan.Zero);
        }

        public static long ToUnixTimeMicroseconds(this DateTimeOffset dateTimeOffset)
        {
            return FromUnixTicks(dateTimeOffset.UtcTicks);
        }

        public static long? ToUnixTimeMicroseconds(this DateTimeOffset? dateTimeOffset)
        {
            return dateTimeOffset?.ToUnixTimeMicroseconds();
        }

        public static long ToUnixTimeMicroseconds(this DateTime dateTime)
        {
            return DateTimeOffset.Parse(dateTime.ToString("o")).ToUnixTimeMicroseconds();
        }
        private static long ToUnixTicks(long microseconds)
        {
            return microseconds * TicksToMicroSeconds + _epochTime.UtcTicks;
        }
        private static long FromUnixTicks(long ticks)
        {
            return (ticks - _epochTime.UtcTicks) / TicksToMicroSeconds;
        }
        public static DateTimeOffset ToOffsetTime(this DateTimeOffset value, TimeSpan? offset)
        {
            if (!offset.HasValue)
                return value;

            if (value.Offset.CompareTo(offset) == 0)
                return value;

            return FromUnixTimeMicroseconds(value.ToUnixTimeMicroseconds(), value.Offset).ToOffset(offset.Value);
        }

        public static double ToUnixTime(DateTime dTime)
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return (dTime - epoch).TotalSeconds;
        }
    }
}

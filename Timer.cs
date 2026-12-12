using System;
using System.Diagnostics;

namespace ArraysLab
{
    /// <summary>
    /// Замер времени через Stopwatch — монотонный высокоточный таймер.
    /// Системные часы (DateTime.Now) не подходят: их может перевести
    /// синхронизация времени, и точность у них намного ниже.
    /// </summary>
    public static class Timer
    {
        public static double TicksToMicroseconds(long ticks) =>
            ticks * 1_000_000.0 / Stopwatch.Frequency;

        /// <summary>
        /// Среднее время одного вызова в микросекундах.
        /// Короткие операции повторяем много раз, иначе шум перекроет результат.
        /// </summary>
        public static double MeasureAverage(Action action, int iterations)
        {
            action(); // прогрев (JIT-компиляция)

            var sw = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
                action();
            sw.Stop();

            return TicksToMicroseconds(sw.ElapsedTicks) / iterations;
        }
    }
}

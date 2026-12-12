using System;

namespace ArraysLab
{
    /// <summary>
    /// Индивидуальное задание: инвертировать порядок элементов массива
    /// и вывести разность между максимумом и минимумом до и после инверсии.
    /// </summary>
    public static class IndividualTask
    {
        /// <summary>Разворот на месте: меняем местами пары с двух концов, n/2 обменов.</summary>
        public static void Reverse(int[] arr)
        {
            int i = 0, j = arr.Length - 1;
            while (i < j)
            {
                ArrayUtils.Swap(arr, i, j);
                i++;
                j--;
            }
        }

        public static void Run(int[] source)
        {
            int[] arr = ArrayUtils.Copy(source); // исходный массив программы не трогаем

            Console.WriteLine("Массив до инверсии:");
            ArrayUtils.Print(arr);
            var (minBefore, maxBefore) = Searches.MinMaxLinear(arr);

            Reverse(arr);

            Console.WriteLine("Массив после инверсии:");
            ArrayUtils.Print(arr);
            var (minAfter, maxAfter) = Searches.MinMaxLinear(arr);

            Console.WriteLine($"max - min до:    {maxBefore} - ({minBefore}) = {maxBefore - minBefore}");
            Console.WriteLine($"max - min после: {maxAfter} - ({minAfter}) = {maxAfter - minAfter}");
            Console.WriteLine("Разность не изменилась: инверсия меняет только порядок, а набор значений остаётся тем же.");

            int[] work = ArrayUtils.Copy(source);
            double us = Timer.MeasureAverage(() => Reverse(work), 10_000);
            Console.WriteLine($"Время инверсии (среднее по 10 000 прогонам): {us:F3} мкс");
        }
    }
}

using System;
using System.Diagnostics;

namespace ArraysLab
{
    public static class Program
    {
        private const int SortRuns = 200;            // прогонов каждой сортировки
        private const int ShortOpIterations = 100_000; // повторов для коротких операций

        public static void Main()
        {
            var rnd = new Random();
            int[] array = ArrayUtils.GenerateRandom(rnd);
            int[]? sorted = null; // отсортированная копия; сбрасывается при изменении массива

            Console.WriteLine($"Создан случайный массив из {array.Length} элементов.");

            while (true)
            {
                PrintMenu();
                int choice = InputHelper.ReadInt("Выберите пункт: ", 0, 12);
                Console.WriteLine();

                switch (choice)
                {
                    case 0:
                        return;
                    case 1:
                        array = ArrayUtils.GenerateRandom(rnd);
                        sorted = null;
                        Console.WriteLine("Новый случайный массив:");
                        ArrayUtils.Print(array);
                        break;
                    case 2:
                        array = ArrayUtils.ReadFromUser();
                        sorted = null;
                        Console.WriteLine("Массив создан:");
                        ArrayUtils.Print(array);
                        break;
                    case 3:
                        Console.WriteLine("Исходный массив:");
                        ArrayUtils.Print(array);
                        if (sorted != null)
                        {
                            Console.WriteLine("Отсортированный массив:");
                            ArrayUtils.Print(sorted);
                        }
                        break;
                    case 4:
                        sorted = RunSorts(array);
                        break;
                    case 5:
                        RunMinMax(array, sorted ??= SortedCopy(array));
                        break;
                    case 6:
                        RunAverageSearch(array, sorted ??= SortedCopy(array));
                        break;
                    case 7:
                        RunCountLess(sorted ??= SortedCopy(array));
                        break;
                    case 8:
                        RunCountGreater(sorted ??= SortedCopy(array));
                        break;
                    case 9:
                        RunBinaryVsLinear(sorted ??= SortedCopy(array));
                        break;
                    case 10:
                        RunSwap(array);
                        sorted = null; // порядок исходного массива изменился
                        break;
                    case 11:
                        IndividualTask.Run(array);
                        break;
                    case 12:
                        SelfTests.Run();
                        break;
                }
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("================ МЕНЮ ================");
            Console.WriteLine(" 1. Создать случайный массив (N = 100)");
            Console.WriteLine(" 2. Ввести массив вручную");
            Console.WriteLine(" 3. Показать массив");
            Console.WriteLine(" 4. Сортировки и замер времени");
            Console.WriteLine(" 5. Минимум и максимум");
            Console.WriteLine(" 6. Среднее min/max и его индексы");
            Console.WriteLine(" 7. Количество элементов меньше a");
            Console.WriteLine(" 8. Количество элементов больше b");
            Console.WriteLine(" 9. Бинарный и линейный поиск");
            Console.WriteLine("10. Обмен элементов по индексам");
            Console.WriteLine("11. Индивидуальное задание (инверсия массива)");
            Console.WriteLine("12. Самопроверка алгоритмов (тесты)");
            Console.WriteLine(" 0. Выход");
        }

        private static int[] SortedCopy(int[] array)
        {
            int[] copy = ArrayUtils.Copy(array);
            Sorts.Quick(copy);
            Console.WriteLine("(Массив ещё не сортировался — отсортирован быстрой сортировкой.)");
            return copy;
        }

        // ---------- Пункт 2 задания: сортировки ----------

        private static int[] RunSorts(int[] array)
        {
            var sorts = new (string Name, Action<int[]> Sort)[]
            {
                ("Пузырьковая      O(n^2)", Sorts.Bubble),
                ("Вставками        O(n^2)", Sorts.Insertion),
                ("Выбором          O(n^2)", Sorts.Selection),
                ("Шейкерная        O(n^2)", Sorts.Cocktail),
                ("Быстрая     O(n log n)", Sorts.Quick),
            };

            // Исходный массив не изменяется: при повторном запуске пункта все сортировки снова получают его копии.
            Console.WriteLine($"Исходный массив отсортирован: {(ArrayUtils.IsSorted(array) ? "да" : "нет")}.");
            Console.WriteLine($"Каждая сортировка выполняется {SortRuns} раз на копиях исходного массива;");
            Console.WriteLine("время — среднее на один прогон. Все сортировки получают одинаковые данные;");
            Console.WriteLine("чтобы сравнить их на другом случайном массиве, создайте его в пункте 1.\n");
            Console.WriteLine($"{"Сортировка",-24}| {"Время, мкс",12} | Проверка");
            Console.WriteLine(new string('-', 50));

            int[] result = array;
            foreach (var (name, sort) in sorts)
            {
                double us = MeasureSort(array, sort, out int[] sortedCopy);
                bool ok = ArrayUtils.IsSorted(sortedCopy);
                Console.WriteLine($"{name,-24}| {us,12:F3} | {(ok ? "OK" : "ОШИБКА")}");
                result = sortedCopy;
            }

            Console.WriteLine("\nОтсортированный массив:");
            ArrayUtils.Print(result);
            return result;
        }

        /// <summary>
        /// Копии готовятся заранее, чтобы время копирования не попало в замер
        /// и каждая сортировка получала неотсортированные данные.
        /// Все прогоны идут на копиях одного и того же массива: так пять сортировок
        /// сравниваются на одинаковых данных. Влияние самих данных видно,
        /// если повторить замер на новом случайном массиве (пункт 1).
        /// </summary>
        private static double MeasureSort(int[] source, Action<int[]> sort, out int[] lastResult)
        {
            sort(ArrayUtils.Copy(source)); // прогрев

            var copies = new int[SortRuns][];
            for (int r = 0; r < SortRuns; r++)
                copies[r] = ArrayUtils.Copy(source);

            var sw = Stopwatch.StartNew();
            for (int r = 0; r < SortRuns; r++)
                sort(copies[r]);
            sw.Stop();

            lastResult = copies[SortRuns - 1];
            return Timer.TicksToMicroseconds(sw.ElapsedTicks) / SortRuns;
        }

        // ---------- Пункт 3: min/max ----------

        private static void RunMinMax(int[] array, int[] sorted)
        {
            var (minU, maxU) = Searches.MinMaxLinear(array);
            var (minS, maxS) = Searches.MinMaxSorted(sorted);

            double usUnsorted = Timer.MeasureAverage(() => Searches.MinMaxLinear(array), ShortOpIterations);
            double usSorted = Timer.MeasureAverage(() => Searches.MinMaxSorted(sorted), ShortOpIterations);

            Console.WriteLine($"Неотсортированный: min = {minU}, max = {maxU}, время {usUnsorted:F4} мкс (проход O(n))");
            Console.WriteLine($"Отсортированный:   min = {minS}, max = {maxS}, время {usSorted:F4} мкс (первый/последний, O(1))");
            Console.WriteLine($"(Среднее по {ShortOpIterations:N0} повторам.)");
            Console.WriteLine("Время сортировки в замер не входит: для разового поиска быстрее один проход O(n),");
            Console.WriteLine("сортировка O(n log n) окупается только при многократных запросах.");
        }

        // ---------- Пункт 4: среднее min/max ----------

        private static void RunAverageSearch(int[] array, int[] sorted)
        {
            var (min, max) = Searches.MinMaxLinear(array);
            int avg = (int)Math.Round((min + max) / 2.0, MidpointRounding.AwayFromZero);
            Console.WriteLine($"min = {min}, max = {max}, среднее (округлено) = {avg}");

            var idxU = Searches.IndicesOfLinear(array, avg);
            var idxS = Searches.IndicesOfSorted(sorted, avg);

            Console.WriteLine($"\nНеотсортированный массив: найдено {idxU.Count}");
            if (idxU.Count > 0) Console.WriteLine("  Индексы: " + string.Join(", ", idxU));

            Console.WriteLine($"Отсортированный массив: найдено {idxS.Count}");
            if (idxS.Count > 0) Console.WriteLine("  Индексы: " + string.Join(", ", idxS));

            double usU = Timer.MeasureAverage(() => Searches.IndicesOfLinear(array, avg), ShortOpIterations);
            double usS = Timer.MeasureAverage(() => Searches.IndicesOfSorted(sorted, avg), ShortOpIterations);
            Console.WriteLine($"\nВремя поиска: неотсортированный (линейно) {usU:F4} мкс, " +
                              $"отсортированный (бинарные границы) {usS:F4} мкс");
        }

        // ---------- Пункты 5 и 6: подсчёт ----------

        private static void RunCountLess(int[] sorted)
        {
            int a = InputHelper.ReadInt("Введите a: ");
            int countBin = Searches.CountLessBinary(sorted, a);
            int countLin = Searches.CountLessLinear(sorted, a);

            double usBin = Timer.MeasureAverage(() => Searches.CountLessBinary(sorted, a), ShortOpIterations);
            double usLin = Timer.MeasureAverage(() => Searches.CountLessLinear(sorted, a), ShortOpIterations);

            Console.WriteLine($"Элементов меньше {a}: {countBin}");
            Console.WriteLine($"  бинарный поиск границы: {usBin:F4} мкс; линейный подсчёт ({countLin}): {usLin:F4} мкс");
        }

        private static void RunCountGreater(int[] sorted)
        {
            int b = InputHelper.ReadInt("Введите b: ");
            int countBin = Searches.CountGreaterBinary(sorted, b);
            int countLin = Searches.CountGreaterLinear(sorted, b);

            double usBin = Timer.MeasureAverage(() => Searches.CountGreaterBinary(sorted, b), ShortOpIterations);
            double usLin = Timer.MeasureAverage(() => Searches.CountGreaterLinear(sorted, b), ShortOpIterations);

            Console.WriteLine($"Элементов больше {b}: {countBin}");
            Console.WriteLine($"  бинарный поиск границы: {usBin:F4} мкс; линейный подсчёт ({countLin}): {usLin:F4} мкс");
        }

        // ---------- Пункт 7: бинарный и линейный поиск ----------

        private static void RunBinaryVsLinear(int[] sorted)
        {
            int x = InputHelper.ReadInt("Число для поиска: ");
            int idxBin = Searches.Binary(sorted, x);
            int idxLin = Searches.Linear(sorted, x);

            Console.WriteLine(idxBin >= 0
                ? $"Число {x} есть в массиве (бинарный: индекс {idxBin}, линейный: индекс {idxLin})."
                : $"Числа {x} нет в массиве.");

            double usBin = Timer.MeasureAverage(() => Searches.Binary(sorted, x), ShortOpIterations);
            double usLin = Timer.MeasureAverage(() => Searches.Linear(sorted, x), ShortOpIterations);
            Console.WriteLine($"Бинарный: {usBin:F4} мкс, линейный: {usLin:F4} мкс (среднее по {ShortOpIterations:N0} повторам)");
            if (usBin > 0)
                Console.WriteLine($"Бинарный быстрее в {usLin / usBin:F1} раза.");
        }

        // ---------- Пункт 8: обмен ----------

        private static void RunSwap(int[] array)
        {
            int last = array.Length - 1;
            int i = InputHelper.ReadInt($"Первый индекс (0..{last}): ", 0, last);
            int j = InputHelper.ReadInt($"Второй индекс (0..{last}): ", 0, last);

            Console.WriteLine($"До:    [{i}] = {array[i]}, [{j}] = {array[j]}");

            // Замер выполняется на копии, поэтому число повторов не влияет на исходный массив;
            // затем выполняется один настоящий обмен.
            int[] work = ArrayUtils.Copy(array);
            double us = Timer.MeasureAverage(() => ArrayUtils.Swap(work, i, j), ShortOpIterations);
            ArrayUtils.Swap(array, i, j);

            Console.WriteLine($"После: [{i}] = {array[i]}, [{j}] = {array[j]}");
            Console.WriteLine($"Время одного обмена: {us * 1000:F2} нс (среднее по {ShortOpIterations:N0} повторам)");
        }
    }
}

using System;
using System.Collections.Generic;

namespace ArraysLab
{
    /// <summary>
    /// Самопроверка алгоритмов: граничные случаи и сравнение бинарных алгоритмов
    /// с линейными, а собственных сортировок — с эталоном Array.Sort.
    /// Стандартная сортировка используется только как эталон в проверках,
    /// в самой программе все сортировки реализованы вручную.
    /// </summary>
    public static class SelfTests
    {
        private static int _passed;
        private static int _failed;

        public static void Run()
        {
            _passed = 0;
            _failed = 0;

            Group("Бинарный поиск и подсчёт: граничные случаи", TestBinarySearchEdges);
            Group("Минимум и максимум", TestMinMax);
            Group("Сортировки (сравнение с Array.Sort)", TestSorts);
            Group("Бинарные и линейные алгоритмы на случайных массивах", TestRandomAgainstLinear);
            Group("Инверсия массива (индивидуальное задание)", TestReverse);

            Console.WriteLine();
            Console.WriteLine(_failed == 0
                ? $"Все проверки пройдены: {_passed}."
                : $"Пройдено проверок: {_passed}, ошибок: {_failed}.");
        }

        private static void Group(string title, Action tests)
        {
            int passedBefore = _passed, failedBefore = _failed;
            try
            {
                tests();
            }
            catch (Exception ex) // ошибка в алгоритме не должна обрывать всю самопроверку
            {
                _failed++;
                Console.WriteLine($"  ОШИБКА: исключение {ex.GetType().Name}: {ex.Message}");
            }
            int total = (_passed - passedBefore) + (_failed - failedBefore);
            string status = _failed == failedBefore ? "OK" : "ЕСТЬ ОШИБКИ";
            Console.WriteLine($"{title}: {status} (проверок: {total})");
        }

        private static void Check(bool condition, string name)
        {
            if (condition)
            {
                _passed++;
            }
            else
            {
                _failed++;
                Console.WriteLine($"  ОШИБКА: {name}");
            }
        }

        // ---------- Бинарный поиск: края диапазона и повторы ----------

        private static void TestBinarySearchEdges()
        {
            int[] empty = Array.Empty<int>();
            Check(Searches.LowerBound(empty, 5) == 0, "LowerBound на пустом массиве");
            Check(Searches.UpperBound(empty, 5) == 0, "UpperBound на пустом массиве");
            Check(Searches.Binary(empty, 5) == -1, "Binary на пустом массиве");
            Check(Searches.CountLessBinary(empty, 5) == 0 && Searches.CountGreaterBinary(empty, 5) == 0,
                  "подсчёт на пустом массиве");

            int[] a = { -5, -2, -2, 0, 3, 3, 3, 7 }; // отсортирован, есть повторы

            Check(Searches.LowerBound(a, -10) == 0 && Searches.UpperBound(a, -10) == 0,
                  "значение меньше первого: границы");
            Check(Searches.Binary(a, -10) == -1, "значение меньше первого: не найдено");

            Check(Searches.LowerBound(a, 10) == a.Length && Searches.UpperBound(a, 10) == a.Length,
                  "значение больше последнего: границы");
            Check(Searches.Binary(a, 10) == -1, "значение больше последнего: не найдено");

            Check(Searches.Binary(a, -5) == 0, "значение равно первому");
            Check(Searches.Binary(a, 7) == a.Length - 1, "значение равно последнему");
            Check(Searches.LowerBound(a, -5) == 0 && Searches.UpperBound(a, 7) == a.Length,
                  "границы для крайних значений");

            Check(Searches.LowerBound(a, 3) == 4 && Searches.UpperBound(a, 3) == 7,
                  "границы диапазона повторов");
            int idx = Searches.Binary(a, 3);
            Check(idx >= 4 && idx <= 6, "Binary находит одно из повторяющихся значений");
            Check(string.Join(",", Searches.IndicesOfSorted(a, 3)) == "4,5,6", "все индексы повторов");

            Check(Searches.Binary(a, 1) == -1 && Searches.LowerBound(a, 1) == 4,
                  "отсутствующее значение внутри диапазона");

            foreach (int x in new[] { -10, -5, -2, 0, 1, 3, 7, 10 })
            {
                Check(Searches.CountLessBinary(a, x) == Searches.CountLessLinear(a, x), $"меньше {x}: бинарный = линейный");
                Check(Searches.CountGreaterBinary(a, x) == Searches.CountGreaterLinear(a, x), $"больше {x}: бинарный = линейный");
            }
        }

        // ---------- Минимум и максимум ----------

        private static void TestMinMax()
        {
            Check(Searches.MinMaxLinear(new[] { 5 }) == (5, 5), "один элемент");
            Check(Searches.MinMaxLinear(new[] { 7, 7, 7 }) == (7, 7), "все элементы равны");
            Check(Searches.MinMaxLinear(new[] { -99, 99 }) == (-99, 99), "крайние значения диапазона");
            Check(Searches.MinMaxLinear(new[] { 5, -3, 9, 9, -3 }) == (-3, 9), "повторяющиеся минимум и максимум");
            Check(Searches.MinMaxLinear(new[] { -1, -7, -3 }) == (-7, -1), "только отрицательные элементы");
            Check(Throws(() => Searches.MinMaxLinear(Array.Empty<int>())), "пустой массив: исключение (проход)");
            Check(Throws(() => Searches.MinMaxSorted(Array.Empty<int>())), "пустой массив: исключение (отсортированный)");
        }

        private static bool Throws(Action action)
        {
            try
            {
                action();
                return false;
            }
            catch (ArgumentException)
            {
                return true;
            }
        }

        // ---------- Сортировки ----------

        private static void TestSorts()
        {
            var sorts = new (string Name, Action<int[]> Sort)[]
            {
                ("пузырьковая", Sorts.Bubble),
                ("вставками", Sorts.Insertion),
                ("выбором", Sorts.Selection),
                ("шейкерная", Sorts.Cocktail),
                ("быстрая", Sorts.Quick),
            };

            var rnd = new Random(12345); // фиксированное зерно: проверки воспроизводимы
            var inputs = new List<int[]>
            {
                Array.Empty<int>(),
                new[] { 1 },
                new[] { 2, 1 },
                new[] { 4, 4, 4, 4 },
                Ascending(20),   // уже отсортирован
                Descending(20),  // обратный порядок
            };
            for (int t = 0; t < 50; t++)
                inputs.Add(ArrayUtils.GenerateRandom(rnd, rnd.Next(1, ArrayUtils.N + 1)));

            foreach (var (name, sort) in sorts)
            {
                for (int k = 0; k < inputs.Count; k++)
                {
                    int[] expected = ArrayUtils.Copy(inputs[k]);
                    Array.Sort(expected); // эталон
                    int[] actual = ArrayUtils.Copy(inputs[k]);
                    sort(actual);
                    Check(Same(expected, actual), $"сортировка «{name}», массив №{k + 1}");
                }
            }
        }

        // ---------- Бинарные алгоритмы против линейных ----------

        private static void TestRandomAgainstLinear()
        {
            var rnd = new Random(2026);
            for (int t = 0; t < 200; t++)
            {
                int[] arr = ArrayUtils.GenerateRandom(rnd, rnd.Next(1, ArrayUtils.N + 1));
                int[] sorted = ArrayUtils.Copy(arr);
                Sorts.Quick(sorted);

                bool ok = Searches.MinMaxSorted(sorted) == Searches.MinMaxLinear(arr);
                for (int x = ArrayUtils.MinValue - 1; x <= ArrayUtils.MaxValue + 1 && ok; x++)
                {
                    ok &= Searches.CountLessBinary(sorted, x) == Searches.CountLessLinear(arr, x);
                    ok &= Searches.CountGreaterBinary(sorted, x) == Searches.CountGreaterLinear(arr, x);

                    int bin = Searches.Binary(sorted, x);
                    ok &= (bin >= 0) == (Searches.Linear(arr, x) >= 0);
                    ok &= bin < 0 || sorted[bin] == x;

                    ok &= string.Join(",", Searches.IndicesOfSorted(sorted, x))
                       == string.Join(",", Searches.IndicesOfLinear(sorted, x));
                }
                Check(ok, $"случайный массив №{t + 1}: бинарные и линейные результаты совпадают");
            }
        }

        // ---------- Инверсия ----------

        private static void TestReverse()
        {
            int[] arr = { 3, -1, 2, 7 };
            int[] r = ArrayUtils.Copy(arr);
            IndividualTask.Reverse(r);
            Check(Same(r, new[] { 7, 2, -1, 3 }), "пример из отчёта");
            IndividualTask.Reverse(r);
            Check(Same(r, arr), "двойная инверсия возвращает исходный массив");

            int[] odd = { 1, 2, 3 };
            IndividualTask.Reverse(odd);
            Check(Same(odd, new[] { 3, 2, 1 }), "нечётная длина: центральный элемент на месте");

            int[] one = { 5 };
            IndividualTask.Reverse(one);
            Check(one[0] == 5, "один элемент");

            int[] empty = Array.Empty<int>();
            IndividualTask.Reverse(empty);
            Check(empty.Length == 0, "пустой массив");
        }

        // ---------- Вспомогательные ----------

        private static int[] Ascending(int n)
        {
            int[] a = new int[n];
            for (int i = 0; i < n; i++) a[i] = i - n / 2;
            return a;
        }

        private static int[] Descending(int n)
        {
            int[] a = new int[n];
            for (int i = 0; i < n; i++) a[i] = n / 2 - i;
            return a;
        }

        private static bool Same(int[] a, int[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }
    }
}

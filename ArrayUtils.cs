using System;
using System.Text;

namespace ArraysLab
{
    /// <summary>Создание, ввод и вывод массивов.</summary>
    public static class ArrayUtils
    {
        public const int N = 100;
        public const int MinValue = -99;
        public const int MaxValue = 99;

        /// <summary>Массив размера n со случайными значениями в [MinValue, MaxValue].</summary>
        public static int[] GenerateRandom(Random rnd, int n = N)
        {
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
                arr[i] = rnd.Next(MinValue, MaxValue + 1); // верхняя граница не включается
            return arr;
        }

        /// <summary>Ручной ввод: размер, затем элементы через пробел (можно в несколько строк).</summary>
        public static int[] ReadFromUser()
        {
            int n = InputHelper.ReadInt($"Размер массива (1..{N}): ", 1, N);
            int[] arr = new int[n];
            int filled = 0;

            Console.WriteLine($"Введите {n} целых чисел от {MinValue} до {MaxValue} через пробел:");
            while (filled < n)
            {
                string? line = Console.ReadLine();
                if (line == null) break;

                foreach (string token in line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (filled == n) break;
                    if (int.TryParse(token, out int value) && value >= MinValue && value <= MaxValue)
                        arr[filled++] = value;
                    else
                        Console.WriteLine($"  Пропущено «{token}»: нужно целое число от {MinValue} до {MaxValue}.");
                }

                if (filled < n)
                    Console.WriteLine($"  Введено {filled} из {n}, продолжайте:");
            }
            return arr;
        }

        public static void Print(int[] arr, int perLine = 10)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < arr.Length; i++)
            {
                sb.Append(arr[i].ToString().PadLeft(4));
                if ((i + 1) % perLine == 0 || i == arr.Length - 1)
                    sb.AppendLine();
            }
            Console.Write(sb.ToString());
        }

        public static int[] Copy(int[] arr)
        {
            int[] copy = new int[arr.Length];
            Array.Copy(arr, copy, arr.Length);
            return copy;
        }

        public static bool IsSorted(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
                if (arr[i - 1] > arr[i]) return false;
            return true;
        }

        public static void Swap(int[] arr, int i, int j)
        {
            int tmp = arr[i];
            arr[i] = arr[j];
            arr[j] = tmp;
        }
    }
}

using System;
using System.Collections.Generic;

namespace ArraysLab
{
    /// <summary>Поиск и подсчёт элементов.</summary>
    public static class Searches
    {
        /// <summary>Min и max в неотсортированном массиве за один проход. Массив должен быть непустым.</summary>
        public static (int Min, int Max) MinMaxLinear(int[] arr)
        {
            if (arr.Length == 0)
                throw new ArgumentException("Массив не должен быть пустым.", nameof(arr));

            int min = arr[0], max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min) min = arr[i];
                else if (arr[i] > max) max = arr[i];
            }
            return (min, max);
        }

        /// <summary>Min и max в отсортированном массиве: первый и последний элементы, O(1). Массив должен быть непустым.</summary>
        public static (int Min, int Max) MinMaxSorted(int[] sorted)
        {
            if (sorted.Length == 0)
                throw new ArgumentException("Массив не должен быть пустым.", nameof(sorted));

            return (sorted[0], sorted[sorted.Length - 1]);
        }

        /// <summary>Все индексы элементов, равных value (линейный проход).</summary>
        public static List<int> IndicesOfLinear(int[] arr, int value)
        {
            var result = new List<int>();
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] == value) result.Add(i);
            return result;
        }

        /// <summary>
        /// Все индексы value в отсортированном массиве: равные элементы стоят подряд,
        /// поэтому достаточно найти границы диапазона бинарным поиском.
        /// </summary>
        public static List<int> IndicesOfSorted(int[] sorted, int value)
        {
            int from = LowerBound(sorted, value);
            int to = UpperBound(sorted, value);
            var result = new List<int>(to - from);
            for (int i = from; i < to; i++) result.Add(i);
            return result;
        }

        /// <summary>Первый индекс, где sorted[i] &gt;= value (или Length).</summary>
        public static int LowerBound(int[] sorted, int value)
        {
            int lo = 0, hi = sorted.Length;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (sorted[mid] < value) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

        /// <summary>Первый индекс, где sorted[i] &gt; value (или Length).</summary>
        public static int UpperBound(int[] sorted, int value)
        {
            int lo = 0, hi = sorted.Length;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (sorted[mid] <= value) lo = mid + 1;
                else hi = mid;
            }
            return lo;
        }

        // Количество элементов < a: индекс первого элемента >= a
        public static int CountLessBinary(int[] sorted, int a) => LowerBound(sorted, a);

        // Количество элементов > b: всё правее последнего элемента <= b
        public static int CountGreaterBinary(int[] sorted, int b) => sorted.Length - UpperBound(sorted, b);

        public static int CountLessLinear(int[] arr, int a)
        {
            int count = 0;
            foreach (int x in arr) if (x < a) count++;
            return count;
        }

        public static int CountGreaterLinear(int[] arr, int b)
        {
            int count = 0;
            foreach (int x in arr) if (x > b) count++;
            return count;
        }

        /// <summary>Бинарный поиск: индекс value или -1. Работает только на отсортированном массиве.</summary>
        public static int Binary(int[] sorted, int value)
        {
            int lo = 0, hi = sorted.Length - 1;
            while (lo <= hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (sorted[mid] == value) return mid;
                if (sorted[mid] < value) lo = mid + 1;
                else hi = mid - 1;
            }
            return -1;
        }

        /// <summary>Линейный поиск: индекс первого вхождения или -1.</summary>
        public static int Linear(int[] arr, int value)
        {
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] == value) return i;
            return -1;
        }
    }
}

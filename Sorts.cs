namespace ArraysLab
{
    /// <summary>Сортировки по возрастанию, реализованные вручную (на месте).</summary>
    public static class Sorts
    {
        // ---------- O(n^2) ----------

        /// <summary>Пузырьковая: соседние пары, выход, если за проход не было обменов.</summary>
        public static void Bubble(int[] arr)
        {
            int n = arr.Length;
            for (int pass = 0; pass < n - 1; pass++)
            {
                bool swapped = false;
                for (int i = 0; i < n - 1 - pass; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        ArrayUtils.Swap(arr, i, i + 1);
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        /// <summary>Вставками: каждый элемент сдвигается влево на своё место.</summary>
        public static void Insertion(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        /// <summary>Выбором: ищем минимум в неотсортированной части и ставим в начало.</summary>
        public static void Selection(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                    if (arr[j] < arr[minIdx]) minIdx = j;

                if (minIdx != i)
                    ArrayUtils.Swap(arr, i, minIdx);
            }
        }

        /// <summary>Шейкерная: пузырёк попеременно слева направо и справа налево.</summary>
        public static void Cocktail(int[] arr)
        {
            int left = 0;
            int right = arr.Length - 1;
            bool swapped = true;

            while (swapped && left < right)
            {
                swapped = false;
                for (int i = left; i < right; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        ArrayUtils.Swap(arr, i, i + 1);
                        swapped = true;
                    }
                }
                right--;

                for (int i = right; i > left; i--)
                {
                    if (arr[i - 1] > arr[i])
                    {
                        ArrayUtils.Swap(arr, i - 1, i);
                        swapped = true;
                    }
                }
                left++;
            }
        }

        // ---------- O(n log n) ----------

        /// <summary>Быстрая сортировка (разбиение Хоара, опорный — средний элемент).</summary>
        public static void Quick(int[] arr)
        {
            if (arr.Length > 1)
                QuickRange(arr, 0, arr.Length - 1);
        }

        private static void QuickRange(int[] arr, int lo, int hi)
        {
            while (lo < hi)
            {
                int p = Partition(arr, lo, hi);

                // Рекурсия в меньшую часть, цикл — по большей: глубина стека O(log n)
                if (p - lo < hi - p)
                {
                    QuickRange(arr, lo, p);
                    lo = p + 1;
                }
                else
                {
                    QuickRange(arr, p + 1, hi);
                    hi = p;
                }
            }
        }

        private static int Partition(int[] arr, int lo, int hi)
        {
            int pivot = arr[lo + (hi - lo) / 2];
            int i = lo - 1;
            int j = hi + 1;

            while (true)
            {
                do i++; while (arr[i] < pivot);
                do j--; while (arr[j] > pivot);
                if (i >= j) return j;
                ArrayUtils.Swap(arr, i, j);
            }
        }
    }
}

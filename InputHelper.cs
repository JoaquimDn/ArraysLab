using System;

namespace ArraysLab
{
    /// <summary>Безопасный ввод чисел с повтором при ошибке.</summary>
    public static class InputHelper
    {
        public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string? line = Console.ReadLine();
                if (line == null)
                    throw new InvalidOperationException("Ввод закрыт.");

                if (int.TryParse(line.Trim(), out int value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"  Нужно целое число от {min} до {max}.");
            }
        }
    }
}

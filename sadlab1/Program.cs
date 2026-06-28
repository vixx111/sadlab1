using System;

class Program
{
    static void Swap(ref int e1, ref int e2)
    {
        var temp = e1;
        e1 = e2;
        e2 = temp;
    }

    static int[] ShakerSort(int[] array)
    {
        int left = 0;
        int right = array.Length - 1;

        while (left < right)
        {
            int lastSwapIndex = left;

            for (int i = left; i < right; i++)
            {
                if (array[i] > array[i + 1])
                {
                    Swap(ref array[i], ref array[i + 1]);
                    lastSwapIndex = i;
                }
            }

            right = lastSwapIndex;

            if (left >= right) break;

            lastSwapIndex = right;

            for (int i = right; i > left; i--)
            {
                if (array[i - 1] > array[i])
                {
                    Swap(ref array[i - 1], ref array[i]);
                    lastSwapIndex = i;
                }
            }

            left = lastSwapIndex;
        }

        return array;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Шейкерная сортировка (оптимизированная версия)");
        Console.Write("Введите элементы массива: ");
        var parts = Console.ReadLine().Split(new[] { " ", ",", ";" }, StringSplitOptions.RemoveEmptyEntries);
        var array = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            array[i] = Convert.ToInt32(parts[i]);
        }

        Console.WriteLine("Отсортированный массив: {0}", string.Join(", ", ShakerSort(array)));
        Console.ReadLine();
    }
}
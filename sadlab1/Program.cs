using System;

class Program
{
    bool SwapIfNeeded(int[] array, int i, int j)
    {
        if (array[i] > array[j])
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
            return true;
        }
        return false;
    }

    int LeftToRightPass(int[] array, int left, int right)
    {
        int lastSwap = left;
        for (int i = left; i < right; i++)
        {
            if (SwapIfNeeded(array, i, i + 1))
                lastSwap = i;
        }
        return lastSwap;
    }

    int RightToLeftPass(int[] array, int left, int right)
    {
        int lastSwap = right;
        for (int i = right; i > left; i--)
        {
            if (SwapIfNeeded(array, i - 1, i))
                lastSwap = i;
        }
        return lastSwap;
    }

    int[] ShakerSort(int[] array)
    {
        int left = 0;
        int right = array.Length - 1;

        while (left < right)
        {
            right = LeftToRightPass(array, left, right);
            if (left >= right) break;
            left = RightToLeftPass(array, left, right);
        }

        return array;
    }

    int[] ReadArray()
    {
        Console.Write("Введите элементы массива: ");
        string[] parts = Console.ReadLine().Split(new[] { " ", ",", ";" }, StringSplitOptions.RemoveEmptyEntries);
        int[] array = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
            array[i] = Convert.ToInt32(parts[i]);
        return array;
    }

    Program Run()
    {
        Console.WriteLine("Шейкерная сортировка");
        int[] array = ReadArray();
        Console.WriteLine("Отсортированный массив: " + string.Join(", ", ShakerSort(array)));
        Console.ReadLine();
        return this;
    }

    static void Main()
    {
        new Program().Run();
    }
}
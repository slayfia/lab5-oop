using System;

class Program
{
    // Метод для генерації масиву випадкових чисел
    static int[] GenerateArray(int size, int minValue = 10, int maxValue = 100)
    {
        Random rand = new Random();
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
            array[i] = rand.Next(minValue, maxValue + 1);
        return array;
    }

    // Метод сортування вставками
    static void InsertionSort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            int key = array[i];
            int j = i - 1;
            while (j >= 0 && array[j] > key)
            {
                array[j + 1] = array[j];
                j--;
            }
            array[j + 1] = key;
        }
    }

    // Метод для виводу масиву
    static void PrintArray(int[] array)
    {
        foreach (int num in array)
            Console.Write(num + " ");
        Console.WriteLine();
    }

    // Метод підрахунку кількості входжень ключа
    static int CountOccurrences(int[] array, int key)
    {
        int count = 0;
        foreach (int num in array)
            if (num == key)
                count++;
        return count;
    }

    // Метод бінарного пошуку
    static int BinarySearch(int[] array, int key)
    {
        int left = 0;
        int right = array.Length - 1;
        while (left <= right)
        {
            int mid = (left + right) / 2;
            if (array[mid] == key)
                return mid; // знайдено
            else if (array[mid] < key)
                left = mid + 1;
            else
                right = mid - 1;
        }
        return -1; // не знайдено
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть номер студента у журналі (K): ");
        int K = int.Parse(Console.ReadLine());

        int N = (int)(20 + 0.6 * K);
        Console.WriteLine($"Розмір масиву N = {N}");

        int[] array = GenerateArray(N);
        Console.WriteLine("\nПочатковий масив:");
        PrintArray(array);

        InsertionSort(array);
        Console.WriteLine("\nВідсортований масив (вставками):");
        PrintArray(array);

        Console.Write("\nВведіть ключове значення для пошуку: ");
        int key = int.Parse(Console.ReadLine());

        int count = CountOccurrences(array, key);
        Console.WriteLine($"Кількість входжень значення {key} = {count}");

        int index = BinarySearch(array, key);
        if (index != -1)
            Console.WriteLine($"Значення {key} знайдено на позиції {index + 1} (у відсортованому масиві).");
        else
            Console.WriteLine($"Значення {key} не знайдено в масиві.");

        Console.WriteLine("\nРоботу завершено.");
    }
}

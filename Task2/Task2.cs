using System;

class Task2
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());
        double[] arr = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"arr[{i}] = ");
            arr[i] = double.Parse(Console.ReadLine());
        }

        int minIndex = 0;
        int maxIndex = 0;

        for (int i = 1; i < n; i++)
        {
            if (arr[i] < arr[minIndex]) minIndex = i;
            if (arr[i] > arr[maxIndex]) maxIndex = i;
        }

        if (maxIndex > minIndex)
        {
            Console.WriteLine("Максимальний елемент зустрічається пізніше мінімального");
        }

        int start = Math.Min(minIndex, maxIndex) + 1;
        int end = Math.Max(minIndex, maxIndex);
        double sum = 0;

        for (int i = start; i < end; i++)
        {
            sum += arr[i];
        }

        Console.WriteLine($"Сума елементів між ними: {sum}");
    }
}
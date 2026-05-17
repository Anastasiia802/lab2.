using System;

class Task1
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

        Console.Write("Введіть початок інтервалу A: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Введіть кінець інтервалу B: ");
        double b = double.Parse(Console.ReadLine());

        double sum = 0;
        for (int i = 0; i < n; i++)
        {
            if (arr[i] >= a && arr[i] <= b)
            {
                sum += arr[i];
            }
        }

        Console.WriteLine($"Сума: {sum}");
    }
}
using System;

class Task4
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Кількість рядків n = ");
        int n = int.Parse(Console.ReadLine());
        int[][] jagged = new int[n][];
        int maxCols = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Кількість елементів у рядку {i}: ");
            int m = int.Parse(Console.ReadLine());
            jagged[i] = new int[m];

            if (m > maxCols) maxCols = m;

            for (int j = 0; j < m; j++)
            {
                Console.Write($"jagged[{i}][{j}] = ");
                jagged[i][j] = int.Parse(Console.ReadLine());
            }
        }

        int[] result = new int[maxCols];
        for (int i = 0; i < maxCols; i++)
        {
            result[i] = -1;
        }

        for (int j = 0; j < maxCols; j++)
        {
            for (int i = 0; i < n; i++)
            {
                if (j < jagged[i].Length)
                {
                    if (jagged[i][j] % 2 != 0)
                    {
                        result[j] = i;
                    }
                }
            }
        }

        Console.WriteLine("Номери рядків з останнім непарним елементом для кожного стовпця:");
        for (int j = 0; j < maxCols; j++)
        {
            Console.WriteLine($"Стовпець {j}: {(result[j] != -1 ? result[j].ToString() : "Не знайдено")}");
        }
    }
}
using System;

class Program
{
    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
        Task7();
        Task8();
    }

    // 1.
    static void Task1()
    {
        int n = 5;
        int sum = 0;

        for (int i = 1; i <= n; i++)
        {
            sum += i * (i + 1);
        }

        Console.WriteLine("Сумма: " + sum);
    }

    // 2. 
    static void Task2()
    {
        int n = 8;
        int result = 1;

        for (int i = n; i >= 1; i -= 2)
        {
            result *= i;
        }

        Console.WriteLine("n!! = " + result);
    }

    // 3.
    static void Task3()
    {
        int a = 1;
        int b = 1000;

        for (int i = a; i <= b; i++)
        {
            int temp = i;
            int sum = 0;

            while (temp > 0)
            {
                int digit = temp % 10;
                sum += digit * digit * digit;
                temp /= 10;
            }

            if (sum == i)
            {
                Console.WriteLine(i);
            }
        }
    }

    // 4. 
    static void Task4()
    {
        int a = 200;
        int b = 300;

        for (int i = a; i <= b; i++)
        {
            for (int j = i + 1; j <= b; j++)
            {
                if (SumOfDivisors(i) == j && SumOfDivisors(j) == i)
                {
                    Console.WriteLine($"{i} и {j}");
                }
            }
        }
    }

    static int SumOfDivisors(int n)
    {
        int sum = 0;
        for (int i = 1; i <= n / 2; i++)
        {
            if (n % i == 0)
                sum += i;
        }
        return sum;
    }

    // 5. 
    static void Task5()
    {
        int x = 2;
        int n = 5;
        int result = 1;

        for (int i = 1; i <= n; i++)
        {
            result *= x;
        }

        Console.WriteLine("x^n = " + result);
    }

    // 6. 
    static void Task6()
    {
        for (int i = 0; i <= 999999; i++)
        {
            int num = i;
            int sum1 = 0, sum2 = 0;

            for (int j = 0; j < 3; j++)
            {
                sum2 += num % 10;
                num /= 10;
            }

            for (int j = 0; j < 3; j++)
            {
                sum1 += num % 10;
                num /= 10;
            }

            if (sum1 == sum2)
            {
                Console.WriteLine(i.ToString("D6"));
            }
        }
    }

    // 7.
    static void Task7()
    {
        int n = 10;

        if (n <= 2)
        {
            Console.WriteLine(1);
            return;
        }

        int a = 1;
        int b = 1;
        int c = 0;

        for (int i = 3; i <= n; i++)
        {
            c = a + b;
            a = b;
            b = c;
        }

        Console.WriteLine("F(n) = " + c);
    }

    // 8.
    static void Task8()
    {
        int x = 2;
        int y = 1;

        for (int i = 2; i <= 10; i++)
        {
            y = y * x + i;
        }

        y = y * x + 11;

        Console.WriteLine("y = " + y);
    }
}

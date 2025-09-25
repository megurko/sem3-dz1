using System;

namespace CycleTasks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ЗАДАЧИ НА ОРГАНИЗАЦИЮ ЦИКЛОВ ===");
            
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
            Task6();
            Task7();
            Task8();
            Task9();
            Task10();
            Task11();
            Task12();
            Task13();
            Task14();
            Task15();
            Task16();
            Task17();
            Task18();
            Task19();
            Task20();
            Task21();
            Task22();
            Task23();
            
            Console.WriteLine("\nВсе задачи выполнены!");
            Console.ReadKey();
        }

        // 1. Вычислить s = 2 + 5 + 8 + ... + 35
        static void Task1()
        {
            Console.WriteLine("\n--- Задача 1 ---");
            int s = 0;
            for (int i = 2; i <= 35; i += 3)
            {
                s += i;
            }
            Console.WriteLine($"s = 2 + 5 + 8 + ... + 35 = {s}");
        }

        // 2. Вычислить s = 1 + 1/2 + 1/3 + ... + 1/10
        static void Task2()
        {
            Console.WriteLine("\n--- Задача 2 ---");
            double s = 0;
            for (int i = 1; i <= 10; i++)
            {
                s += 1.0 / i;
            }
            Console.WriteLine($"s = 1 + 1/2 + 1/3 + ... + 1/10 = {s:F4}");
        }

        // 3. Вычислить s = 2/3 + 4/5 + 6/7 + ... + 112/113
        static void Task3()
        {
            Console.WriteLine("\n--- Задача 3 ---");
            double s = 0;
            for (int i = 2; i <= 112; i += 2)
            {
                s += (double)i / (i + 1);
            }
            Console.WriteLine($"s = 2/3 + 4/5 + ... + 112/113 = {s:F4}");
        }

        // 4. Вычислить s = cos(x) + cos(2x)/x + cos(3x)/(x^2) + ... + cos(9x)/(x^8)
        static void Task4()
        {
            Console.WriteLine("\n--- Задача 4 ---");
            Console.Write("Введите x (x ≠ 0): ");
            double x = double.Parse(Console.ReadLine());
            
            if (x == 0)
            {
                Console.WriteLine("Ошибка: x не может быть равен 0");
                return;
            }

            double s = 0;
            for (int i = 1; i <= 9; i++)
            {
                s += Math.Cos(i * x) / Math.Pow(x, i - 1);
            }
            Console.WriteLine($"s = {s:F4}");
        }

        // 5. Сумма квадратов 10 членов арифметической прогрессии
        static void Task5()
        {
            Console.WriteLine("\n--- Задача 5 ---");
            Console.Write("Введите p: ");
            double p = double.Parse(Console.ReadLine());
            Console.Write("Введите h: ");
            double h = double.Parse(Console.ReadLine());

            double s = 0;
            for (int i = 0; i < 10; i++)
            {
                double term = p + i * h;
                s += term * term;
            }
            Console.WriteLine($"s = p² + (p+h)² + ... + (p+9h)² = {s:F2}");
        }

        // 6. Таблица функции y(x) = 0.5x² - 7x
        static void Task6()
        {
            Console.WriteLine("\n--- Задача 6 ---");
            Console.WriteLine("x\t\ty(x)");
            Console.WriteLine("-------------------");
            
            for (double x = -4; x <= 4; x += 0.5)
            {
                double y = 0.5 * x * x - 7 * x;
                Console.WriteLine($"{x,5:F1}\t\t{y,8:F2}");
            }
        }

        // 7. Факториал числа 6
        static void Task7()
        {
            Console.WriteLine("\n--- Задача 7 ---");
            long factorial = 1;
            for (int i = 1; i <= 6; i++)
            {
                factorial *= i;
            }
            Console.WriteLine($"6! = {factorial}");
        }

        // 8. Сумма факториалов 1! + 2! + ... + 6!
        static void Task8()
        {
            Console.WriteLine("\n--- Задача 8 ---");
            long sum = 0;
            long factorial = 1;
            
            for (int i = 1; i <= 6; i++)
            {
                factorial *= i;
                sum += factorial;
            }
            Console.WriteLine($"1! + 2! + ... + 6! = {sum}");
        }

        // 9. s = (-1)¹·5¹/1! + (-1)²·5²/2! + ... + (-1)⁶·5⁶/6!
        static void Task9()
        {
            Console.WriteLine("\n--- Задача 9 ---");
            double s = 0;
            long factorial = 1;
            
            for (int i = 1; i <= 6; i++)
            {
                factorial *= i;
                double term = Math.Pow(-1, i) * Math.Pow(5, i) / factorial;
                s += term;
            }
            Console.WriteLine($"s = {s:F4}");
        }

        // 10. Возвести число 3 в 7-ю степень
        static void Task10()
        {
            Console.WriteLine("\n--- Задача 10 ---");
            int result = 1;
            for (int i = 0; i < 7; i++)
            {
                result *= 3;
            }
            Console.WriteLine($"3^7 = {result}");
        }

        // 11. Напечатать последовательности
        static void Task11()
        {
            Console.WriteLine("\n--- Задача 11 ---");
            Console.Write("1 2 3 4 5 6: ");
            for (int i = 1; i <= 6; i++)
            {
                Console.Write(i + " ");
            }
            
            Console.Write("\n5 5 5 5 5 5: ");
            for (int i = 1; i <= 6; i++)
            {
                Console.Write("5 ");
            }
            Console.WriteLine();
        }

        // 12. s = 1 + 1/x + 1/x² + ... + 1/x¹⁰
        static void Task12()
        {
            Console.WriteLine("\n--- Задача 12 ---");
            Console.Write("Введите x (x ≠ 0): ");
            double x = double.Parse(Console.ReadLine());
            
            if (x == 0)
            {
                Console.WriteLine("Ошибка: x не может быть равен 0");
                return;
            }

            double s = 0;
            for (int i = 0; i <= 10; i++)
            {
                s += 1.0 / Math.Pow(x, i);
            }
            Console.WriteLine($"s = 1 + 1/x + 1/x² + ... + 1/x¹⁰ = {s:F4}");
        }

        // 13. Таблица значений функции (пример: y = x² + 1)
        static void Task13()
        {
            Console.WriteLine("\n--- Задача 13 ---");
            Console.WriteLine("Таблица функции y = x² + 1");
            Console.WriteLine("x\t\ty(x)");
            Console.WriteLine("-------------------");
            
            for (double x = -1.5; x <= 1.5; x += 0.1)
            {
                double y = x * x + 1; // Пример функции
                Console.WriteLine($"{x,5:F1}\t\t{y,8:F2}");
            }
        }

        // 14. 8 первых членов последовательности Фибоначчи
        static void Task14()
        {
            Console.WriteLine("\n--- Задача 14 ---");
            Console.Write("Последовательность Фибоначчи: ");
            
            int a = 1, b = 1;
            Console.Write(a + " " + b + " ");
            
            for (int i = 3; i <= 8; i++)
            {
                int next = a + b;
                Console.Write(next + " ");
                a = b;
                b = next;
            }
            Console.WriteLine();
        }

        // 15. 5-й член последовательности дробей
        static void Task15()
        {
            Console.WriteLine("\n--- Задача 15 ---");
            double numerator1 = 1, denominator1 = 1; // 1/1
            double numerator2 = 2, denominator2 = 1; // 2/1
            double numerator3 = 0, denominator3 = 0;
            
            for (int i = 3; i <= 5; i++)
            {
                numerator3 = numerator1 + numerator2;
                denominator3 = denominator1 + denominator2;
                numerator1 = numerator2;
                denominator1 = denominator2;
                numerator2 = numerator3;
                denominator2 = denominator3;
            }
            Console.WriteLine($"5-й член последовательности: {numerator3}/{denominator3} = {numerator3/denominator3:F4}");
        }

        // 16. Задача о шахматной доске
        static void Task16()
        {
            Console.WriteLine("\n--- Задача 16 ---");
            ulong totalGrains = 0;
            ulong grainsOnCell = 1;
            
            for (int cell = 1; cell <= 64; cell++)
            {
                totalGrains += grainsOnCell;
                grainsOnCell *= 2;
            }
            
            double grams = totalGrains / 15.0;
            Console.WriteLine($"Общее количество зёрен: {totalGrains}");
            Console.WriteLine($"В граммах: {grams:F0} г");
        }

        // 17. Расстояние до горизонта с разной высоты
        static void Task17()
        {
            Console.WriteLine("\n--- Задача 17 ---");
            const double R = 6350; // радиус Земли в км
            
            Console.WriteLine("Высота (км)\tРасстояние до горизонта (км)");
            Console.WriteLine("----------------------------------------");
            
            for (int h = 1; h <= 10; h++)
            {
                double distance = Math.Sqrt((R + h) * (R + h) - R * R);
                Console.WriteLine($"{h,5}\t\t{distance,15:F2}");
            }
        }

        // 18. Деление амёбы
        static void Task18()
        {
            Console.WriteLine("\n--- Задача 18 ---");
            int cells = 10; // начальное количество
            
            Console.WriteLine("Время (ч)\tКоличество клеток");
            Console.WriteLine("-----------------------------");
            
            for (int hours = 3; hours <= 24; hours += 3)
            {
                Console.WriteLine($"{hours,5}\t\t{cells,10}");
                cells *= 2; // каждые 3 часа количество удваивается
            }
        }

        // 19. Сумма кубов от 1³ до n³
        static void Task19()
        {
            Console.WriteLine("\n--- Задача 19 ---");
            Console.Write("Введите n: ");
            int n = int.Parse(Console.ReadLine());
            
            long sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += (long)i * i * i;
            }
            Console.WriteLine($"1³ + 2³ + ... + {n}³ = {sum}");
        }

        // 20. Треугольник из звёздочек
        static void Task20()
        {
            Console.WriteLine("\n--- Задача 20 ---");
            Console.Write("Введите высоту треугольника H: ");
            int H = int.Parse(Console.ReadLine());
            
            for (int i = 1; i <= H; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        // 21. Наибольшая степень двойки, не превышающая M
        static void Task21()
        {
            Console.WriteLine("\n--- Задача 21 ---");
            Console.Write("Введите M: ");
            int M = int.Parse(Console.ReadLine());
            
            int power = 1;
            while (power * 2 <= M)
            {
                power *= 2;
            }
            Console.WriteLine($"Наибольшая степень двойки ≤ {M}: {power}");
        }

        // 22. Сумма квадратов первых N нечётных чисел
        static void Task22()
        {
            Console.WriteLine("\n--- Задача 22 ---");
            Console.Write("Введите N: ");
            int N = int.Parse(Console.ReadLine());
            
            long sum = 0;
            int oddNumber = 1;
            
            for (int i = 1; i <= N; i++)
            {
                sum += (long)oddNumber * oddNumber;
                oddNumber += 2;
            }
            Console.WriteLine($"Сумма квадратов первых {N} нечётных чисел: {sum}");
        }

        // 23. Табулирование функции f(x) = sin(x)
        static void Task23()
        {
            Console.WriteLine("\n--- Задача 23 ---");
            Console.WriteLine("x\t\tsin(x)");
            Console.WriteLine("-------------------");
            
            double step = Math.PI / 6;
            for (double x = 0; x <= Math.PI + 0.001; x += step) // +0.001 для избежания ошибок округления
            {
                double y = Math.Sin(x);
                Console.WriteLine($"{x,5:F2}\t\t{y,8:F2}");
            }
        }
    }
}
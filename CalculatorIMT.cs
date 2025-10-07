using System;

namespace BMICalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Вывод заголовка программы
            Console.WriteLine("-- Калькулятор Индекса массы Тела (ИМТ) --");
            Console.WriteLine();

            // Запрос веса у пользователя
            Console.WriteLine("Введите ваш вес в килограммах:");
            double weight = Convert.ToDouble(Console.ReadLine());

            // Запрос роста у пользователя
            Console.WriteLine("Введите ваш рост в метрах (например, 1.75):");
            double height = Convert.ToDouble(Console.ReadLine());

            // Расчет индекса массы тела по формуле
            double bmi = weight / (height * height);

            // Определение категории ИМТ
            string category = GetBMICategory(bmi);

            Console.WriteLine();
            Console.WriteLine("-- Ваш результат --");

            // Вывод результата с использованием интерполяции строк
            Console.WriteLine($"При весе {weight} кг и росте {height} м, ваш ИМТ составляет: {bmi:F2}");
            Console.WriteLine($"Категория: {category}");

            // Ожидание нажатия клавиши перед закрытием консоли
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static string GetBMICategory(double bmi)
        {
            if (bmi < 16)
                return "Выраженный дефицит массы тела";
            else if (bmi < 18.5)
                return "Недостаточная масса тела";
            else if (bmi < 25)
                return "Нормальная масса тела";
            else if (bmi < 30)
                return "Избыточная масса тела (предожирение)";
            else if (bmi < 35)
                return "Ожирение 1 степени";
            else if (bmi < 40)
                return "Ожирение 2 степени";
            else
                return "Ожирение 3 степени";
        }
    }
}
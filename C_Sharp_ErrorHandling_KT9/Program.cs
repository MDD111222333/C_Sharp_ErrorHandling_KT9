using System;
using System.Collections.Generic;

namespace C_Sharp_ErrorHandling_KT9
{
    class Program
    {
        static void Main(string[] args)
        {
            OrderProcessor processor = new OrderProcessor();

            while (true)
            {
                try
                {
                    Console.WriteLine("=== Контрольная точка №9 — Обработка заказов ===");
                    Console.WriteLine("1. Запустить обработку тестового набора данных");
                    Console.WriteLine("2. Выход");
                    Console.Write("Выберите действие: ");
                    string? choice = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(choice) || choice.Trim().ToLower() == "stop" || choice == "2")
                    {
                        break;
                    }

                    if (choice == "1")
                    {
                        List<string> testData = new List<string>
                        {
                            "ORDER001;150.50;3",
                            "плохая строка",
                            "ORDER002;-10;1",
                            "ORDER003;200;2"
                        };

                        processor.ProcessOrders(testData);
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор. Попробуйте снова.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Критическая ошибка: {ex.Message}");
                }
            }
        }
    }
}
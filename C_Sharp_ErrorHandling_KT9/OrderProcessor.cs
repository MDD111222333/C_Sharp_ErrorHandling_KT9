using OrderProcessor_Demo;
using System;
using System.Collections.Generic;

namespace C_Sharp_ErrorHandling_KT9
{
    public class OrderProcessor
    {
        public void ProcessOrders(List<string> rawOrders)
        {
            int totalProcessed = 0;
            int successful = 0;
            int skipped = 0;

            foreach (var line in rawOrders)
            {
                totalProcessed++;
                try
                {
                    string[] parts = line.Split(';');
                    if (parts.Length != 3)
                    {
                        Console.WriteLine($"Предупреждение [Неверный формат]: '{line}' — пропущено.");
                        skipped++;
                        continue;
                    }

                    if (!decimal.TryParse(parts[1], out decimal price) || !int.TryParse(parts[2], out int quantity))
                    {
                        Console.WriteLine($"Предупреждение [Ошибка парсинга]: '{line}' — пропущено.");
                        skipped++;
                        continue;
                    }

                    if (price < 0 || quantity < 0)
                    {
                        throw new OrderProcessingException($"Цена или количество не могут быть отрицательными. Строка: '{line}' (цена: {price}, количество: {quantity})");
                    }

                    Console.WriteLine($"Заказ обработан успешно: ID = {parts[0]}, Цена = {price}, Количество = {quantity}");
                    successful++;
                }
                catch (OrderProcessingException ex) when (ex.Message.Contains("цена") || ex.Message.Contains("Цена"))
                {
                    Console.WriteLine($"Поймано OrderProcessingException (фильтр 'цена'): {ex.Message}");
                    skipped++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Общая ошибка: {ex.Message}");
                    skipped++;
                }
            }

            Console.WriteLine("\n=== Итоговая сводка ===");
            Console.WriteLine($"Обработано: {totalProcessed}, успешно: {successful}, пропущено: {skipped}\n");
        }
    }
}
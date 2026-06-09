using System;
using System.IO;
using System.Text;

namespace Lab7_Task2
{
    class Program
    {
        // Маркер для порожньої комірки
        const int Empty = int.MinValue;
        const int TableSize = 20;

        static void Main(string[] args)
        {
            // Встановлюємо кодування UTF-8 для правильного відображення кирилиці
            Console.OutputEncoding = Encoding.UTF8;

            string inputFile = "input_numbers.txt";
            string outputFile = "output_task2.txt";

            // Генерація тестового файлу, якщо він не існує
            GenerateTestFileIfNotExists(inputFile);

            int[] hashTable = new int[TableSize];
            InitializeTable(hashTable);

            StringWriter outputLog = new StringWriter();
            outputLog.WriteLine("--- Завдання 2: Хешування чисел з файлу ---");

            // Зчитування чисел з файлу та побудова хеш-таблиці
            try
            {
                string[] fileLines = File.ReadAllLines(inputFile);
                outputLog.WriteLine("Прочитані числа з файлу:");

                foreach (string line in fileLines)
                {
                    if (int.TryParse(line, out int number))
                    {
                        outputLog.Write($"{number} ");
                        Insert(hashTable, number);
                    }
                }
                outputLog.WriteLine("\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка читання файлу: {ex.Message}");
                return;
            }

            // Виведення стану хеш-таблиці
            outputLog.WriteLine(PrintTable(hashTable));

            // Демонстрація пошуку та підрахунку порівнянь
            int searchTarget1 = 42; // Число, яке є у згенерованому файлі
            int searchTarget2 = 99; // Число, якого немає

            outputLog.WriteLine(PerformSearch(hashTable, searchTarget1));
            outputLog.WriteLine(PerformSearch(hashTable, searchTarget2));

            // Виведення результатів
            string finalOutput = outputLog.ToString();
            Console.WriteLine(finalOutput);
            File.WriteAllText(outputFile, finalOutput);
            Console.WriteLine($"\n[Звіт збережено у файл {outputFile}]");
        }

        // Процедура: Ініціалізація масиву порожніми значеннями
        static void InitializeTable(int[] table)
        {
            for (int i = 0; i < table.Length; i++)
            {
                table[i] = Empty;
            }
        }

        // Процедура: Хеш-функція (залишок від ділення)
        static int GetHash(int key)
        {
            return Math.Abs(key) % TableSize;
        }

        // Процедура: Вставлення елемента (Закрите хешування / Лінійне зондування)
        static void Insert(int[] table, int key)
        {
            int index = GetHash(key);
            int startIndex = index;

            // Пошук вільного місця
            while (table[index] != Empty)
            {
                index = (index + 1) % TableSize;
                if (index == startIndex) return; // Таблиця заповнена
            }
            table[index] = key;
        }

        // Функція: Пошук з підрахунком порівнянь
        static string PerformSearch(int[] table, int key)
        {
            int index = GetHash(key);
            int startIndex = index;
            int comparisons = 0;
            bool found = false;

            while (table[index] != Empty)
            {
                comparisons++;
                if (table[index] == key)
                {
                    found = true;
                    break;
                }
                index = (index + 1) % TableSize;

                // Якщо пройшли все коло і повернулись на старт
                if (index == startIndex) break;
            }

            // Якщо ми зупинились на Empty, ми все одно зробили 1 порівняння з Empty
            if (!found && table[index] == Empty) comparisons++;

            string result = found ? "ЗНАЙДЕНО" : "НЕ ЗНАЙДЕНО";
            return $"Пошук числа {key,3}: {result}. Кількість порівнянь: {comparisons}";
        }

        // Процедура: Форматування таблиці для виводу
        static string PrintTable(int[] table)
        {
            StringWriter sw = new StringWriter();
            sw.WriteLine("--- Вміст хеш-таблиці ---");
            for (int i = 0; i < table.Length; i++)
            {
                string val = table[i] == Empty ? "-" : table[i].ToString();
                sw.WriteLine($"Індекс {i,2}: {val}");
            }
            return sw.ToString();
        }

        // Допоміжна процедура для створення тестових даних
        static void GenerateTestFileIfNotExists(string path)
        {
            if (!File.Exists(path))
            {
                // Набір даних для перевірки колізій (наприклад, 12 і 32 дають однаковий хеш % 20)
                int[] dummyData = { 15, 42, 8, 12, 32, 52, 7, 18 };
                File.WriteAllLines(path, Array.ConvertAll(dummyData, x => x.ToString()));
            }
        }
    }
}
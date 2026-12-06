using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.Helper
{
    public class ConsoleHelper
    {
        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Hiba: A mező nem lehet üres!");
            }
        }

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    return value;
                }
                Console.WriteLine("Hiba: Érvényes egész számot adj meg!");
            }
        }

        public static int? ReadOptionalInt(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }
            if (int.TryParse(input, out int value))
            {
                return value;
            }
            return null;
        }

        public static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
                {
                    return date;    
                }
                Console.WriteLine("Hiba: Érvényes dátumot adj meg (pl. 2026-10-15)!");
            }
        }

        public static T ReadEnum<T>(string prompt) where T : struct, Enum
        {
            var values = Enum.GetValues<T>();
            Console.WriteLine(prompt);
            for (int i = 0; i < values.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {values[i]}");
            }
            while (true)
            {
                int choice = ReadInt("Választás (sorszám): ");
                if (choice >= 1 && choice <= values.Length)
                {
                    return values[choice - 1];
                }
                Console.WriteLine("Hiba: Érvénytelen sorszám!");
            }
        }

        public static void Pause()
        {
            Console.WriteLine("\nNyomj Entert a folytatáshoz...");
            Console.ReadLine();
        }
    }
}

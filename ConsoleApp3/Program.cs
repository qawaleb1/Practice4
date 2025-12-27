using Practice4;
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите путь к файлу: ");
        string filePath = Console.ReadLine().Trim();
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Ошибка: файл не найден!");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filePath);
            string className = Path.GetFileNameWithoutExtension(filePath);
            List<FieldInfo> fields = FileParcer.Parse(lines);
            string generatedCode = ClassGenerator.Generate(className, fields);
            Console.WriteLine(generatedCode);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}
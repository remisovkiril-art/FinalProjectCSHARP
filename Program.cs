using Dictionaries.Dict;
using Dictionaries.Serv;
using Dictionaries.Services;
using Microsoft.Extensions.Logging;
using System;
class Program
{
    static void Main()
    {
        var logServ = new LogServ();
        var logger = logServ.Logger;
        Console.WriteLine("Выберите тип словаря:");
        Console.WriteLine("1 Англо-Украинский");
        Console.WriteLine("2 Украино-Английский");
        DictBase dict;
        var type = Console.ReadLine();
        if (type == "2")
            dict = new UkrEng();
        else
            dict = new EngUkr();
        var fileServ = new FileServ();
        while (true)
        {
            Console.WriteLine("\nМЕНЮ");
            Console.WriteLine("1 Добавить слово");
            Console.WriteLine("2 Найти перевод");
            Console.WriteLine("3 Удалить слово");
            Console.WriteLine("4 Экспорт слова");
            Console.WriteLine("5 Сохранить словарь");
            Console.WriteLine("6 Загрузить словарь");
            Console.WriteLine("0 Выход");
            Console.Write("Выбор: ");
            var c = Console.ReadLine();
            if (c == "1")
            {
                Console.Write("Введите слово: ");
                var w = Console.ReadLine();
                Console.Write("Введите перевод: ");
                var t = Console.ReadLine();
                dict.AddWord(w, t);
                Console.WriteLine("Слово добавлено.");
                logger.LogInformation("Word added");
            }
            if (c == "2")
            {
                Console.Write("Введите слово: ");
                var w = Console.ReadLine();
                var res = dict.Search(w);
                if (res.Count == 0)
                    Console.WriteLine("Слово не найдено.");
                else
                {
                    Console.WriteLine("Переводы:");
                    foreach (var t in res)
                        Console.WriteLine("- " + t);
                }
            }
            if (c == "3")
            {
                Console.Write("Введите слово для удаления: ");
                var w = Console.ReadLine();
                dict.RemoveWord(w);
                Console.WriteLine("Слово удалено.");
                logger.LogInformation("Word removed");
            }
            if (c == "4")
            {
                Console.Write("Введите слово для экспорта: ");
                var w = Console.ReadLine();
                var tr = dict.Search(w);
                if (tr.Count == 0)
                {
                    Console.WriteLine("Слово не найдено.");
                }
                else
                {
                    fileServ.ExportWord(w, tr);
                    Console.WriteLine("Экспорт выполнен в файл export.txt");
                    logger.LogInformation("Word exported");
                }
            }
            if (c == "5")
            {
                fileServ.Save(dict.GetAll());
                Console.WriteLine("Словарь сохранён.");
                logger.LogInformation("Saved");
            }
            if (c == "6")
            {
                dict.SetAll(fileServ.Load());
                Console.WriteLine("Словарь загружен.");
                logger.LogInformation("Loaded");
            }
            if (c == "0")
            {
                Console.WriteLine("Выход из программы.");
                break;
            }
        }
    }
}
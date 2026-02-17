using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUI
{
    internal class Program
    {
        enum TypeSql
        {
            NVARCHAR,
            INT
        }
        private static readonly IDataBase dataBase = new DataBase();

        private static readonly DataBaseService _dataBaseService = new DataBaseService(dataBase);

        static async Task Main(string[] args)
        {
            var operation = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[DarkOrange]Программа запущена.Выберите операцию над данными[/]")
                .AddChoices("Создать таблицу","Добавить","Просмотреть","Изменить","Удалить"));

            //котреж для сохранение переменных в switch 
            //var tuple = (table:"",column:"",age:0);
            switch(operation)
            {
                case "Создать таблицу":
                {
                    var table1 = new Dictionary<string, object>();

                    AnsiConsole.MarkupLine($"Выбрана операция [green]{operation}[/]");

                    var table = AnsiConsole.Ask<string>("Введите название таблицы:");
                    var size = AnsiConsole.Ask<int>("Введите количество колонок:");

                    for (int i = 0; i< size;i++)
                    {
                        var column = AnsiConsole.Ask<string>("Введите название столбца");
                        var value = AnsiConsole.Prompt(new SelectionPrompt<string>()
                        .Title("Выберите тип данных")
                        .AddChoices($"{TypeSql.NVARCHAR}", $"{TypeSql.INT}"));

                        table1.Add(column, value);
                        //заглушки для проверки
                        Type type = value.GetType();
                        AnsiConsole.Markup(type.Name);
                    }
                   
                    //await _dataBaseService.GetTable(table, column[size]);
                    break;
                }
                case "Добавить":
                {
                    AnsiConsole.MarkupLine($"Выбрана операция [green]{operation}[/]");

                    var name = AnsiConsole.Ask<string>("Введите название:");
                    var age = AnsiConsole.Ask<int>("Введите возраст:");

                    await _dataBaseService.GetInsert(name, age);
                    break;
                }
                case "Просмотреть":
                {
                    AnsiConsole.MarkupLine($"Выбрана операция [green]{operation}[/]");

                    await _dataBaseService.GetUsers();
                    break;
                }
                case "Изменить":
                {
                    AnsiConsole.MarkupLine($"Выбрана операция [green]{operation}[/]");

                    await _dataBaseService.GetUsers();

                    var id = AnsiConsole.Ask<int>("Введите id:");
                    var name = AnsiConsole.Ask<string>("Введите название:");
                    var age = AnsiConsole.Ask<int>("Введите возраст пользователя:");

                    await _dataBaseService.Update(id, name, age);
                    break;
                }
                case "Удалить":
                {
                    AnsiConsole.MarkupLine($"Выбрана операция [green]{operation}[/]");

                    var id = AnsiConsole.Ask<int>("Введите id:");

                    await _dataBaseService.Delete(id);
                    await _dataBaseService.GetUsers();
                    break;
                }
            }
            Console.ReadLine();
        }
    }
}

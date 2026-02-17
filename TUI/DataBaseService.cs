using Spectre.Console;
using System.Threading.Tasks;

namespace TUI
{
    public interface IDataBaseService
    {
        Task GetTable(string nameTable, string nameColum);
        Task GetInsert(string nameColum, int age);
        Task GetUsers();
        Task Delete(int id);
    }
    public class DataBaseService : IDataBaseService
    {
        private readonly IDataBase _dataBase;

        public DataBaseService(IDataBase dataBase)
        {
            _dataBase = dataBase;
        }

        public async Task GetTable(string nameTable, string nameColum)
        {
            await AnsiConsole.Status().StartAsync("Выполнение команды", async ctx =>
            { 
                await _dataBase.CreateTable(nameTable,nameColum);
            });
            AnsiConsole.MarkupLine($"[Green]Успешно добавлена таблица:[/] {nameTable}");
        }
        public async Task GetInsert(string nameColum,int age)
        {
            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Star)
                .SpinnerStyle(Style.Parse("red"))
                .StartAsync("Выполнение команды", async ctx =>
            {
                await _dataBase.AddRecord(nameColum,age);
            });
            AnsiConsole.MarkupLine($"[Green]Успешно добавлена запись:[/]");
        }
        public async Task GetUsers()
        {
            await AnsiConsole.Status().StartAsync("Выполнение команды", async ctx =>
            {
                await _dataBase.OutputUser();
            });
            AnsiConsole.MarkupLine($"[Green]Успешно вывелась таблица:[/]");
        }
        public async Task Update(int id, string name, int age)
        {
            await AnsiConsole.Status().StartAsync("Выполнение команды", async ctx =>
            {
                await _dataBase.UpdateUser(id,name,age);
            });
            AnsiConsole.MarkupLine($"[Green]Успешно обновлена запись:[/]{id}");
        }
        public async Task Delete(int id)
        {
            await AnsiConsole.Status().StartAsync("Выполнение команды", async ctx =>
            {
                await _dataBase.DeleteUser(id);
            });
            AnsiConsole.MarkupLine($"[Green]Успешно удалена запись:[/]{id}");
        }
    }
}

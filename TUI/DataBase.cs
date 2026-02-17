using Spectre.Console;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace TUI
{
    public interface IDataBase
    {
        Task CreateTable(string nameTable, string nameColum);
        Task AddRecord(string name, int age);
        Task OutputUser();
        Task UpdateUser(int id, string name, int age);
        Task DeleteUser(int id);
    }
    public class DataBase : IDataBase
    {   //инкапсуляция
        private string ConnectionString => $"Server=(localdb)\\MSSQLLocalDB;Database={NameDB};Trusted_Connection=True;";
        private string NameDB = "TUI";

        //public async Task CreateDataBase(string name)
        //{
            
        //    //sqlconnection отвечает за подключение
        //    using (SqlConnection connection = new SqlConnection(ConnectionString))
        //    {
        //        await connection.OpenAsync();

        //        try
        //        {
        //            AnsiConsole.MarkupLine($"Open sql {connection.ClientConnectionId}");
        //            //sqlcommand отвечает за обработку sql запросов
        //            SqlCommand command = new SqlCommand($"CREATE DATABASE {name}", connection);

        //            await command.ExecuteNonQueryAsync();
                    
        //            NameDB = name;
        //        }
        //        catch (DbException ex)
        //        {
        //            AnsiConsole.MarkupLine($"No BD on create {ex.Message}");
        //        }
        //    }
        //}
        public async Task CreateTable(string nameTable, string nameColum)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();

                SqlCommand command = new SqlCommand($"", connection); 
                await command.ExecuteNonQueryAsync();
            }
        }
        public async Task AddRecord(string name,int age)
        {
            string exec = "dbo.InsertTable";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();

                SqlCommand command = new SqlCommand(exec, connection);

                command.CommandType = CommandType.StoredProcedure;

                SqlParameter paramName = new SqlParameter
                {
                    ParameterName = "@nameUser",
                    Value = name
                };
                command.Parameters.Add(paramName);
                SqlParameter paramAge = new SqlParameter
                {
                    ParameterName = "@ageUser",
                    Value = age
                };
                command.Parameters.Add(paramAge);

                await command.ExecuteNonQueryAsync();
            }
        }
        public async Task OutputUser()
        {
            string exec = "dbo.OutputUser";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();

                SqlCommand command = new SqlCommand(exec,connection);

                //указываем тип хранимая процедура
                command.CommandType = CommandType.StoredProcedure;

                using(SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    if(reader.HasRows)
                    {
                    //выводит название столбцов таблицы
                    AnsiConsole.MarkupLine($"{reader.GetName(0)}\t{reader.GetName(1)}\t{reader.GetName(2)}");
                        while (await reader.ReadAsync())
                        {
                            int id = reader.GetInt32(0);
                            string name = reader.GetString(1);
                            int age = reader.GetInt32(2);

                            AnsiConsole.MarkupLine($"{id}\t{name}\t{age}");
                        }
                        //for(; await  reader.ReadAsync();)
                        //{
                        //    int id = reader.GetInt32(0);
                        //    string name = reader.GetString(1);
                        //    int age = reader.GetInt32(2);

                        //    AnsiConsole.MarkupLine($"{id}\t{name}\t{age}");
                        //}
                    }
                }
            }
        }
        public async Task UpdateUser(int id, string name,int age)
        {
            string exec = "dbo.UpdateUser";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(exec, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                
                    command.Parameters.Add("@Id_user",SqlDbType.Int).Value = id;
                    command.Parameters.Add("@name", SqlDbType.NVarChar).Value = name;
                    command.Parameters.Add("@age", SqlDbType.Int).Value = age;

                    await command.ExecuteNonQueryAsync();
                } 
            }
        }
        public async Task DeleteUser(int id)
        {
            string f = "";
            string exec = "dbo.DeleteUser";

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(exec,connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@Id_user", SqlDbType.Int).Value = id;
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}

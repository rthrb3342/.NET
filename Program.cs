using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using HelloWorld.Models;
using HelloWorld.Data;
using Microsoft.Extensions.Configuration;

namespace HelloWorld
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IConfiguration config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();
            DapperC dapper = new DapperC(config);
            DataContextEF ef = new DataContextEF(config);
            Computer computer = new Computer()
            {
                Motherboard = "Z790",
                CPUCores = 16,
                HasWifi = true,
                HasLTE = false,
                ReleaseDate = DateTime.Now,
                Price = 10000.00m,
                VideoCard = "RTX 4060"
            };
            // Insere um registro na tabela Computer
            string sql = @"INSERT INTO TutorialAppSchema.Computer (
                Motherboard,
                CPUCores,
                HasWifi,
                HasLTE,
                ReleaseDate,
                Price,
                VideoCard
                ) VALUES ('" + computer.Motherboard
                + "','" + computer.CPUCores
                + "','" + (computer.HasWifi ? 1 : 0)
                + "','" + (computer.HasLTE ? 1 : 0)
                + "','" + computer.ReleaseDate.ToString("yyyy-MM-dd")
                + "','" + computer.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
                + "','" + computer.VideoCard +
                "')";

            // File.WriteAllText("log.txt", "\n" + sql + "\n"); 

            using StreamWriter file = new("log.txt", append: true);
            file.WriteLine("\n" + sql + "\n");

            file.Close();
            
            System.Console.WriteLine(File.ReadAllText("log.txt"));
        }
    }
}
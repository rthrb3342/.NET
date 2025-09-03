// using System.Data;
// using Dapper;
// using Microsoft.Data.SqlClient;
// using HelloWorld.Models;
// using HelloWorld.Data;

// namespace HelloWorld
// {
//     public class Program
//     {
//         public static void Main(string[] args)
//         {
//             DapperC dapper = new DapperC();


//             List<Bikes> bikes = new List<Bikes>();

//             System.Console.WriteLine("Quantas motos deseja cadastrar?");
//             int qtdBikes = int.Parse(Console.ReadLine()!);
//             for (int i = 0; i < qtdBikes; i++)
//             {
//                 Bikes bike = new Bikes();

//                 System.Console.WriteLine($"Digite a marca da moto {i + 1}:");
//                 bike.Brand = Console.ReadLine();

//                 System.Console.WriteLine($"Digite o modelo da moto {i + 1}:");
//                 bike.Model = Console.ReadLine();

//                 System.Console.WriteLine($"Digite o ano da moto {i + 1}:");
//                 bike.BikeYear = int.Parse(Console.ReadLine()!);

//                 System.Console.WriteLine($"Digite a cilindrada da moto {i + 1}:");
//                 bike.CubicMeter = decimal.Parse(Console.ReadLine()!);

//                 System.Console.WriteLine($"Digite o torque da moto {i + 1}:");
//                 bike.Torque = decimal.Parse(Console.ReadLine()!);

//                 System.Console.WriteLine($"Digite o preço da moto {i + 1}:");
//                 bike.Price = decimal.Parse(Console.ReadLine()!);

//                 System.Console.WriteLine($"Digite a data de lançamento da moto {i + 1} (dd/mm/aaaa):");
//                 bike.ReleaseDate = DateTime.Parse(Console.ReadLine()!);

//                 System.Console.WriteLine($"A moto {i + 1} é elétrica? (s/n):");
//                 string isElectricInput = Console.ReadLine()!.ToLower();
//                 bool IsElectric = isElectricInput == "s" || isElectricInput == "sim";
//                 bike.IsElectric = IsElectric;
//                 bikes.Add(bike);

//                 string sql1 = @"INSERT INTO TutorialAppSchema.Bikes (
//                 CubicMeter,
//                 Torque,
//                 Brand,
//                 Model,
//                 Price,
//                 BikeYear,
//                 ReleaseDate,
//                 Eletric
//                 ) VALUES ('" + bike.CubicMeter.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
//                 + "','" + bike.Torque.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
//                 + "','" + bike.Brand
//                 + "','" + bike.Model
//                 + "','" + bike.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
//                 + "','" + bike.BikeYear
//                 + "','" + bike.ReleaseDate.ToString("dd/MM/yyyy")
//                 + "','" + (bike.IsElectric ? 1 : 0) +
//                 "')";
//                 int rowsAffected1 = dapper.ExecuteSQLWithRows(sql1);
//                 System.Console.WriteLine($"{rowsAffected1} linha(s) inserida(s)");

//                 System.Console.WriteLine("-------------");

//             }

//             System.Console.WriteLine();

//             System.Console.WriteLine("Motos cadastradas:");
//             foreach (Bikes bike in bikes)
//             {
//                string selectBikeSQL = @"SELECT BikeID,
//                     CubicMeter,
//                     Torque,
//                     Brand,
//                     Model,
//                     Price,
//                     BikeYear,
//                     ReleaseDate,
//                     Eletric
//                 FROM TutorialAppSchema.Bikes
//                 WHERE Brand = @Brand AND Model = @Model AND BikeYear = @BikeYear";

//                 Bikes registeredBike = dapper.SingleLoadData<Bikes>(selectBikeSQL.Replace("@Brand", $"'{bike.Brand}'").Replace("@Model", $"'{bike.Model}'").Replace("@BikeYear", bike.BikeYear.ToString()));
                
//                 System.Console.WriteLine(registeredBike);
//                 System.Console.WriteLine("-------------");
//             }


























            // string connectionString = "Server=localhost;Database=Nano;TrustServerCertificate=true;Trusted_Connection=True;";

                // IDbConnection dbConnection = new SqlConnection(connectionString);
                // string SQLCommand = "SELECT GETDATE()";

                // DateTime rightNow = dbConnection.QuerySingle<DateTime>(SQLCommand);
                // System.Console.WriteLine(rightNow);

            //     Computer computer = new Computer()
            // {
            //     Motherboard = "Z790",
            //     CPUCores = 16,
            //     HasWifi = true,
            //     HasLTE = false,
            //     ReleaseDate = DateTime.Now,
            //     Price = 10000.00m,
            //     VideoCard = "RTX 4060"
            // };
            // // Insere um registro na tabela Computer
            // string sql = @"INSERT INTO TutorialAppSchema.Computer (
            //     Motherboard,
            //     CPUCores,
            //     HasWifi,
            //     HasLTE,
            //     ReleaseDate,
            //     Price,
            //     VideoCard
            //     ) VALUES ('" + computer.Motherboard
            //     + "','" + computer.CPUCores
            //     + "','" + (computer.HasWifi ? 1 : 0)
            //     + "','" + (computer.HasLTE ? 1 : 0)
            //     + "','" + computer.ReleaseDate.ToString("yyyy-MM-dd")
            //     + "','" + computer.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
            //     + "','" + computer.VideoCard +
            //     "')";

            // System.Console.WriteLine(sql);

            // int rowsAffected = dbConnection.Execute(sql);
            // System.Console.WriteLine($"{rowsAffected} linha(s) inserida(s)");


            // // Deleta o registro que foi inserido
            // // string deleteSQL = "DELETE FROM TutorialAppSchema.Computer WHERE Motherboard = @Motherboard";
            // // int rowsDeleted = dbConnection.Execute(deleteSQL, new { Motherboard = computer.Motherboard });
            // // System.Console.WriteLine($"{rowsDeleted} linha(s) deletada(s)");
            // // System.Console.WriteLine("-------------");


            // string selectSQL = @"SELECT Motherboard,
            //     Computer.CPUCores,
            //     Computer.HasWifi,
            //     Computer.HasLTE,
            //     Computer.ReleaseDate,
            //     Computer.Price,
            //     Computer.VideoCard
            // FROM TutorialAppSchema.Computer";
            // IEnumerable<Computer> computers = dbConnection.Query<Computer>(selectSQL);

            // foreach (Computer singleComputer in computers)
            // {
            //     System.Console.WriteLine("-------------");
            //     System.Console.WriteLine(singleComputer);
            // }
//         }
//     }
// }
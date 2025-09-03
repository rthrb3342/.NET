namespace HelloWorld.Models;

internal class Bikes
{
    public int BikeID { get; set; }
    public decimal CubicMeter { get; set; }
    public decimal Torque { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public decimal Price { get; set; }
    public int BikeYear { get; set; }
    public DateTime ReleaseDate { get; set; }
    public bool IsElectric { get; set; }

    public Bikes() { }

    public Bikes(decimal cubicMeter, decimal torque, string brand, string model, decimal price, int bikeYear, DateTime releaseDate, bool isElectric)
    {
        CubicMeter = cubicMeter;
        Torque = torque;
        Brand = brand;
        Model = model;
        Price = price;
        BikeYear = bikeYear;
        ReleaseDate = releaseDate;
        IsElectric = isElectric;
    }

    public override string ToString()
    {
        return $"Marca: {Brand}\n" +
            $"Modelo: {Model}\n" +
            $"Ano: {BikeYear}\n" +
            $"CC: {CubicMeter}\n" +
            $"Torque: {Torque}\n" +
            $"Preço: {Price}\n" +
            $"É elétrica: {IsElectric}\n" +
            $"Data de lançamento: {ReleaseDate.ToString("dd/MM/yyyy")}";
    }
}
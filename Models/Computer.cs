namespace HelloWorld.Models;
 public class Computer
{
    public int ComputerID { get; set; }
    public string? Motherboard { get; set; }
    public int CPUCores { get; set; }
    public bool HasWifi { get; set; }
    public bool HasLTE { get; set; }
    public DateTime ReleaseDate { get; set; }
    public decimal Price { get; set; }
    public string VideoCard { get; set; }

    //Se houver erro de valor nullable, criar um construtor definindo o valor padrão e alterar a propriedade para não nullable com ?
    public Computer()
    {
        if (VideoCard == null)
        {
            VideoCard = "";
        }
    }

    public override string ToString()
    {
        return $"Preço: {Price}\n" +
            $"Placa mãe: {Motherboard}\n" +
            $"{CPUCores} núcleos\n" +
            $"possui Wi-Fi: {HasWifi}\n" +
            $"possui rede móvel: {HasLTE}\n" +
            $"Data de lançamento: {ReleaseDate.ToString("dd/MM/yyyy")}\n" +
            $"GPU: {VideoCard}";
    }
}
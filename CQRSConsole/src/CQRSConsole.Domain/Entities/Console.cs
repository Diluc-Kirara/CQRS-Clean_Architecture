namespace CQRSConsole.Domain.Entities;

public class Console
{
    public long Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public DateTime ReleaseDate { get; set; }
    public decimal Price { get; set; }
    public string Storage { get; set; }
    public string Color { get; set; }
    public double Weight { get; set; }
    public string Warranty { get; set; }
    public bool ControllerIncluded { get; set; }
    public string Resolution { get; set; }
}
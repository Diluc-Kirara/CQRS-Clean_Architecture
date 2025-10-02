namespace CQRSToy.Domain.Entities;

public class Toy
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Brand { get; set; }
    public string Type { get; set; }
    public decimal Price { get; set; }
    public string AgeGroup { get; set; }
    public string Material { get; set; }
    public string Color { get; set; }
    public double Weight { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Warranty { get; set; }
}
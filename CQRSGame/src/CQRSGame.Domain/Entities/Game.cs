namespace CQRSGame.Domain.Entities;

public class Game
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public string Platform { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Developer { get; set; }
    public string Publisher { get; set; }
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public string Mode { get; set; }
    public string Language { get; set; }
}
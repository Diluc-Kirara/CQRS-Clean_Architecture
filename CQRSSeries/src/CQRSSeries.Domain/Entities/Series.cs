namespace CQRSSeries.Domain.Entities;

public class Series
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int SeasonsCount { get; set; }
    public int EpisodesCount { get; set; }
    public string Director { get; set; }
    public string Writer { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Language { get; set; }
    public double Rating { get; set; }
    public string Country { get; set; }
}
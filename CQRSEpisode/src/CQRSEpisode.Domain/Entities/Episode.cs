namespace CQRSEpisode.Domain.Entities;

public class Episode
{
    public long Id { get; set; }
    public string Title { get; set; }
    public int Number { get; set; }
    public int Season { get; set; }
    public string ShowName { get; set; }
    public string Director { get; set; }
    public string Writer { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Duration { get; set; }
    public double Rating { get; set; }
    public string Description { get; set; }
}
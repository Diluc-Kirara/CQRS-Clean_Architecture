namespace CQRSStory.Domain.Entities;

public class Story
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public string Language { get; set; }
    public int CharactersCount { get; set; }
    public int Chapters { get; set; }
    public DateTime PublishedDate { get; set; }
    public string Summary { get; set; }
    public double Rating { get; set; }
    public string Type { get; set; }
}
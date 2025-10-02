namespace CQRSVillain.Domain.Entities;

public class Villain
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Alias { get; set; }
    public string Power { get; set; }
    public string Weakness { get; set; }
    public string Origin { get; set; }
    public string Team { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public string Costume { get; set; }
    public string Weapon { get; set; }
}
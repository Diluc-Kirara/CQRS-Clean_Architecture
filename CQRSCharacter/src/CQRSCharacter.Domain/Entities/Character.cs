namespace CQRSCharacter.Domain.Entities;

public class Character
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public string Role { get; set; }
    public string Story { get; set; }
    public string Abilities { get; set; }
    public string Weaknesses { get; set; }
    public string Origin { get; set; }
    public string Weapon { get; set; }
    public int PowerLevel { get; set; }
}
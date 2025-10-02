namespace CQRSGift.Domain.Entities;

public class Gift
{
    public int GiftId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Type { get; set; }
    public string Occasion { get; set; }
    public string Sender { get; set; }
    public string Receiver { get; set; }
    public DateTime DateGiven { get; set; }
    public string Notes { get; set; }
    public string Store { get; set; }
}
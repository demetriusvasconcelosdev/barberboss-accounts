public sealed record Payment(string Title,DateOnly Date,decimal Amount,string Payment)
{
    public bool Valid() => !string.IsNullOrWhiteSpace(Title) && (Amount>0 && !string.IsNullOrWhiteSpace(Payment));
}

public sealed record Payment(string Title,DateOnly Date,decimal Amount,[property: System.Text.Json.Serialization.JsonPropertyName("payment")] string Method)
{
    public bool Valid() => !string.IsNullOrWhiteSpace(Title) && (Amount>0 && !string.IsNullOrWhiteSpace(Method));
}

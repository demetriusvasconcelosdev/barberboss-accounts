using System.Collections.Concurrent;

public sealed class MemoryRecords : IRecords
{
    private readonly ConcurrentDictionary<Guid, Payment> records = new();
    public KeyValuePair<Guid, Payment>[] ToArray() => records.ToArray();
    public IEnumerable<Payment> Values => records.Values;
    public bool TryGetValue(Guid id, out Payment? value) => records.TryGetValue(id, out value);
    public Guid Add(Payment value)
    {
        if (!value.Valid()) throw new ArgumentException("Invalid record");
        var id = Guid.NewGuid();
        records[id] = value;
        return id;
    }
    public bool TryUpdate(Guid id, Payment value, Payment? previous) =>
        previous is not null && value.Valid() && records.TryUpdate(id, value, previous);
    public bool Remove(Guid id) => records.TryRemove(id, out _);
}

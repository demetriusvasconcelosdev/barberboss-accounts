public interface IRecords
{
    KeyValuePair<Guid, Payment>[] ToArray();
    IEnumerable<Payment> Values { get; }
    bool TryGetValue(Guid id, out Payment? value);
    Guid Add(Payment value);
    bool TryUpdate(Guid id, Payment value, Payment? previous);
    bool Remove(Guid id);
}

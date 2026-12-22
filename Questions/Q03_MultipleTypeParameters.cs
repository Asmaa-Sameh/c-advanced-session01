namespace Assignment_10_ADVC_01;

// Q3: Multiple type parameters
public class Entry<TKey, TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }

    public Entry(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

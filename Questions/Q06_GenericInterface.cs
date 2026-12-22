using System.Collections.Generic;

namespace Assignment_10_ADVC_01;

// Q6: Generic interface
public interface IDataStore<T>
{
    void Insert(T value);
    T Find(int id);
    bool Remove(int id);
}

public class NameStore : IDataStore<string>
{
    private readonly Dictionary<int, string> records = new Dictionary<int, string>();
    private int nextId = 1;

    public void Insert(string value)
    {
        records[nextId] = value;
        nextId++;
    }

    public string Find(int id)
    {
        return records.TryGetValue(id, out string? value) ? value : default!;
    }

    public bool Remove(int id)
    {
        return records.Remove(id);
    }
}

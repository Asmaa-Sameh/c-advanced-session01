using System.Collections.Generic;

namespace Assignment_10_ADVC_01;

// Q14: SafeList<T>
public class GuardedList<T>
{
    private readonly List<T> values = new List<T>();

    public void Add(T value)
    {
        values.Add(value);
    }

    public T GetAt(int index)
    {
        if (index < 0 || index >= values.Count)
            return default!;

        return values[index];
    }
}

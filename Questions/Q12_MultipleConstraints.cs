using System;

namespace Assignment_10_ADVC_01;

// Q12: Multiple constraints
public class Record : IComparable<Record>
{
    public int Number { get; set; }

    public Record()
    {
    }

    public int CompareTo(Record? other)
    {
        if (other == null)
            return 1;

        return Number.CompareTo(other.Number);
    }
}

public class RecordManager<T>
    where T : class, IComparable<T>, new()
{
    public T Make()
    {
        return new T();
    }

    public T Larger(T first, T second)
    {
        return first.CompareTo(second) >= 0 ? first : second;
    }
}

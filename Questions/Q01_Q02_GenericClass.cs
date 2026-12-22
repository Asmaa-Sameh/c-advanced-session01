namespace Assignment_10_ADVC_01;

// Q1-Q2: Generic class with Add and Get
public class Storage<T>
{
    private T storedValue = default!;

    public void Add(T value)
    {
        storedValue = value;
    }

    public T Get()
    {
        return storedValue;
    }
}

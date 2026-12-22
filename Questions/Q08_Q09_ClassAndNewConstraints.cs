namespace Assignment_10_ADVC_01;

// Q8: class constraint
public class ObjectSlot<T> where T : class
{
    public T? Data { get; set; }
}

// Q9: new() constraint
public class ObjectCreator<T> where T : new()
{
    public T Build()
    {
        return new T();
    }
}

public class Customer
{
    public string Name { get; set; } = "New customer";

    public Customer()
    {
    }
}

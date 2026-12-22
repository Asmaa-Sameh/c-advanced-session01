using System;

namespace Assignment_10_ADVC_01;

// Q19: Inheriting from a generic class
public class DataService<T>
{
    public void Store(T data)
    {
        Console.WriteLine("Stored: " + data);
    }
}

public class CustomerService : DataService<Customer>
{
}

public class SpecializedService<T> : DataService<T>
{
}

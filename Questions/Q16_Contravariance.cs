using System;

namespace Assignment_10_ADVC_01;

// Q16: Contravariance
public interface IHandler<in T>
{
    void Process(T value);
}

public class VehicleHandler : IHandler<Vehicle>
{
    public void Process(Vehicle value)
    {
        Console.WriteLine("Processing vehicle.");
    }
}

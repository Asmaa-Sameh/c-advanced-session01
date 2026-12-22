using System;

namespace Assignment_10_ADVC_01;

// Q11: Base class constraint
public class Vehicle
{
    public void Move()
    {
        Console.WriteLine("Vehicle is moving.");
    }
}

public class Car : Vehicle
{
}

public class VehicleController<T> where T : Vehicle
{
    public void Start(T vehicle)
    {
        vehicle.Move();
    }
}

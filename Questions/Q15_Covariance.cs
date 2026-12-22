namespace Assignment_10_ADVC_01;

// Q15: Covariance
public interface ISource<out T>
{
    T Produce();
}

public class CarSource : ISource<Car>
{
    public Car Produce()
    {
        return new Car();
    }
}

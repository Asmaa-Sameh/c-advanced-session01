namespace Assignment_10_ADVC_01;

// Q18: Static members in generic types
public class InstanceTracker<T>
{
    public static int Total { get; private set; }

    public InstanceTracker()
    {
        Total++;
    }
}

namespace Assignment_10_ADVC_01;

// Q7: struct constraint
public class NumberSlot<T> where T : struct
{
    public T Data { get; set; }
}

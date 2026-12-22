namespace Assignment_10_ADVC_01;

// Q5: Generic maximum method
public static partial class TypeUtilities
{
    public static T Maximum<T>(T left, T right)
        where T : IComparable<T>
    {
        return left.CompareTo(right) >= 0 ? left : right;
    }
}

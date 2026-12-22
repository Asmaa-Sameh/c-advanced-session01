namespace Assignment_10_ADVC_01;

// Q4: Generic swap method
public static partial class TypeUtilities
{
    public static void Exchange<T>(ref T left, ref T right)
    {
        T temporary = left;
        left = right;
        right = temporary;
    }
}

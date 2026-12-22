#region Q1
// A generic class works with different data types and helps reuse code with type safety.
#endregion
#region Q4
// A generic method is a method that works with different data types.
static void Swap<T>(ref T a, ref T b)
{
    T temp = a;
    a = b;
    b = temp;
}
#endregion
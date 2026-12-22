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
#region Q5
static T FindMax<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b) > 0 ? a : b;
}
#endregion
#region Q7
// The struct constraint allows only non-nullable value types.
static T GetValue<T>(T value) where T : struct
{
    return value;
}
#endregion
#region Q8
// The class constraint allows only reference types.
static T GetReference<T>(T value) where T : class
{
    return value;
}
#endregion
#region Q9
// The new() constraint requires a public parameterless constructor.
static T CreateObject<T>() where T : new()
{
    return new T();
}
#endregion
#region Q10
// The interface constraint requires T to implement a specific interface.
static int Compare<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b);
}
#endregion
#region Q11
// The base class constraint requires T to be the specified base class or inherit from it.
static string GetMessage<T>(T value) where T : Exception
{
    return value.Message;
}
#endregion
#region Q12
// Multiple constraints allow T to have more than one restriction.
static T CreateInstance<T>() where T : class, new()
{
    return new T();
}
#endregion
#region Q13
// The default keyword returns the default value of a given type.
#endregion
#region Q15
// Covariance uses the out keyword to allow a derived type to be used as its base type in generic interfaces and delegates.
#endregion
#region Q16
// Contravariance uses the in keyword to allow a base type to be used in place of a derived type in generic interfaces and delegates.
#endregion
#region Q17
// Covariance uses out for output types while contravariance uses in for input types.
#endregion
#region Q18
// Each closed generic type has its own copy of static members.
#endregion
#region Testing
int a = 10, b = 20;
Swap(ref a, ref b);
Console.WriteLine($"{a}, {b}");

Console.WriteLine(FindMax(10, 20));
Console.WriteLine(GetValue(100));
Console.WriteLine(GetReference("Hello"));
Console.WriteLine(CreateObject<int>());
Console.WriteLine(Compare(10, 20));
Console.WriteLine(GetMessage(new Exception("Test")));
Console.WriteLine(CreateInstance<object>());
#endregion
#region Testing Classes
var container = new Advanced_C__1.Container<int>();
container.Add(50);
Console.WriteLine(container.Get());

var pair = new Advanced_C__1.Pair<int, string>(1, "Ahmed");
Console.WriteLine($"{pair.Key}, {pair.Value}");

var list = new Advanced_C__1.SafeList<int>();
list.Add(100);
Console.WriteLine(list.Get(0));
Console.WriteLine(list.Get(5));

var intContainer = new Advanced_C__1.IntContainer();
intContainer.Add(200);
Console.WriteLine(intContainer.Get());

var cache = new Advanced_C__1.Cache<int, string>();
cache.Add(1, "Hello", 2);
Console.WriteLine(cache.Get(1));
Console.WriteLine(cache.Contains(1));

Thread.Sleep(2500);
Console.WriteLine(cache.Contains(1));

cache.Add(2, "Test", 10);
cache.Remove(2);
Console.WriteLine(cache.Contains(2));
#endregion
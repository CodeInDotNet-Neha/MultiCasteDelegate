//multicast delegate is a delegate that can hold references to multiple methods. When the multicast delegate is invoked, it calls all the methods in its invocation list in order. In C#, multicast delegates are typically used with events, allowing multiple event handlers to be attached to a single event.
// can hold the reference pf multiple method in one signle delegates . and will calls it as per the invokation list
class Program
{
    delegate void MyDelegate(int a, int b);
    static void Main(String[] args)
    {
        
        Console.WriteLine("Multicast Delegate");
        static void Add(int a, int b)
        {
            Console.WriteLine($"Addition: {a + b}");
        }
        static void Subtract(int a, int b)
        {
            Console.WriteLine($"Subtraction: {a - b}");
        }
        MyDelegate myDelegate = new MyDelegate(Subtract);
        myDelegate += Add; // Adding Subtract method to the invocation list    
        myDelegate(10, 5); // Invoking the multicast delegate, which will call both Add and Subtract methods


    }
}
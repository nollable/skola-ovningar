namespace Övning8bInterface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var obj = new Class1();

            
            Iface1 obj1 = obj;
            Iface2 obj2 = obj;

            obj1.Run();                     // void-versionen
            Console.WriteLine(obj2.Run());  // int-versionen, skriver ut 7
        }
    }
}
namespace Övning8Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var program1 = new Program1();
            var program2 = new Program2();

            program1.Start();
            program2.Start();
            program1.Stop();
        }
    }
}

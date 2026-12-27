using Övning8aInterface;

namespace Övning8Interface
{
    internal class Program1 : IStart, IStop
    {


        public void Start()
        {
            Console.WriteLine("Nu kör vi program 1");
        }

        public void Stop()
        {
            Console.WriteLine("Nu stoppas program 1");
        }


    }
}

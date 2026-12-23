namespace C__Advanced_1st_Assignment
{
    public class PrintableDog : Animal, IPrintable
    {
        public PrintableDog()
        {
        }

        public void Print()
        {
            Console.WriteLine("Dog is printable");
        }
    }
}
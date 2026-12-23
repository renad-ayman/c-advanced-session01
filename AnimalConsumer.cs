namespace C__Advanced_1st_Assignment
{
    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item)
        {
            Console.WriteLine("Animal received");
        }
    }
}
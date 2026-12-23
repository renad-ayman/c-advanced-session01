namespace C__Advanced_1st_Assignment
{
    public interface IProducer<out T>
    {
        T GetAnimal();
    }
}
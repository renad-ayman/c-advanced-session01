namespace C__Advanced_1st_Assignment
{
    public interface IConsumer<in T>
    {
        void Consume(T item);
    }
}
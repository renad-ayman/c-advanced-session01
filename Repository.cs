namespace C__Advanced_1st_Assignment
{
    public class Repository<T>
        where T : Animal, IPrintable, new()
    {
        public T Create()
        {
            T item = new T();

            item.Eat();
            item.Print();

            return item;
        }
    }
}
namespace C__Advanced_1st_Assignment
{
    public class Container<T>
    {
        private T value;

        public void Add(T item)
        {
            value = item;
        }

        public T Get()
        {
            return value;
        }
    }
}
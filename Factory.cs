namespace C__Advanced_1st_Assignment
{
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
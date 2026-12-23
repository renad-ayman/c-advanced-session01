namespace C__Advanced_1st_Assignment
{
    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int index);
        void Delete(int index);
    }
}
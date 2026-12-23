using System;

namespace C__Advanced_1st_Assignment
{
    public class GenericRepository<T>
    {
        public void Add(T item)
        {
            Console.WriteLine("Item Added: " + item);
        }

        public T GetItem(T item)
        {
            return item;
        }
    }
}
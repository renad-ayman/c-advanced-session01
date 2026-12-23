using System;
using System.Collections.Generic;

namespace C__Advanced_1st_Assignment
{
    public class StudentRepository : IRepository<string>
    {
        private List<string> students = new List<string>();

        public void Add(string item)
        {
            students.Add(item);
        }

        public string Get(int index)
        {
            if (index >= 0 && index < students.Count)
                return students[index];

            return null;
        }

        public void Delete(int index)
        {
            if (index >= 0 && index < students.Count)
                students.RemoveAt(index);
        }
    }
}
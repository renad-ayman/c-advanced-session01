using System;

namespace C__Advanced_1st_Assignment
{
    public class GenericMethods
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public static T FindMax<T>(T a, T b)
            where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }
    }
}
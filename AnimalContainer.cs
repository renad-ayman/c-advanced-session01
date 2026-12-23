namespace C__Advanced_1st_Assignment
{
    public class AnimalContainer<T> where T : Animal
    {
        public void MakeEat(T animal)
        {
            animal.Eat();
        }
    }
}
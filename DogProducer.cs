namespace C__Advanced_1st_Assignment
{
    public class DogProducer : IProducer<Dog>
    {
        public Dog GetAnimal()
        {
            return new Dog();
        }
    }
}
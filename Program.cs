/*
Q1.What is a generic class? Why use generics?
Answer: A generic class is a class that works with different data types using a type parameter such as T. Generics are used for code reusability, type safety, reducing code duplication, and avoiding unnecessary type casting.

Q3. What are multiple type parameters?
Answer: Multiple type parameters mean using more than one generic type parameter in a class or method.For example, Pair<TKey, TValue> uses two types: one for the key and one for the value.

Q4. What is a generic method?
Answer: A generic method is a method that uses a type parameter to work with different data types without creating separate methods for each type.

Q6. What is a generic interface?
Answer: A generic interface is an interface that uses a type parameter such as T, allowing it to work with different data types while maintaining type safety.

Q7. What is the struct constraint?
Answer: The struct constraint specifies that the generic type must be a non-nullable value type, such as int, double, or bool.

Q8.What is the class constraint?
Answer: The class constraint specifies that the generic type must be a reference type, such as string or a class.

Q9.What is the new() constraint?
Answer: The new() constraint specifies that the generic type must have a public parameterless constructor.It allows creating objects using new T().

Q10.What is the interface constraint?
Answer: The interface constraint specifies that the generic type must implement a particular interface, allowing access to its methods and properties.

Q11. What is the base class constraint?
Answer: The base class constraint specifies that the generic type must inherit from a particular base class, allowing access to its members.

Q12. How do you apply multiple constraints?
Answer: Multiple constraints are applied using the where keyword, separating constraints with commas. A type can be required to inherit from a base class, implement interfaces, and have a public parameterless constructor.

Q13.What does the default keyword do in generics?
Answer: The default keyword returns the default value of a generic type.For example, int returns 0, bool returns false, and reference types return null.

Q15.What is covariance? Explain the out keyword.
Answer: Covariance allows a generic type with a derived type to be assigned to a generic type with its base type.The out keyword is used for covariance and is mainly used with output values.

Q16.What is contravariance? Explain the in keyword.
Answer: Contravariance allows a generic type with a base type to be assigned to a generic type with its derived type. The in keyword is used for contravariance and is mainly used with input values.

Q17.What is the difference between covariance and contravariance?
Answer: Covariance uses the out keyword and works with output values, allowing a derived type to be used as a base type.Contravariance uses the in keyword and works with input values, allowing a base type to be used as a derived type.

Q18.How do static members work in generic types?
Answer: Static members in generic classes belong to each constructed generic type separately. For example, Counter<int> and Counter<string> have separate static fields.

Q19.How can you inherit from a generic class?
Answer: A class can inherit from a generic class by specifying the type parameter, such as Repository<string>, or by keeping the derived class generic, such as MyRepository<T> : Repository<T>.
*/
using C__Advanced_1st_Assignment;
using System;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;

namespace C__Advanced_1st_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q2: Generic Container
            Container<int> container = new Container<int>();
            container.Add(100);
            Console.WriteLine("Container: " + container.Get());

            // Q3: Multiple Type Parameters
            Pair<int, string> pair = new Pair<int, string>(1, "Ahmed");
            Console.WriteLine("Pair: " + pair.Key + " - " + pair.Value);

            // Q4: Generic Method - Swap
            int a = 10;
            int b = 20;

            GenericMethods.Swap(ref a, ref b);
            Console.WriteLine("Swap: " + a + ", " + b);

            // Q5: Find Maximum
            Console.WriteLine("Maximum: " +
                GenericMethods.FindMax(50, 100));

            // Q6: Generic Interface
            StudentRepository studentRepo = new StudentRepository();
            studentRepo.Add("Ahmed");
            studentRepo.Add("Ali");
            Console.WriteLine("Student: " + studentRepo.Get(0));

            // Q7: Struct Constraint
            StructContainer<int> structContainer =
                new StructContainer<int>();

            structContainer.Value = 50;
            Console.WriteLine("Struct: " + structContainer.Value);

            // Q8: Class Constraint
            ClassContainer<Student> classContainer =
                new ClassContainer<Student>();

            classContainer.Value = new Student();

            // Q9: New Constraint
            Factory<Student> factory = new Factory<Student>();
            Student student = factory.Create();

            // Q10: Interface Constraint
            Printer<Document> printer = new Printer<Document>();
            printer.PrintItem(new Document());

            // Q11: Base Class Constraint
            AnimalContainer<Dog> animalContainer =
                new AnimalContainer<Dog>();

            animalContainer.MakeEat(new Dog());

            // Q12: Multiple Constraints
            Repository<PrintableDog> repository =
                new Repository<PrintableDog>();

            repository.Create();

            // Q13: Default Keyword
            int defaultInt = DefaultExample.GetDefault<int>();
            Console.WriteLine("Default: " + defaultInt);

            // Q14: SafeList
            SafeList<string> safeList = new SafeList<string>();
            safeList.Add("Hello");
            Console.WriteLine("SafeList: " + safeList.Get(0));

            // Q15: Covariance
            IProducer<Dog> dogProducer = new DogProducer();
            IProducer<Animal> animalProducer = dogProducer;

            Animal animal = animalProducer.GetAnimal();
            animal.Eat();

            // Q16: Contravariance
            IConsumer<Animal> animalConsumer = new AnimalConsumer();
            IConsumer<Dog> dogConsumer = animalConsumer;

            dogConsumer.Consume(new Dog());

            // Q18: Static Members in Generic Types
            Counter<int> counter1 = new Counter<int>();
            Counter<int> counter2 = new Counter<int>();
            Counter<string> counter3 = new Counter<string>();

            Console.WriteLine("Integer Count: " + Counter<int>.Count);
            Console.WriteLine("String Count: " + Counter<string>.Count);

            // Q19: Inheriting from Generic Class
            MyRepository<int> myRepo = new MyRepository<int>();
            myRepo.Add(500);

            StudentStringRepository stringRepo =
                new StudentStringRepository();

            stringRepo.Add("Mohamed");

            // Q20: Generic Cache
            Cache<string, string> cache =
                new Cache<string, string>();

            cache.Add("Name", "Ahmed");
            Console.WriteLine("Cache: " + cache.Get("Name"));

            cache.Add("Temporary", "Test", TimeSpan.FromSeconds(2));

            Console.WriteLine("Contains Temporary: " +
                cache.Contains("Temporary"));

            System.Threading.Thread.Sleep(2500);

            Console.WriteLine("Contains after expiration: " +
                cache.Contains("Temporary"));

            Console.WriteLine("\nProgram Finished!");
            Console.ReadKey();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Интерфейс
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Cat cat = new Cat();
            cat.Voice();
            cat.Health();
            cat.Food();

            Dog dog = new Dog();
            dog.Voice();

            Parrot parrot = new Parrot();
            parrot.Voice();
            //        Guitar guitar = new Guitar();
            //        guitar.play();
            //        guitar.play2();

            //        Piano piano = new Piano();
            //        piano.play();
        }
        //}
        //interface IPlayble
        //{
        //    void play();
        //}

        //class Guitar:IPlayble
        //{
        //    public void play()
        //    {
        //        Console.WriteLine("Брыньк-брыньк");
        //    }
        //    public void play2()
        //    {
        //        Console.WriteLine("текст");
        //    }
        //}

        //class Piano : IPlayble
        //{
        //    public void play()
        //    {
        //        Console.WriteLine("Пианино");
        //    }
        //}


        interface IAnimal
        {
            void Voice();
        }

        class Cat : IAnimal
        {
            public void Voice()
            {
                Console.WriteLine("meow meow");

            }
            public void Health()
            {

                Console.WriteLine("сколько лет живет вашe прекрасное любимое солнышко");
                int heal = int.Parse(Console.ReadLine());
                int healtime = 20 - heal;
                Console.WriteLine($"Примерное количество жизни {healtime}");
            }
            public void Food()
            {
                Console.Write("какой пол у котенка?: ");
                string gender = Console.ReadLine();
                Console.WriteLine(" сколько весит ваше золотко");
                int weight = int.Parse(Console.ReadLine());
                int eat = 2 * (30 * weight + 70);
                Console.WriteLine($" вашей кошке необходимо {eat} ккал в день");
                int water = weight * 30 - 50;
                Console.WriteLine($"вашей кошке необходимо пить {water} мл в день");
            }

        }

        class Dog : IAnimal
        {
            public void Voice()
            {
                Console.WriteLine("woof woof");
            }
        }

        class Parrot : IAnimal
        {
            public void Voice()
            {
                Console.WriteLine("Chirp Chirp ");
            }


        }

    }

}


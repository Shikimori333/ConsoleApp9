using System;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
namespace ConsoleApp9
{
    class college
    {
        public int Pupels;
        public string Adress;
        public string Name;
        public college(int pupels, string adress, string name)
        {
            Pupels = pupels;
            Adress = adress;
            Name = name;
        }
        public void Print()
        {
            Console.WriteLine($"Марка: {Pupels}, Модель: {Adress}, Год: {Name}");
        }
        class Program
        {
            static void Main(string[] args)
            {
                college car2 = new college(67, "Улица сикс севен", "Сикс Севен");
                car2.Print();

                Console.WriteLine("Программа завершена.");

                Console.ReadKey();
            }
        }
    }
}

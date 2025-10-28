using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Привет!");
            Console.WriteLine("Как тебя зовут?");
            string name = Console.ReadLine();
            Console.WriteLine("Сколько тебе лет?");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Твой рост в сантиметрах?");
            string grove = Console.ReadLine();
            Console.WriteLine("Ты женщина? (правда/не правда)");
            string answer = Console.ReadLine();
            bool isWoman = answer.ToLower() == "правда";
            Console.WriteLine( "Тебя зовут " + name + ", тебе " + age + " лет, твой рост - " + grove + " сантиметров, и это " + answer + " что ты - женщина. Круто!");
            Console.ReadLine();
        }
    }
}

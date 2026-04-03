using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class student
    {
        public string Name { get; set; }
        public int Marks { get; set; }

        public void Display()
        {
            Console.WriteLine($"Name:{Name} , Marks:{Marks}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            student s = new student();
            s.Name = "Priya";
            s.Marks = 100;
            s.Display();
        }
    }
}

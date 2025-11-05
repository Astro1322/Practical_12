using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App12_3
{
    internal class Program
    {
        static void Main()
        {
            ObjectCounter.Output();
            Console.WriteLine("Создано 2 обЪекта");
            {
                ObjectCounter object1 = new ObjectCounter();
                ObjectCounter object2 = new ObjectCounter();
            }
            ObjectCounter.Output();
            Console.WriteLine("Создано 3 обЪекта");
            {
                ObjectCounter object3 = new ObjectCounter();
                ObjectCounter object4 = new ObjectCounter();
                ObjectCounter object5 = new ObjectCounter();
            }
            ObjectCounter.Output();
        }
    }
    class ObjectCounter
    {
        private static int counter = 0;
        public ObjectCounter()
        {
            counter++;
        }
        public static void Output ()
        {
            Console.WriteLine($"Текущее количество обЪектов: {counter}");
        }
    }
}

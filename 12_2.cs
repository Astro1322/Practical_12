using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App12_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProgramConfig.ProrgamData();
        }
    }
    class ProgramConfig
    {
        private const double version = 0.1;
        private const string author = "Astro";
        
        public static void ProrgamData() 
        {
            Console.WriteLine($"Версия программы: {version}");
            Console.WriteLine($"Автор программы: {author}");
        }
    }
}

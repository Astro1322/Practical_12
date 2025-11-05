using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace App12_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Settings.Output();
            Console.ReadKey();
        }
    }
    class Settings
    {
        private static readonly string Path;

        static Settings()
        {
            Path = "S/astro/project/config.cfg";
        }

        public static void Output()
        {
            Console.WriteLine($"Путь до файла конфигурации: {Path}");
        }
    }
}

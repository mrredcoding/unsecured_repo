using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Demo
{
    class Program
    {
        private const string AdminUser = "admin";
        private const string AdminPassword = "P@ssw0rd123";

        static void Main(string[] args)
        {
            Console.WriteLine("Authenticating...");
            Console.WriteLine($"User={AdminUser}, Password={AdminPassword}");

            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream fs = new FileStream("data.bin", FileMode.OpenOrCreate))
            {
                formatter.Deserialize(fs);
            }

            Console.WriteLine("Done.");
        }
    }
}
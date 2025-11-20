using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public interface IWorkable
    {
        void Work();
    }
    public interface IRechargeable
    {
        void Recharge();
    }
    public class Robot : IWorkable, IRechargeable
    {
        public string Name { get; private set; }
        public int Energy { get; private set; }

        public Robot(string name)
        {
            Name = name;
            Energy = 100;
        }

        public void Work()
        {
            if (Energy > 0)
            {
                Energy = Math.Max(0, Energy - 20);
                Console.WriteLine($"{Name} поработал. Энергия: {Energy}");
            }
            else
            {
                Console.WriteLine($"{Name} не может работать - нет энергии!");
            }
        }

        public void Recharge()
        {
            Energy = Math.Min(100, Energy + 50);
            Console.WriteLine($"{Name} зарядился. Энергия: {Energy}");
        }
    }
}

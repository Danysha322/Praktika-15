using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public interface IAttackable
    {
        void Attack();
    }
    public interface IHealable
    {
        void Heal();
    }
    public class Warrior : IAttackable
    {
        public string Name { get; private set; }

        public Warrior(string name)
        {
            Name = name;
        }

        public void Attack()
        {
            Console.WriteLine($"{Name} атакует мечом!");
        }
    }
    public class Healer : IAttackable, IHealable
    {
        public string Name { get; private set; }

        public Healer(string name)
        {
            Name = name;
        }
        public void Attack()
        {
            Console.WriteLine($"{Name} атакует магией света!");
        }
        public void Heal()
        {
            Console.WriteLine($"{Name} исцеляет союзников!");
        }
    }
}

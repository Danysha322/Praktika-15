using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public interface ISwitchable
    {
        void TurnOn();
        void TurnOff();
    }
    public interface ILevelSettable
    {
        void SetLevel(int level);
    }
    public class Lamp : ISwitchable, ILevelSettable
    {
        public bool IsOn { get; private set; }
        public int Level { get; private set; }

        public void TurnOn()
        {
            IsOn = true;
            Level = 100;
            Console.WriteLine($"Лампа включена. Уровень: {Level}");
        }

        public void TurnOff()
        {
            IsOn = false;
            Level = 0;
            Console.WriteLine("Лампа выключена");
        }

        public void SetLevel(int level)
        {
            if (level < 0 || level > 100)
            {
                Console.WriteLine("Уровень должен быть от 0 до 100");
                return;
            }

            Level = level;
            if (level > 0) IsOn = true;
            Console.WriteLine($"Уровень лампы установлен: {Level}");
        }
    }
}

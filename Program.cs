using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1: Роботы на заводе");

            Robot[] robots = new Robot[]
            {
            new Robot("Р2-Д2"),
            new Robot("Робот")
            };

            foreach (var robot in robots)
            {
                robot.Work();
                robot.Work();
                robot.Recharge();
                robot.Work();
                Console.WriteLine();
            }

            Console.WriteLine("Задание 2: Умный дом");

            Lamp lamp = new Lamp();
            lamp.TurnOn();
            lamp.SetLevel(50);
            lamp.SetLevel(150);
            lamp.TurnOff();

            Console.WriteLine("\nЗадание 3: Магазин техники");

            IPriceable[] products = new IPriceable[]
            {
            new Phone("iPhone 15", 999.99m, 12),
            new Laptop("MacBook Pro", 9999.99m),
            new Phone("Samsung Galaxy", 9999.99m, 34)
            };

            decimal totalCost = 0;
            foreach (var product in products)
            {
                totalCost += product.GetPrice();

                if (product is IWarrantable warrantableProduct)
                {
                    Console.WriteLine($"{product.GetType().Name}: цена {product.GetPrice()}, гарантия {warrantableProduct.GetWarrantyMonths()} мес.");
                }
                else
                {
                    Console.WriteLine($"{product.GetType().Name}: цена {product.GetPrice()}, гарантия отсутствует");
                }
            }
            Console.WriteLine($"Общая стоимость: {totalCost}");

            Console.WriteLine("\nЗадание 4: Игроки и способности");

            IAttackable[] characters = new IAttackable[]
            {
            new Warrior("Артур"),
            new Healer("Мерлин")
            };

            foreach (var character in characters)
            {
                character.Attack();

                if (character is IHealable healer)
                {
                    healer.Heal();
                }
                Console.WriteLine();
            }

            Console.WriteLine("Задание 5: Банк и переводы");

            BankAccount account1 = new BankAccount("001", 1000);
            BankAccount account2 = new BankAccount("002", 500);

            Console.WriteLine($"Начальные балансы: {account1.AccountNumber} = {account1.Balance}, {account2.AccountNumber} = {account2.Balance}");

            account1.TransferTo(account2, 300);

            Console.WriteLine($"Конечные балансы: {account1.AccountNumber} = {account1.Balance}, {account2.AccountNumber} = {account2.Balance}");

            account1.TransferTo(account2, -100);
            account1.TransferTo(account2, 2000);

            Console.ReadLine();
        }
    }
}

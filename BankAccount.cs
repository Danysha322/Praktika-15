using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public interface IBankAccountOperations
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);
    }
    public interface ITransferable
    {
        void TransferTo(IBankAccountOperations targetAccount, decimal amount);
    }
    public class BankAccount : IBankAccountOperations, ITransferable
    {
        public string AccountNumber { get; private set; }
        public decimal Balance { get; private set; }

        public BankAccount(string accountNumber, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма для пополнения должна быть положительной");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Счет {AccountNumber}: пополнено {amount}. Баланс: {Balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма для снятия должна быть положительной");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine($"Недостаточно средств на счете {AccountNumber}");
                return;
            }

            Balance -= amount;
            Console.WriteLine($"Счет {AccountNumber}: снято {amount}. Баланс: {Balance}");
        }
        public void TransferTo(IBankAccountOperations targetAccount, decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма перевода должна быть положительной");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine($"Недостаточно средств для перевода со счета {AccountNumber}");
                return;
            }

            Console.WriteLine($"Перевод {amount} со счета {AccountNumber}");

            Withdraw(amount);
            targetAccount.Deposit(amount);

            Console.WriteLine($"Перевод завершен");
        }
    }
}

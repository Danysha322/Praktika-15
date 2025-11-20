using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public interface IPriceable
    {
        decimal GetPrice();
    }
    public interface IWarrantable
    {
        int GetWarrantyMonths();
    }
    public class Phone : IPriceable, IWarrantable
    {
        public string Model { get; private set; }
        private decimal price;
        private int warrantyMonths;

        public Phone(string model, decimal price, int warrantyMonths)
        {
            Model = model;
            this.price = price;
            this.warrantyMonths = warrantyMonths;
        }

        public decimal GetPrice() => price;
        public int GetWarrantyMonths() => warrantyMonths;
    }

    public class Laptop : IPriceable
    {
        public string Model { get; private set; }
        private decimal price;

        public Laptop(string model, decimal price)
        {
            Model = model;
            this.price = price;
        }
        public decimal GetPrice() => price;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Phone
    {
        public string Model { get; set; }
        public double Price { get; set; }

        public Phone(string model, double price)
        {
            Model = model;
            Price = price;
        }

        public override string ToString() => $"Телефон: {Model}, Цена: {Price} руб.";
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Fruit
    {
        public string Name { get; set; }
        public double Weight { get; set; }

        public Fruit(string name, double weight)
        {
            Name = name;
            Weight = weight;
        }

        public override string ToString() => $"Фрукт: {Name}, Вес: {Weight} кг";
    }
}

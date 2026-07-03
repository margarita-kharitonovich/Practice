using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Storage<T>
    {
        private List<T> items = new List<T>();

        private T[] array = new T[10];
        private int arrayCount = 0;

        public void AddItem(T item)
        {
            items.Add(item);
        }
        public bool RemoveItem(T item)
        {
            return items.Remove(item);
        }
        public List<T> GetAll()
        {
            return items;
        }
    }
}

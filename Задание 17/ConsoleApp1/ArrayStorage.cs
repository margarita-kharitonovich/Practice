using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class ArrayStorage<T>
    {
        private T[] array;
        private int currentIndex = 0;

        public ArrayStorage(int capacity = 10)
        {
            array = new T[capacity];
        }

        public void Add(T item)
        {
            if (currentIndex < array.Length)
            {
                array[currentIndex] = item;
                currentIndex++;
            }
            else
            {
                Console.WriteLine("Ошибка: массив заполнен!");
            }
        }

        public T Get(int index)
        {
            if (index >= 0 && index < currentIndex)
            {
                return array[index];
            }
            throw new IndexOutOfRangeException("Индекс находится вне диапазона заполненных элементов.");
        }
    }
}
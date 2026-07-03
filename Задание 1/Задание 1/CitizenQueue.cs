using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Задание_1.Classes;

namespace Задание_1
{
    public class CitizenQueue : IEnumerable
    {
        private object[] _items;
        private int _count;
        private int _pensionerCount;

        public CitizenQueue(int capacity = 4)
        {
            _items = new object[capacity];
            _count = 0;
            _pensionerCount = 0;
        }

        public int Add(object obj)
        {
            if (!(obj is Citizen citizen))
            {
                throw new ArgumentException("В эту очередь можно добавлять только граждан!");
            }

            int existingIndex = FindIndex(citizen);
            if (existingIndex != -1)
            {
                Console.WriteLine($"Ошибка: Гражданин с паспортом {citizen.Passport} уже есть в очереди!");
                return existingIndex + 1;
            }

            if (_count == _items.Length)
            {
                Resize();
            }

            int targetIndex;

            if (citizen is Pensioner)
            {
                targetIndex = _pensionerCount;

                for (int i = _count; i > targetIndex; i--)
                {
                    _items[i] = _items[i - 1];
                }

                _items[targetIndex] = citizen;
                _pensionerCount++;
            }
            else
            {
                targetIndex = _count;
                _items[targetIndex] = citizen;
            }

            _count++;
            return targetIndex + 1;
        }

        private int FindIndex(Citizen citizen)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_items[i].Equals(citizen))
                {
                    return i;
                }
            }
            return -1;
        }

        private void Resize()
        {
            int newCapacity = _items.Length * 2;
            object[] newArray = new object[newCapacity];
            for (int i = 0; i < _count; i++)
            {
                newArray[i] = _items[i];
            }
            _items = newArray;
        }

        public object RemoveFromStart()
        {
            if (_count == 0)
            {
                Console.WriteLine("Очередь пуста.");
                return null;
            }

            object removed = _items[0];

            if (removed is Pensioner)
            {
                _pensionerCount--;
            }

            for (int i = 0; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _count--;
            _items[_count] = null;

            return removed;
        }

        public bool Remove(object obj)
        {
            if (!(obj is Citizen citizen)) return false;

            int index = FindIndex(citizen);
            if (index == -1) return false;

            if (_items[index] is Pensioner)
            {
                _pensionerCount--;
            }

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _count--;
            _items[_count] = null;

            return true;
        }

        public bool Contains(object obj, out int queueNumber)
        {
            if (obj is Citizen citizen)
            {
                int index = FindIndex(citizen);
                if (index != -1)
                {
                    queueNumber = index + 1;
                    return true;
                }
            }

            queueNumber = -1;
            return false;
        }

        public object ReturnLast(out int queueNumber)
        {
            if (_count == 0)
            {
                queueNumber = -1;
                return null;
            }

            queueNumber = _count;
            return _items[_count - 1];
        }

        public void Clear()
        {
            for (int i = 0; i < _count; i++)
            {
                _items[i] = null;
            }
            _count = 0;
            _pensionerCount = 0;
        }

        public IEnumerator GetEnumerator()
        {
            return new CitizenQueueEnumerator(_items, _count);
        }

        private class CitizenQueueEnumerator : IEnumerator
        {
            private object[] _items;
            private int _count;
            private int _position = -1;

            public CitizenQueueEnumerator(object[] items, int count)
            {
                _items = items;
                _count = count;
            }

            public bool MoveNext()
            {
                _position++;
                return _position < _count;
            }

            public void Reset()
            {
                _position = -1;
            }

            public object Current
            {
                get
                {
                    if (_position < 0 || _position >= _count)
                    {
                        throw new InvalidOperationException();
                    }
                    return _items[_position];
                }
            }
        }
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_2
{
    public class OrderedDictionaryWrap<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        private List<KeyValuePair<TKey, TValue>> _list = new List<KeyValuePair<TKey, TValue>>();
        private IComparer<TKey> _comparer;

        public OrderedDictionaryWrap(IComparer<TKey> comparer = null)
        {
            if (comparer == null)
                _comparer = Comparer<TKey>.Default;
            else
                _comparer = comparer;
        }

        private int FindIndexByKey(TKey key)
        {
            for (int i = 0; i < _list.Count; i++)
            {
                if (_comparer.Compare(_list[i].Key, key) == 0)
                {
                    return i;
                }
            }
            return -1;
        }

        public void Add(TKey key, TValue value)
        {
            if (FindIndexByKey(key) != -1)
            {
                throw new ArgumentException("Элемент с таким ключом уже существует (проверка выполнена через IComparer).");
            }
            _list.Add(new KeyValuePair<TKey, TValue>(key, value));
        }

        public bool Remove(TKey key)
        {
            int index = FindIndexByKey(key);
            if (index != -1)
            {
                _list.RemoveAt(index);
                return true;
            }
            return false;
        }

        public TValue this[TKey key]
        {
            get
            {
                int index = FindIndexByKey(key);
                if (index == -1) throw new KeyNotFoundException("Указанный ключ не найден в коллекции.");
                return _list[index].Value;
            }
            set
            {
                int index = FindIndexByKey(key);
                if (index != -1)
                {
                    _list[index] = new KeyValuePair<TKey, TValue>(key, value);
                }
                else
                {
                    Add(key, value);
                }
            }
        }

        public int Count => _list.Count;

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return _list.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class CaseInsensitiveComparer : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            return x.ToLower().CompareTo(y.ToLower());
        }
    }
}

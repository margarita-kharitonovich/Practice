using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1
            Console.WriteLine("ЗАДАНИЕ 1:");

            int[] accounts = new int[] { 101, 102, 103, 104, 105 };
            int[] balances = new int[] { 500, 1200, 350, 800, 2100 };

            Hashtable hash = new Hashtable();
            for (int i = 0; i < accounts.Length; i++) hash.Add(accounts[i], balances[i]);

            Console.WriteLine("\nВывод из Hashtable:");
            foreach (DictionaryEntry de in hash)
            {
                Console.WriteLine($"Счет: {de.Key} - Сумма: {de.Value}$");
            }

            ListDictionary listDict = new ListDictionary();
            for (int i = 0; i < accounts.Length; i++) listDict.Add(accounts[i], balances[i]);

            Console.WriteLine("\nВывод из ListDictionary:");
            foreach (DictionaryEntry de in listDict)
            {
                Console.WriteLine($"Счет: {de.Key} - Сумма: {de.Value}$");
            }

            HybridDictionary hybrid = new HybridDictionary();
            for (int i = 0; i < accounts.Length; i++) hybrid.Add(accounts[i], balances[i]);

            Console.WriteLine("\nВывод из HybridDictionary:");
            foreach (DictionaryEntry de in hybrid)
            {
                Console.WriteLine($"Счет: {de.Key} -> Сумма: {de.Value}$");
            }

            Dictionary<int, int> genericDict = new Dictionary<int, int>();
            for (int i = 0; i < accounts.Length; i++) genericDict.Add(accounts[i], balances[i]);

            Console.WriteLine("\nВывод из Dictionary<int, int>:");
            foreach (KeyValuePair<int, int> kvp in genericDict)
            {
                Console.WriteLine($"Счет: {kvp.Key} - Сумма: {kvp.Value}$");
            }

            SortedList<int, int> genericSorted = new SortedList<int, int>();
            for (int i = 0; i < accounts.Length; i++) genericSorted.Add(accounts[i], balances[i]);

            Console.WriteLine("\nВывод из SortedList<int, int>:");
            foreach (KeyValuePair<int, int> kvp in genericSorted)
            {
                Console.WriteLine($"Счет: {kvp.Key} - Сумма: {kvp.Value}$");
            }

            // Задание 2
            Console.WriteLine("\nЗАДАНИЕ 2:\n");

            var library = new OrderedDictionaryWrap<string, string>(new CaseInsensitiveComparer());

            Console.WriteLine("Добавление элементов:");
            library.Add("C#", "Язык программирования");
            library.Add("Python", "Язык для Data Science");
            library.Add("Java", "Кроссплатформенный язык");

            Console.WriteLine($"Успешно добавлено элементов. Текущее количество элементов: {library.Count}");

            Console.WriteLine("\nПроверка порядка вставки:");
            foreach (var pair in library)
            {
                Console.WriteLine($"Ключ: {pair.Key} | Значение: {pair.Value}");
            }

            Console.WriteLine("\nПроверка работы компаратора:");
            try
            {
                library.Add("c#", "Попытка добавить дубликат");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nТестирование индексатора:");

            Console.WriteLine($"Чтение по ключу 'pYtHoN': {library["pYtHoN"]}");

            library["Java"] = "Обновленное описание для языка Java";
            Console.WriteLine($"После изменения по ключу 'Java': {library["Java"]}");

            library["C++"] = "Язык со сложным управлением памятью";
            Console.WriteLine($"Count после добавления через индексатор 'C++': {library.Count}");

            Console.WriteLine("\nТестирование удаления:");
            bool isRemoved = library.Remove("Python");
            Console.WriteLine($"Удаление ключа 'Python': {(isRemoved ? "Успешно удален" : "Не найден")}");
            Console.WriteLine($"Итоговое количество элементов: {library.Count}");

            Console.WriteLine("\nИтоговый состав коллекции:");
            foreach (var pair in library)
            {
                Console.WriteLine($"Ключ: {pair.Key} | Значение: {pair.Value}");
            }

            // Дополнительное задание
            Console.WriteLine("\nДОПОЛНИТЕЛЬНОЕ ЗАДАНИЕ:\n");

            SortedList alphabetList = new SortedList();

            alphabetList.Add("Германия", "Берлин");
            alphabetList.Add("Франция", "Париж");
            alphabetList.Add("Италия", "Рим");
            alphabetList.Add("Испания", "Мадрид");

            Console.WriteLine("В алфавитном порядке:");
            foreach (DictionaryEntry item in alphabetList)
            {
                Console.WriteLine($"{item.Key} - {item.Value}");
            }

            Console.WriteLine();

            Console.WriteLine("В обратном порядке:");
            for (int i = alphabetList.Count - 1; i >= 0; i--)
            {
                Console.WriteLine($"{alphabetList.GetKey(i)} - {alphabetList.GetByIndex(i)}");
            }
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Задание_1.Classes;

namespace Задание_1
{
    internal class Program
    {
        public static IEnumerable GetSquaresOfOdds(int[] numbers)
        {
            if (numbers == null) yield break;

            foreach (int number in numbers)
            {
                if (number % 2 != 0)
                {
                    yield return number * number;
                }
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("ТЕСТИРОВАНИЕ:\n");

            CitizenQueue queue = new CitizenQueue();

            Student s1 = new Student("Алексей", "111-AAA");
            Worker w1 = new Worker("Дмитрий", "222-BBB");
            Pensioner p1 = new Pensioner("Анна Петровна", "333-CCC");
            Pensioner p2 = new Pensioner("Иван Семенович", "444-DDD");
            Student s1_dup = new Student("Алексей", "111-AAA");

            Console.WriteLine($"Добавлен {s1.Name}. Номер в очереди: {queue.Add(s1)}");
            Console.WriteLine($"Добавлен {w1.Name}. Номер в очереди: {queue.Add(w1)}");

            Console.WriteLine($"Добавлен пенсионер {p1.Name}. Номер в очереди: {queue.Add(p1)}");
            Console.WriteLine($"Добавлен пенсионер {p2.Name}. Номер в очереди: {queue.Add(p2)}");

            Console.WriteLine("\nПроверка защиты от дубликатов:");
            int dupPos = queue.Add(s1_dup);
            Console.WriteLine($"Позиция существующего человека: {dupPos}\n");

            Console.WriteLine("Вывод всей очереди через foreach:");
            foreach (object person in queue)
            {
                Console.WriteLine(person);
            }

            Console.WriteLine("\nПроверка метода Contains:");
            if (queue.Contains(w1, out int pos))
            {
                Console.WriteLine($"Гражданин {w1.Name} найден на позиции: {pos}");
            }

            Console.WriteLine("\nПроверка метода ReturnLast:");
            object last = queue.ReturnLast(out int lastPos);
            Console.WriteLine($"Последний в очереди: {last}, Номер: {lastPos}");

            Console.WriteLine("\nПроверка метода RemoveFromStart:");
            Console.WriteLine($"Удален с начала: {queue.RemoveFromStart()}");

            Console.WriteLine($"\nПроверка метода Remove (удаляем {w1.Name}):");
            Console.WriteLine($"Удалено успешно? {queue.Remove(w1)}");

            Console.WriteLine("\nОчередь после изменений:");
            foreach (object person in queue)
            {
                Console.WriteLine(person);
            }

            Console.WriteLine("\nОчистка коллекции:");
            queue.Clear();


            Console.WriteLine("\nТЕСТИРОВАНИЕ ДОПОЛНИТЕЛЬНОГО ЗАДАНИЯ:\n");

            int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine("Исходный массив чисел: " + string.Join(", ", array));

            Console.Write("Квадраты нечётных чисел: ");
            foreach (object square in GetSquaresOfOdds(array))
            {
                Console.Write(square + " ");
            }
            Console.WriteLine("\n");
        }
    }
}
using System;
using System.Collections;

namespace pr13_1_Laptev
{
    class Program
    {
        static void Main(string[] args)
        {
            {
                ArrayList list = new ArrayList();
                list.Add(4.5);
                list.Add(18);
                list.AddRange(new string[] { "Студент", "Петров" });

                foreach (object e in list)
                {
                    Console.WriteLine(e);
                }

                list.RemoveAt(0);
                list.Reverse();
                Console.WriteLine(list[1]);

                for (int i = 0; i < list.Count; i++)
                {
                    Console.WriteLine(list[i]);
                }
                Console.ReadLine();
            
                
                ArrayList list1 = new ArrayList();
                list1.Add(5.0);
                list1.Add(19);
                list1.AddRange(new string[] { "Студент", "Лаптев" });

                Console.Write("\nВведите индекс n1 для вставки новой коллекции: ");
                int n1 = int.Parse(Console.ReadLine());

                if (n1 >= 0 && n1 <= list1.Count)
                {
                    list.InsertRange(n1, list1);
                }
                else
                {
                    Console.WriteLine("Неправильный индекс");
                    return;
                }

                int n = n1 / 2;
                Console.Write($"Введите количество элементов для удаления (к): ");
                int k = int.Parse(Console.ReadLine());

                if (n >= 0 && n < list1.Count && n + k <= list1.Count)
                {
                    list1.RemoveRange(n, k);
                    Console.WriteLine($"\nСписок после удаления {k} элементов с индекса {n}:");
                }
                else
                {
                    Console.WriteLine("Нельзя удалить - выходим за границы списка!");
                }

                if (list.Count == 0)
                {
                    Console.WriteLine("Список пуст!");
                    return;
                }

                for (int i = 0; i < list.Count; i++)
                {
                    Console.WriteLine($"[{i}]- {list[i]}");
                }
            }
        }
    }
}

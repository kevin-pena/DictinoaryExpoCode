using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DictinoaryExpoCode
{
    internal class HashTable
    {
        private LinkedList<(string, int)>[] table;
        private const int SIZE = 10;

        public HashTable()
        {
            table = new LinkedList<(string, int)>[SIZE];
            for (int i = 0; i < SIZE; i++)
            {
                table[i] = new LinkedList<(string, int)>();
            }
        }

        // ------------------------- HASH FUNCTION -------------------------
        private int HashFunction(string key)
        {
            int hash = 0;
            foreach (char c in key)
            {
                hash += c;
            }
            return hash % SIZE;
        }

        // ------------------------- INSERT -------------------------
        public void Insert(string key, int value)
        {
            int index = HashFunction(key);

            foreach (var element in table[index])
            {
                if (element.Item1 == key)
                {
                    Console.WriteLine("The key already exists. Cannot insert duplicate.");
                    return;
                }
            }

            table[index].AddLast((key, value));
            Console.WriteLine("Element successfully inserted.");
        }

        // ------------------------- SEARCH -------------------------
        public void Search(string key)
        {
            int index = HashFunction(key);
            foreach (var element in table[index])
            {
                if (element.Item1 == key)
                {
                    Console.WriteLine($"Value found: {element.Item2}");
                    return;
                }
            }

            Console.WriteLine("Key not found.");
        }

        // ------------------------- REMOVE -------------------------
        public void Remove(string key)
        {
            int index = HashFunction(key);
            var node = table[index].First;

            while (node != null)
            {
                if (node.Value.Item1 == key)
                {
                    table[index].Remove(node);
                    Console.WriteLine("Element successfully removed.");
                    return;
                }
                node = node.Next;
            }

            Console.WriteLine("Key not found.");
        }

        // ------------------------- DISPLAY -------------------------
        public void Display()
        {
            for (int i = 0; i < SIZE; i++)
            {
                Console.Write($"[{i}] -> ");
                foreach (var element in table[i])
                {
                    Console.Write($"({element.Item1}, {element.Item2}) ");
                }
                Console.WriteLine();
            }
        }

        // ------------------------- CLEAR -------------------------
        public void Clear()
        {
            for (int i = 0; i < SIZE; i++)
            {
                table[i].Clear();
            }
            Console.WriteLine("The hash table has been completely cleared.");
        }

        // ------------------------- COUNT -------------------------
        public int Count()
        {
            return table.Sum(bucket => bucket.Count);
        }
    }
}


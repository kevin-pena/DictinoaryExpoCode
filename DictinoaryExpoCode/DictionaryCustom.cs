using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DictinoaryExpoCode
{
    internal class DictionaryCustom
    {
        private Dictionary<string, int> data = new Dictionary<string, int>();

        // ------------------------- INSERT -------------------------
        public void Insert(string key, int value)
        {
            if (!data.ContainsKey(key))
            {
                data.Add(key, value);
                Console.WriteLine("Element successfully inserted.");
            }
            else
            {
                Console.WriteLine("The key already exists. Cannot insert duplicate.");
            }
        }

        // ------------------------- SEARCH -------------------------
        public void Search(string key)
        {
            if (data.ContainsKey(key))
            {
                Console.WriteLine($"Value found: {data[key]}");
            }
            else
            {
                Console.WriteLine("Key not found.");
            }
        }

        // ------------------------- REMOVE -------------------------
        public void Remove(string key)
        {
            if (data.Remove(key))
            {
                Console.WriteLine("Element successfully removed.");
            }
            else
            {
                Console.WriteLine("Key not found.");
            }
        }

        // ------------------------- DISPLAY -------------------------
        public void Display()
        {
            if (data.Count == 0)
            {
                Console.WriteLine("The dictionary is empty.");
                return;
            }

            foreach (var element in data)
            {
                Console.WriteLine($"Key: {element.Key}, Value: {element.Value}");
            }
        }

        // ------------------------- CLEAR -------------------------
        public void Clear()
        {
            data.Clear();
            Console.WriteLine("The dictionary has been completely cleared.");
        }

        // ------------------------- COUNT -------------------------
        public int Count()
        {
            return data.Count;
        }
    }
}

using DictinoaryExpoCode;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("MAIN MENU");
            Console.WriteLine("1. Use Hash Table");
            Console.WriteLine("2. Use Dictionary");
            Console.WriteLine("3. Exit");
            Console.Write("Select an option: ");

            string mainOption = Console.ReadLine();

            switch (mainOption)
            {
                case "1":
                    UseHashTable();
                    break;
                case "2":
                    UseDictionary();
                    break;
                case "3":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid option. Press Enter to continue...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    // ------------------------- HASH TABLE MENU -------------------------
    static void UseHashTable()
    {
        HashTable hashTable = new HashTable();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("HASH TABLE MENU");
            Console.WriteLine("1. Insert element");
            Console.WriteLine("2. Search element");
            Console.WriteLine("3. Remove element");
            Console.WriteLine("4. Display table");
            Console.WriteLine("5. Clear table");
            Console.WriteLine("6. Show count");
            Console.WriteLine("7. Return to main menu");
            Console.Write("Select an option: ");
            string option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.Write("Enter key (string): ");
                    string keyInsert = Console.ReadLine();
                    Console.Write("Enter value (int): ");
                    int valueInsert = int.Parse(Console.ReadLine());
                    hashTable.Insert(keyInsert, valueInsert);
                    break;

                case "2":
                    Console.Write("Enter key to search: ");
                    string keySearch = Console.ReadLine();
                    hashTable.Search(keySearch);
                    break;

                case "3":
                    Console.Write("Enter key to remove: ");
                    string keyRemove = Console.ReadLine();
                    hashTable.Remove(keyRemove);
                    break;

                case "4":
                    hashTable.Display();
                    break;

                case "5":
                    hashTable.Clear();
                    break;

                case "6":
                    Console.WriteLine($"Total elements: {hashTable.Count()}");
                    break;

                case "7":
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }

    // ------------------------- DICTIONARY MENU -------------------------
    static void UseDictionary()
    {
        DictionaryCustom dictionary = new DictionaryCustom();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("------ DICTIONARY MENU ------");
            Console.WriteLine("1. Insert element");
            Console.WriteLine("2. Search element");
            Console.WriteLine("3. Remove element");
            Console.WriteLine("4. Display dictionary");
            Console.WriteLine("5. Clear dictionary");
            Console.WriteLine("6. Show count");
            Console.WriteLine("7. Return to main menu");
            Console.Write("Select an option: ");
            string option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.Write("Enter key (string): ");
                    string keyInsert = Console.ReadLine();
                    Console.Write("Enter value (int): ");
                    int valueInsert = int.Parse(Console.ReadLine());
                    dictionary.Insert(keyInsert, valueInsert);
                    break;

                case "2":
                    Console.Write("Enter key to search: ");
                    string keySearch = Console.ReadLine();
                    dictionary.Search(keySearch);
                    break;

                case "3":
                    Console.Write("Enter key to remove: ");
                    string keyRemove = Console.ReadLine();
                    dictionary.Remove(keyRemove);
                    break;

                case "4":
                    dictionary.Display();
                    break;

                case "5":
                    dictionary.Clear();
                    break;

                case "6":
                    Console.WriteLine($"Total elements: {dictionary.Count()}");
                    break;

                case "7":
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
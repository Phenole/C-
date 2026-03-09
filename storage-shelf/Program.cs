using System;
using System.Collections.Generic;
using System.Linq;
namespace StorageShelf
{
    //Todo 
    // add more error handling
    // divide the code into more readable and maintainable files following this structure:
    // |
    // ├── Models\
    // |   ├── Item.cs
    // |   ├── Foods.cs
    // |   ├── Drinks.cs
    // |   └── CustomItem.cs
    // |
    // ├── Extensions\
    // |   └── StringExtensions.cs
    // |
    // └── Program.cs
    // add storage to a json file that maintains itself and saves the progress between sessions

    public class Item // Base class, the model that pre-defines any type of item in our shelf
    {
        public int Id { get; set; } // id adds when creating a new item, we dont ask the user for this since they dont need to know the specifics of the list
        public string Name { get; set; } = string.Empty; // allows empty 'Nullable'
        public int Quantity { get; set; } // quantity of the item in storage set to int, we parse this when adding / subtracting quantity or edit items
        public decimal Price { get; set; } // price of item needs to be written '0 , 00' for the correct use of parse, handler for this needed
        public string? Description { get; set; } // could be string, could be longer texts, this is up to choice and also nullable

        public virtual string GetDetails() // Method to print all details inside a loop of storage
        {
            return $"ID: {Id}, Name: {Name}, Quantity: {Quantity}, Price: {Price:C}, Description: {Description}";
        }
    }

    public class Foods : Item // This class represents food items and includes an additional property for the expiration date. The GetDetails method is overridden to include the expiration date when displaying the details of the food item.
    {
        public DateTime ExpirationDate { get; set; }

        public override string GetDetails()
        {
            return base.GetDetails() + $", Expiration Date: {ExpirationDate.ToShortDateString()}";
        }
    }

    public class Drinks : Item // This class represents drink items and includes a property to indicate whether the drink is carbonated or not. The GetDetails method is overridden to include this information when displaying the details of the drink item.
    {
        public bool IsCarbonated { get; set; }

        public override string GetDetails()
        {
            return base.GetDetails() + $", Carbonated: {(IsCarbonated ? "Yes" : "No")}";
        }
    }

    public class CustomItem : Item // These are called classes or 'Models' in the context of an application, but I wanted to give it a more descriptive name to indicate that it's a flexible item type that can have custom properties added to it. This allows users to create items that don't fit the predefined categories of food or drink, and they can add any properties they want to these items.
    {
        public Dictionary<string, string> CustomProperties { get; set; } = new();
        public override string GetDetails()
        {
            var details = base.GetDetails();
            if (CustomProperties.Count > 0)
            {
                details += ", " + string.Join(", ", CustomProperties.Select(kv => $"{kv.Key}: {kv.Value}"));
            }
            return details;
        }
    }


    public static class StringExtensions // 100% unnessesary, this handles the string manipulation for capitalizing the first letter of a string, which is used when adding custom properties to ensure consistent formatting.
    {
        public static string CapitalizeFirstLetter(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;
            string lowerStr = str.Trim().ToLower();
            return char.ToUpper(lowerStr[0]) + lowerStr[1..];
        }
    }
    class Program
    {
        static readonly List<Item> storage = [ // pre defined storage, could be enhanced by saving it to json file and load it when program loads
            new Foods { Id = 1, Name = "Banana", Quantity = 5, Price = 0.5m, Description = "A ripe banana", ExpirationDate = DateTime.Now.AddDays(7) },
            new Drinks { Id = 2 , Name = "Soda", Quantity = 10, Price = 1.99m, Description = "A can of soda", IsCarbonated = true },
            new Drinks { Id = 3 , Name = "Apple Juice", Quantity = 10, Price = 1.99m, Description = "A can of apple juice", IsCarbonated = false },
            new Item { Id = 4, Name = "Coffee", Quantity = 4, Price = 3.99m, Description = "A bag of coffee beans" },
            new Item { Id = 5, Name = "T-Shirt", Quantity = 10, Price = 15.99m, Description = "A plain white t-shirt" }
        ];


        static void AddFoodItem() // two preddefined methods for adding items to storage
        {
            Console.WriteLine("Adding new food item...");
            Item newItem = new Foods();
            Console.WriteLine("Enter name:");
            newItem.Name = Console.ReadLine() ?? string.Empty;
            Console.WriteLine("Enter quantity:");
            newItem.Quantity = int.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Enter price:");
            newItem.Price = decimal.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Enter description:");
            newItem.Description = Console.ReadLine();
            Console.WriteLine("Enter expiration date (yyyy-mm-dd):");
            ((Foods)newItem).ExpirationDate = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());
            newItem.Id = storage.Count > 0 ? storage.Max(i => i.Id) + 1 : 1;
            storage.Add(newItem);
            Console.WriteLine("Food item added successfully!");
        }
        static void AddDrinkItem()
        {
            Console.WriteLine("Adding new drink item...");
            Item newItem = new Drinks();
            Console.WriteLine("Enter name:");
            newItem.Name = Console.ReadLine() ?? string.Empty;
            Console.WriteLine("Enter quantity:");
            newItem.Quantity = int.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Enter price:");
            newItem.Price = decimal.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Enter description:");
            newItem.Description = Console.ReadLine();
            Console.WriteLine("Is it carbonated? (yes/no):");
            ((Drinks)newItem).IsCarbonated = (Console.ReadLine()?.ToLower() == "yes");
            newItem.Id = storage.Count > 0 ? storage.Max(i => i.Id) + 1 : 1;
            storage.Add(newItem);
            Console.WriteLine("Drink item added successfully!");
        }

        static void AddSubclassItem() // add subclass to storage
        {
            Console.WriteLine("Adding new item...");
            var newItem = new CustomItem();
            Console.WriteLine("Enter name:");
            newItem.Name = Console.ReadLine() ?? string.Empty;
            Console.WriteLine("Enter quantity:");
            newItem.Quantity = int.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Enter price:");
            newItem.Price = decimal.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("Enter description:");
            newItem.Description = Console.ReadLine();
            newItem.Id = storage.Count > 0 ? storage.Max(i => i.Id) + 1 : 1;

            var existingKeys = storage.OfType<CustomItem>()
                                      .SelectMany(item => item.CustomProperties.Keys)
                                      .Distinct()
                                      .ToList();

            if (existingKeys.Count > 0) // if there are keys that match given key, it will ask you to using an exisiting key from the list. This is so we dont endup with 4 diffrent "foods subclasses" cus user === stupid
            {
                Console.WriteLine("Consider using one of the existing property names:");
                Console.WriteLine(string.Join(", ", existingKeys));
            }

            while (true) // adds key and then value to key, ex: [id: 1 ..... description: " ", color: blue] where 'color' is the key and 'blue' is the value
            {
                Console.WriteLine("Enter a property name (e.g., Color) or leave blank to finish:");
                string? key = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(key))
                {
                    break;
                }

                Console.WriteLine($"Enter the value for {key}:");
                string? value = Console.ReadLine() ?? string.Empty;
                newItem.CustomProperties[key.CapitalizeFirstLetter()] = value;
            }

            storage.Add(newItem);
            Console.WriteLine("Item added successfully!");
            PrintAllItemsInStorage(storage);
        }

        static void AddNewItemToStorage() // mini menu for choices reguarding adding to storage
        {
            Console.WriteLine("Which type of items do you want to add?\n" + " ");
            Console.WriteLine("1. Food\n2. Drink\n3. Other\n" + " ");
            string? typeChoice = Console.ReadLine();
            switch (typeChoice)
            {
                case "1":
                    AddFoodItem();
                    break;
                case "2":
                    AddDrinkItem();
                    break;
                case "3":
                    AddSubclassItem();
                    break;
                default:
                    Console.WriteLine("Invalid option. Returning to main menu.");
                    break;
            }
            PrintAllItemsInStorage(storage);
        }

        static void AdjustQuantity() // also unnessesary but this method allows a calculation of quantity instead of adding or subtracting manually, pros: this would work great with digital adding products, cons: if you only relly on the system you might end up with huge differences IRL
        {
            Console.WriteLine("Restocking / Adjusting quantity...");
            Console.WriteLine("Current items in storage:");
            
            PrintAllItemsInStorage(storage);
            
            Console.WriteLine("Enter item ID to adjust quantity:");
            int adjustId = int.Parse(Console.ReadLine() ?? "0");
            
            var itemToAdjust = storage.FirstOrDefault(i => i.Id == adjustId);
            if (itemToAdjust != null)
            {
                Console.WriteLine("Use + or - to adjust quantity (e.g., +5 to add 5, -3 to subtract 3):");
                string input = Console.ReadLine() ?? "0";
                if (input.StartsWith('+'))
                {
                    int amount = int.Parse(input.Substring(1));
                    itemToAdjust.Quantity += amount;
                }
                else if (input.StartsWith('-'))
                {
                    int amount = int.Parse(input.Substring(1));
                    itemToAdjust.Quantity -= amount;
                }
                Console.WriteLine("Quantity updated successfully!");
            }
            else
            {
                Console.WriteLine("Item not found.");
            }

            PrintAllItemsInStorage(storage);
        }
    
        static void RemoveItemFromStorage() // method to remove item from storage
        {
            Console.WriteLine("Removing item...");

            PrintAllItemsInStorage(storage);
            Console.WriteLine("Enter item ID to remove:");
            int removeId = int.Parse(Console.ReadLine() ?? "0");
            var itemToRemove = storage.FirstOrDefault(i => i.Id == removeId);
            if (itemToRemove != null)
            {
                storage.Remove(itemToRemove);
                Console.WriteLine("Item removed successfully!");
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
            PrintAllItemsInStorage(storage);
        }
        static void EditItem() // Massive edit of items, for all the value properties other then "just" quantity
        {
            Console.WriteLine("Editing item...");
            PrintAllItemsInStorage(storage);

            Console.WriteLine("Enter item ID to edit:");
            int editId = int.Parse(Console.ReadLine() ?? "0");
            var itemToEdit = storage.FirstOrDefault(i => i.Id == editId);
            if (itemToEdit != null)
            {
                Console.WriteLine("Enter new name (leave blank to keep current):");
                string newName = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrEmpty(newName))
                {
                    itemToEdit.Name = newName;
                }

                Console.WriteLine("Enter new quantity (leave blank to keep current):");
                string newQuantity = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrEmpty(newQuantity))
                {
                    itemToEdit.Quantity = int.Parse(newQuantity);
                }

                Console.WriteLine("Enter new price (leave blank to keep current):");
                string newPrice = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrEmpty(newPrice))
                {
                    itemToEdit.Price = decimal.Parse(newPrice);
                }

                Console.WriteLine("Enter new description (leave blank to keep current):");
                string newDescription = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrEmpty(newDescription))
                {
                    itemToEdit.Description = newDescription;
                }

                Console.WriteLine("Item updated successfully!");
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
        }

        static void PrintAllItemsInStorage(List<Item> storage)
        {
            Console.WriteLine("Current items in storage:");
            foreach (var item in storage)
            {
                Console.WriteLine(item.GetDetails());
            }
        }
        static void PrintMenu()
        {
            Console.WriteLine("~~~~ Welcome to the Storage Shelf Application! ~~~~ \n" + " ");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine("Please select an option:\n1. Add new item\n2. Remove item\n3. Edit item\n4. View all items in storage\n5. Restock / Adjust quantity\n6. Exit");
        }
        
        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                PrintMenu();
                Console.WriteLine("Enter your choice:");
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddNewItemToStorage();
                        break;
                    case "2":
                        RemoveItemFromStorage();
                        break;
                    case "3":
                        EditItem();
                        break;
                    case "4":
                        Console.WriteLine("Viewing all items in storage...");
                        PrintAllItemsInStorage(storage);
                        break;
                    case "5":
                        AdjustQuantity();
                        break;
                    case "6":
                        Console.WriteLine("Exiting application. Goodbye!");
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
                Console.WriteLine("\nPress any key to return to the menu....");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
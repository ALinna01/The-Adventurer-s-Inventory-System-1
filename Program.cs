using System;
using System.Collections.Generic;

//StoreInventory is a list items user can buy from shop
List<string> storeInventory = new List<string>{"Sword", "Longsword", "Potion", "Shield", "Apple", "Small Axe", "Battle-axe"};

//userInventory is a list of items inside user inventory
List<string> userInventory = new List<string>();


   
    Console.WriteLine("Main Menu:\n1. Inventory\n2. Buy an Item\n3. Sell an Item\n4. Exit Game");
    
//user input can be 1-4 and nothing else, otherwise "wrong Input!" will be printed.
    int menuOption;
    while (int.TryParse(Console.ReadLine(), out menuOption) == false || (menuOption != 1 && menuOption != 2 && menuOption != 3 && menuOption != 4))
{
    Console.WriteLine("Wrong Input!");
}
//Switch case for main menu, numbers 1-4 each has different results
     switch (menuOption)
    {
        case 1:
        if (userInventory.Count == 0)
            {
                Console.WriteLine("Inventory: <Empty>"); //alterantive choice so case doesn't break "without reason"
                Console.ReadLine();
            }
        else
        {

            Console.WriteLine("Inventory:");
            foreach (string item in userInventory)
            {    
                Console.WriteLine($"- {item}"); //prints all current items inside userInventory
                
            }

            Console.ReadLine(); //sytem prints all item after which user can move on
        }

            break;
        case 2:
            Console.WriteLine("Buy an Item");
            break;
        case 3:
            Console.WriteLine("Sell an Item");
            break;
        case 4:
            Console.WriteLine("Exit Game");
            break;
    }


   

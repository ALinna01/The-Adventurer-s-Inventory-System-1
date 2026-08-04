using System;
using System.Collections.Generic;
using System.ComponentModel;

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
            for (int i = 1; i < storeInventory.Count; i++)
            {
                Console.WriteLine($"{i}: {storeInventory[i]}"); //prints all current items inside storeInventory NUMBERED!!!
            }
                int shopOption;
                while (int.TryParse(Console.ReadLine(), out shopOption) == false || (shopOption < 1 || shopOption > 8)) //checks that user input is a number and must in 1-8 range
                {
                Console.WriteLine("Wrong Input!");
                }
                switch (shopOption)
                {
                    case 1:
                        userInventory.Add(storeInventory[0]);
                    break;
                    case 2:
                        userInventory.Add(storeInventory[1]);
                    break;
                    case 3:
                        userInventory.Add(storeInventory[2]);
                    break;
                    case 4:
                        userInventory.Add(storeInventory[3]);
                    break;   
                    case 5:
                        userInventory.Add(storeInventory[4]);
                    break;
                    case 6:
                        userInventory.Add(storeInventory[5]);
                    break;
                    case 7:
                        userInventory.Add(storeInventory[6]);
                    break;
                    case 8:
                        userInventory.Add(storeInventory[7]);
                    break;
                }
            Console.WriteLine($"{storeInventory[i]} was added to your inventory.");
            break;
        case 3:
            Console.WriteLine("Sell an Item");
            break;
        case 4:
            Console.WriteLine("Exit Game");
            break;
    }


   

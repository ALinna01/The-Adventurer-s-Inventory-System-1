using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

//StoreInventory is a list items user can buy from shop
List<string> storeInventory = new List<string>{"Sword", "Longsword", "Potion", "Shield", "Apple", "Small Axe", "Battle-axe"};

//userInventory is a list of items inside user inventory
List<string> userInventory = new List<string>();

   bool isRunning = true;
   while (isRunning)
{
    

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

            //groups identic item together
            var groupedInventory = userInventory.GroupBy(item => item);
            
            foreach (var group in groupedInventory)
            {    
                Console.WriteLine($"- {group.Count()}x {group.Key}"); //prints all current items inside userInventory   
            }
                Console.ReadLine(); //system prints all item after which user can move on

        }

            break;
        case 2:
            for (int i = 0; i < storeInventory.Count; i++)
            {
                Console.WriteLine($"{i + 1}: {storeInventory[i]}"); //prints all current items inside storeInventory NUMBERED!!!
            }
                int shopOption;
                while (int.TryParse(Console.ReadLine(), out shopOption) == false ) //checks that user input is a number
                {
                Console.WriteLine("Wrong Input!");
                }
                int index = shopOption - 1; 

                if (index >= 0 && index < storeInventory.Count)
                {
                string chosenItem = storeInventory[index]; 
                userInventory.Add(chosenItem);
                

            Console.WriteLine($"{chosenItem} was added to your inventory.");
                }
        else
        {
            Console.WriteLine("Wrong input, choose an item");
        }
            break;
        case 3:
            if (userInventory.Count == 0)
            {
                Console.WriteLine("Inventory: <Empty>"); //alterantive choice so case doesn't break "without reason"
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Sell item:");

                var groupedMenu = userInventory.GroupBy(item => item).ToList();

                for (int i = 0; i < groupedMenu.Count; i++)
            {
                // groupedMenu[i].Count() gets the amount
                // groupedMenu[i].Key gets the name
                    Console.WriteLine($"{i + 1}: {groupedMenu[i].Count()}x {groupedMenu[i].Key}");
            }
            int userOption;
                while (int.TryParse(Console.ReadLine(), out userOption) == false) 
                {
                    Console.WriteLine("Wrong Input! Please enter a number.");
                }
                int windex = userOption - 1;

            if (windex >= 0 && windex < groupedMenu.Count)
            {
                // 2. Find the NAME of the item they selected (e.g. "Potion")
                string chosenItem = groupedMenu[windex].Key;
                
                // 3. Remove by NAME! .Remove() deletes exactly one copy of that name from the main list.
                userInventory.Remove(chosenItem); 
                
                Console.WriteLine($"One {chosenItem} was removed.");
            }
                }

            break;
        case 4:
            Console.WriteLine("Exit Game");
            isRunning = false;
            break;
    }
}


   

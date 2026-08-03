using System;
using System.Collections.Generic;

List<string> inventory = new List<string>();


   
    Console.WriteLine("Main Menu:\n1. Inventory\n2. Add an Item\n3. Drop an Item\n4. Exit Game");
    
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
            Console.WriteLine("Inventory");
            break;
        case 2:
            Console.WriteLine("Add an Item");
            break;
        case 3:
            Console.WriteLine("Drop an Item");
            break;
        case 4:
            Console.WriteLine("Exit Game");
            break;
    }


   

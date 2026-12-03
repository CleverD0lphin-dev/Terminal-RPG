using System;
using System.Threading;
using System.Collections.Generic;

class MainMenu {
  static void Main() {
    string[] options = {"Start Game", "Controls", "Exit"};
    int selected = 0;
    bool running = true;

    while (running)
    {
        Console.Clear();
        Console.WriteLine("=====Terminal RPG=====");
        Console.WriteLine("");

        for (int i = 0; i < options.Length; i++)
        {
            string arrow = (i == selected) ? "->" : "  ";
            Console.WriteLine($"{arrow}{options[i]}");
        }

        ConsoleKey key = Console.ReadKey(true).Key;

        if (key == ConsoleKey.UpArrow)
        {
            selected = (selected - 1 + options.Length) % options.Length;
        }
        else if (key == ConsoleKey.DownArrow)
        {
            selected = (selected + 1) % options.Length;
        }
        else if (key == ConsoleKey.Enter)
        {
            Console.Clear();
            switch (selected)
            {
                case 0:
                    Console.WriteLine("Game is Loading. Press the Enter key to stop loading!");
                    
                    Thread.Sleep(1000);

                    Console.Clear();

                    Console.WriteLine("Game has Loaded");

                    Thread.Sleep(500);

                    Console.Clear();

                    Thread.Sleep(4000);


                    List<string> dialogue = new List<string>()
                    {
                        @"???:
                        
...........?",
                        @"???: 
                        
Hello there!",
                        @"???: 
                        
I have been waiting for you.",
                        @"???: 
                        
Welcome to the world of Porun!",
                        @"???
                        
Right now you are located in the Skuma Hospital.",
                        @"???
                        
The capital city of Qvasif",
                        @"???
                        
Oh yeah. You might be asking yourself.",
                        @"???
                        
What has happened to you? Where are you?",
                        @"???
                        
You are in the coma. You colided with one of the monsters here.",
                        @"???
                        
Well, it is time for you to wake up."
                    };

                    foreach (string line in dialogue)
                    {
                        Console.Write(line);
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Thread.Sleep(1000);
                        Console.WriteLine("  ->");
                        Console.ResetColor();


                        while (true)
                        {
                            var keyInfo = Console.ReadKey(true);
                            if (keyInfo.Key == ConsoleKey.Enter)
                            {
                                break;
                            }
                        }


                        Console.Clear();
                    }
                    
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                        if ( keyInfo.Key == ConsoleKey.Enter)
                            {
                                break;
                            }
                    }
                    else
                    {
                        Console.WriteLine("welcome!!");
                    }
                    break;
                case 1:
                    Console.WriteLine("Arrow up is forward, Arrow Down is backwards, Arrow left is left, Arrow right is right, Enter is choose and use! ");
                    Console.ReadKey(true);
                    break;
                case 2:
                running = false;
                break;
            }
        }
    }
    
  }
}
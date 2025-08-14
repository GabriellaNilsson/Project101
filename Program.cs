using Project101.Entities;
using Project101.Logic;
using Project101.Logic_Managers;

namespace Project101
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Kalla på Stats
            //var stats = AllocateStats(40);


            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("=== MAIN MENU ===");
                Console.WriteLine("");
                Console.WriteLine("1. Play (story mode)");
                Console.WriteLine("2. Create character");
                Console.WriteLine("3. Your character");
                Console.WriteLine("4. Lore");
                Console.WriteLine("5. Start battle (mini games)");
                Console.WriteLine("6. Exit");

                Console.WriteLine("\nChoose option from menu");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("=== Play ===\n");
                        Console.WriteLine("Play - Under construction");
                        Console.WriteLine("You have to have created a character to play");
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("=== Character creation ===\n");
                        Character.CreateCharacter();
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("=== Your characters ===\n");
                        Character.DisplayCharacter();
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.Clear();
                        Console.WriteLine("Lore");
                        bool inLoreMenu = true;
                        while (inLoreMenu)
                        {
                            Console.Clear();
                            Console.WriteLine("=== LORE MENU ===");
                            Console.WriteLine("1. Show Companions");
                            Console.WriteLine("2. Show Classes");
                            Console.WriteLine("3. Show Races");
                            Console.WriteLine("4. Create companion");
                            Console.WriteLine("5. Return to Main Menu");

                            Console.Write("\nChoose an option: ");
                            string loreChoice = Console.ReadLine();

                            switch (loreChoice)
                            {
                                case "1":
                                    Console.Clear();
                                    Console.WriteLine("=== Companions ===\n");
                                    Companions.DisplayCompanions();
                                    Console.WriteLine("\nPress any key to return to menu...");
                                    Console.ReadKey();
                                    break;

                                case "2":
                                    Console.Clear();
                                    ClassManager.DisplayClasses();
                                    Console.WriteLine("Press any key to return to menu...");
                                    Console.ReadKey();
                                    break;

                                case "3":
                                    Console.Clear();
                                    RaceManager.DisplayRaces();
                                    Console.WriteLine("Press any key to return to menu...");
                                    Console.ReadKey();
                                    break;

                                case "4":
                                    Console.Clear();
                                    Console.WriteLine("=== Companion creation ===\n");
                                    Companions.CreateCompanion();
                                    Console.WriteLine("Press any key to return to menu...");
                                    Console.ReadKey();
                                    break;

                                case "5":
                                    inLoreMenu = false;
                                    break;

                                default:
                                    Console.WriteLine("Invalid choice. Press any key to try again.");
                                    Console.ReadKey();
                                    break;
                            }
                        }
                        break;

                    case "5":
                        Console.Clear();
                        Console.WriteLine("=== Batlle - mini games ===\n");
                        Console.WriteLine("Start battle (p vs p)- Under construction");
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;

                    case "6":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Not valid option");
                        Console.WriteLine("\nPress any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }

        }
    }
}

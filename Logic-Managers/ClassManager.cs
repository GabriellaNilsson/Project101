using Project101.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project101.Logic
{
    public static class ClassManager
    {
        private static List<Classes> Classes = new()
        {
            new Classes(1, "Monk", "monk"),
            new Classes(2, "Rouge", "rouge"),
            new Classes(3, "Sorcerer", "sorcerer"),
            new Classes(4, "Wizard", "wizard"),
            new Classes(5, "Healer/ Cleric", "healer/ cleric"),
            new Classes(6, "Marksman", "marksman"),
            new Classes(7, "Knight", "knight"),
            new Classes(8, "Paladin", "paladin"),
            new Classes(9, "Warlock", "warlock"),
            new Classes(10, "Druid", "druid"),
            new Classes(11, "Bard", "bard"),
            new Classes(12, "Fighter / Warrior", "fighter / warrior"),
            new Classes(13, "Barbarian", "Barbarian"),
            new Classes(14, "Battlemage", "battlemage"),
            new Classes(16, "Mage", "mage"),
        };

        public static List<Classes> GetAllClasses()
        {
            return Classes;
        }

        public static Classes? GetClassByName(string name)
        {
            return Classes.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public static void DisplayClasses()
        {
            Console.WriteLine("=== Available Classes ===\n");

            for (int i = 0; i < Classes.Count; i++)
            {
                var charClass = Classes[i];
                Console.WriteLine($"{i + 1,2}. {charClass.Name,-20}  Description: {charClass.Description}");
            }

            Console.WriteLine(); 
        }
    }
}

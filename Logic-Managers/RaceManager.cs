using Project101.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project101.Logic
{
    public static class RaceManager
    {
        private static List<Race> Races = new()
        {
            new Race(1, "Human", "human"),
            new Race(2, "High Elf", "high elf"),
            new Race(3, "Half high-elf", "half-high elf"),
            new Race(4, "Dark elf", "dark elf"),
            new Race(5, "half dark-elf", "half dark-elf"),
            new Race(6, "Wood elf", "wood elf"),
            new Race(7, "Wood half-elf", "wood half-elf"),
            new Race(8, "Snow/ nordic elf", "Snow/ nordic elf"),
            new Race(9, "Snow/ nordic half-elf", "snow/ nordic half-elf"),
            new Race(10, "Dwarf", "dwarf"),
            new Race(11, "Half dwarf", "half dwarf"),
            new Race(12, "Orc", "orc"),
            new Race(13, "Half orc", "half orc"),
            new Race(14, "Goblin", "goblin"),
            new Race(15, "Halfling", "halfling"),
            new Race(16, "Cat folk", "cat folk"),
            new Race(17, "Lizard folk", "lizard folk")
        };

        public static List<Race> GetAllRaces()
        {
            return Races;
        }

        public static Race? GetRaceByName(string name)
        {
            return Races.FirstOrDefault(r => r.RaceName.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public static void DisplayRaces()
        {
            Console.WriteLine("=== Available Races ===\n");

            for (int i = 0; i < Races.Count; i++)
            {
                var race = Races[i];
                Console.WriteLine($"{i + 1,2}. {race.RaceName,-20}  Description: {race.Description}");
            }

            Console.WriteLine(); 
        }

    }
}

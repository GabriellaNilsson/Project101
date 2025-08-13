using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project101.Entities
{
    public class Stats
    {
        public int Id { get; set; }
        public int BaseHealth { get; set; } = 100;
        public int Mana { get; set; }
        public int Stamina { get; set; }
        
        public int Speed { get; set; }
        
        public int Strength { get; set; }
        public int Perception { get; set; }
        public int Endurance { get; set; }
        public int Charisma { get; set; }
        public int Intelligence { get; set; }
        public int Agility { get; set; }
        public int Luck { get; set; }


        public Stats(int id, int bseHealth, int mana, int stamina, int speed, int str, int per, int end, int chr,  int int_, int agi, int luck) 
        { 
            Id = id;
            BaseHealth = bseHealth;
            Mana = mana;
            Stamina = stamina;
            Speed = speed;
            Strength = str;
            Perception = per;
            Endurance = end;
            Charisma = chr;
            Intelligence = int_;
            Agility = agi;
            Luck = luck;
        }

        //public static Stats AllocateStats(int maxPoints)
        //{
        //    var stats = new Stats();
        //    int remaining = maxPoints;

        //    Console.WriteLine($"You have {maxPoints} points left");

        //    remaining = Allocate("Strength", stats, s => stats.Strength = s, remaining);
        //    remaining = Allocate("Perception", stats, s => stats.Perception = s, remaining);
        //    remaining = Allocate("Endurance", stats, s => stats.Endurance = s, remaining);
        //    remaining = Allocate("Charisma", stats, s => stats.Charisma = s, remaining);
        //    remaining = Allocate("Intelligence", stats, s => stats.Intelligence = s, remaining);
        //    remaining = Allocate("Agility", stats, s => stats.Agility = s, remaining);
        //    remaining = Allocate("Luck", stats, s => stats.Luck = s, remaining);

        //    Console.WriteLine("Dina slutgiltiga attribut:");
        //    Console.WriteLine($"STR: {stats.Strength}, PER: {stats.Perception}, END: {stats.Endurance}, CHA: {stats.Charisma}, INT: {stats.Intelligence}, AGI: {stats.Agility}, LUC: {stats.Luck}");

        //    return stats;
        //}

        //private static int Allocate(string statName, Stats stats, Action<int> assign, int remaining)
        //{
        //    int value;
        //    while (true)
        //    {
        //        Console.Write($"{statName} (poäng kvar: {remaining}): ");
        //        if (int.TryParse(Console.ReadLine(), out value) && value >= 0 && value <= remaining)
        //        {
        //            assign(value);
        //            return remaining - value;
        //        }
        //        Console.WriteLine("Ogiltigt värde, försök igen.");
        //    }
        //}
    }
}

using Project101.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace Project101.Entities
{
    public class Character
    {
        public int Id { get; set; }
        public string CharacterName { get; set; }
        public Race Race { get; set; }
        public Classes Class { get; set; }
        //public Stats Stats { get; set; } 
        //public List<Item> Inventory { get; set; } = new();

        //public int TotalHealth => Class.BaseHealth + Race.StrengthModifier * 2;
        //public int TotalMana => Class.Mana + Race.IntelligenceModifier * 2;

        public static List<Character> AllCharacters{ get; } = new List<Character>();

        public Character(int id, string characterName, Race race, Classes characterClass/*, Stats stats*/)
        {
            Id = id;
            CharacterName = characterName;
            Race = race;
            Class = characterClass;
            //Stats = stats;
        }

        public void ShowStats()
        {
            Console.WriteLine($"Name: {CharacterName}");
            Console.WriteLine($"Race: {Race.RaceName}");
            Console.WriteLine($"Class: {Class.Name}");
            //Console.WriteLine($"SpecialAbility: {Class.SpecialAbility}");
        }

        public static void CreateCharacter()
        {
            Console.Clear();
            Console.WriteLine("=== Character Creation ===\n");

            Console.WriteLine("Choose name: ");
            string name = Console.ReadLine();

            Console.WriteLine("\nChoose Race: ");
            RaceManager.DisplayRaces();
            Console.Write("Enter number: ");
            int raceChoice = int.Parse(Console.ReadLine());
            var selectedRace = RaceManager.GetAllRaces()[raceChoice - 1];

            Console.WriteLine("\nChoose class: ");
            ClassManager.DisplayClasses();
            Console.Write("Enter number: ");
            int classChoice = int.Parse(Console.ReadLine());
            var selectedClass = ClassManager.GetAllClasses()[classChoice - 1];

            //Console.WriteLine("\nChoose stats: ");

            var character = new Character(AllCharacters.Count + 1, name, selectedRace, selectedClass);
            AllCharacters.Add(character);

            string savePath = $"{name}.json";
            character.SaveCharacter(savePath);

            try
            {
                character.SaveCharacter(savePath);
                Console.WriteLine($"\nCharacter successfully saved!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nFailed to save character: {ex.Message}");
            }

        }

        public void SaveCharacter(string filePath)
        {
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public static void DisplayCharacter()
        {
            if (AllCharacters.Count == 0)
            {
                Console.WriteLine("No characters created yet.\n");
                return;
            }

            Console.WriteLine("=== Characters ===\n");

            for (int i = 0; i < AllCharacters.Count; i++)
            {
                var character = AllCharacters[i];
                Console.WriteLine($"{i + 1,2}. {character.CharacterName,-20}  Race: {character.Race.RaceName,-10}  Class: {character.Class.Name,-10}");
            }

            Console.WriteLine();
        }
    }
}

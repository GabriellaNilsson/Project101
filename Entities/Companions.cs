using Project101.Entities;
using Project101.Logic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class Companions
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Race Race { get; set; }
    public Classes CharacterClass { get; set; }
    public string Description { get; set; }

    public static List<Companions> AllCompanions { get; } = new List<Companions>();

    public Companions(int id, string name, Race race, Classes characterClass, string desc)
    {
        Id = id;
        Name = name;
        Race = race;
        CharacterClass = characterClass;
        Description = desc;
    }

    public static void CreateCompanion()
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

        Console.WriteLine("\nDescribe companion: ");
        string descriptionText = Console.ReadLine();

        var character = new Companions(AllCompanions.Count + 1, name, selectedRace, selectedClass, descriptionText);
        AllCompanions.Add(character);

        string savePath = $"{name}.json";
        try
        {
            character.SaveCompanion(savePath);
            Console.WriteLine($"\nCharacter successfully saved!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nFailed to save character: {ex.Message}");
        }
    }

    public void SaveCompanion(string filePath)
    {
        string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

    public static void DisplayCompanions()
    {
        if (AllCompanions.Count == 0)
        {
            Console.WriteLine("No companions created yet.\n");
            return;
        }

        Console.WriteLine("=== Companions ===\n");

        for (int i = 0; i < AllCompanions.Count; i++)
        {
            var companion = AllCompanions[i];
            Console.WriteLine($"{i + 1,2}. {companion.Name,-20}  Race: {companion.Race.RaceName,-10}  Class: {companion.CharacterClass.Name,-10}  Description: {companion.Description}");
        }

        Console.WriteLine();
    }
}

    


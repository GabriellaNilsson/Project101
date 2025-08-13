using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project101.Entities
{
    public class Companions
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Race Race { get; set; }
        public Classes CharacterClass { get; set; }

        public Companions(int id, string name, string desc, Race race, Classes characterClass ) 
        { 
            Id = id;
            Name = name;
            Description = desc;
            Race = race;
            CharacterClass = characterClass;
        }
    }
}

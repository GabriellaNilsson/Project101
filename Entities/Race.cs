using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project101.Entities
{
    public class Race
    {
        public int Id { get; set; }
        public string RaceName { get; set; }
        public string Description { get; set; }
        
        //public int StrengthModifier { get; set; }
        //public int IntelligenceModifier { get; set; }

        public Race(int id, string raceName, string desc /*int strMod, int intMod*/)
        {
            Id = id;
            RaceName = raceName;
            Description = desc;
            //StrengthModifier = strMod;
            //IntelligenceModifier = intMod;
        }
    }
}

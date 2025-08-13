using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project101.Entities
{
    public class Classes
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //public string SpecialAbility { get; set; }
        public string Description { get; set; }

        public Classes(int id, string name, /*string specialAbility,*/ string desc)
        { 
            Id = id;
            Name = name;
            //SpecialAbility = specialAbility;
            Description = desc;
        }
    }
}

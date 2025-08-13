using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project101.Entities
{
   
    public class Item
    {
        public int Id { get; set; } 
        public string ItemName { get; set; }
        public string Effect { get; set; }

        public Item(int id, string itemName, string effect) 
        { 
            Id = id;
            ItemName = itemName;
            Effect = effect;
        }
    }
}

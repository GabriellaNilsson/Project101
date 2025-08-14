using Project101.Entities;
using Project101.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project101.Logic_Managers
{
    public static class CompanionManager
    {
        private static List<Companions> Companions = new()
        {
            //new Companions(1, "Bob", "bob", ),

        };

        public static List<Companions> GetAllCompanions()
        {
            return Companions;
        }

        public static Companions? GetCompanionByName(string name)
        {
            return Companions.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public static void DeleteCompanion()
        {

        }

        public static void EditCompanion()
        {

        }
    }
}

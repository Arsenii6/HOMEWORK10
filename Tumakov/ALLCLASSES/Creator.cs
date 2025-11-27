using Buildings;
using System.Collections;

namespace Creators
{
    public class Creator
    {
        private static Hashtable buildings = new Hashtable();
        private Creator() { }
        public static Building CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building building = new Building(height, floors, apartments, entrances);
            buildings.Add(building.Id, building);
            return building;
        }
        public static Building CreateBuild(long id, double height, int floors, int apartments, int entrances)
        {
            Building building = new Building(id, height, floors, apartments, entrances);
            buildings.Add(building.Id, building);
            return building;
        }
        public static void RemoveBuilding(long id)
        {
            if (buildings.ContainsKey(id))
            {
                buildings.Remove(id);
            }
        }
        public static int GetBuildingsCount()
        {
            return buildings.Count;
        }
        public static void DisplayAllBuildings()
        {
            Console.WriteLine("\n=== ВСЕ ЗДАНИЯ В БАЗЕ ===");
            if (buildings.Count == 0)
            {
                Console.WriteLine("Зданий нет в базе данных");
                return;
            }

            foreach (DictionaryEntry entry in buildings)
            {
                Building building = (Building)entry.Value;
                building.PrintInfo();
                Console.WriteLine();
            }
        }
    }
}

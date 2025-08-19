using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Defines all universe data
    /// </summary>
    [CreateAssetMenu(fileName = "UniverseData", menuName = "TcgEngine/UniverseData", order = 0)]

    public class UniverseData : ScriptableObject
    {
        public string id;

        public string title;
        public Sprite icon;
        public string desc;

        public static List<UniverseData> universe_list = new List<UniverseData>();

        public static void Load(string folder = "")
        {
            if (universe_list.Count == 0)
                universe_list.AddRange(Resources.LoadAll<UniverseData>(folder));
        }

        public string GetTitle()
        {
            return title;
        }

        public string GetDesc()
        {
            return desc;
        }

        public static List<UniverseData> GetAll()
        {
            return universe_list;
        }

        public static UniverseData Get(string id)
        {
            foreach (UniverseData universe in GetAll())
            {
                if (universe.id == id)
                    return universe;
            }
            return null;
        }

    }
}
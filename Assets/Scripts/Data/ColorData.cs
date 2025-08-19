using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Defines all factions data
    /// </summary>
    
    [CreateAssetMenu(fileName = "ColorData", menuName = "TcgEngine/ColorData", order = 1)]
    public class ColorData : ScriptableObject
    {
        public string id;
        public string title;
        public Sprite icon;
        public Color color;

        public static List<ColorData> color_list = new List<ColorData>();

        public static void Load(string folder = "")
        {
            if (color_list.Count == 0)
                color_list.AddRange(Resources.LoadAll<ColorData>(folder));
        }

        public static ColorData Get(string id)
        {
            foreach (ColorData color in GetAll())
            {
                if (color.id == id)
                    return color;
            }
            return null;
        }

        public static List<ColorData> GetAll()
        {
            return color_list;
        }
    }
}
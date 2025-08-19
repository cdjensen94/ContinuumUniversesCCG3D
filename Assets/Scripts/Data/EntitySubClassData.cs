using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Defines all card data
    /// </summary>

    [CreateAssetMenu(fileName = "card", menuName = "TcgEngine/EntitySubClassData", order = 5)]
    public class EntitySubClassData : ScriptableObject
    {
        public string id;

        [Header("Display")]
        public string title;
        [Header("Description")]
        [TextArea(1, 5)]
        public string desc;

        public static List<EntitySubClassData> entitysubclass_list = new List<EntitySubClassData>();                              //Faster access in loops

        public static void Load(string folder = "")
        {
            if (entitysubclass_list.Count == 0)
            {
                entitysubclass_list.AddRange(Resources.LoadAll<EntitySubClassData>(folder));
            }
        }
		public static List<EntitySubClassData> GetAll()
		{
			return entitysubclass_list;
		}

		public string GetTitle()
		{
			return title;
		}

		public string GetDesc()
		{
			return desc;
		}
	}
}
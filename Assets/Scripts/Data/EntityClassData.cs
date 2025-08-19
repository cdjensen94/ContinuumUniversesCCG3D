using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Defines all card data
    /// </summary>

    [CreateAssetMenu(fileName = "card", menuName = "TcgEngine/EntityClassData", order = 5)]
	public class EntityClassData : ScriptableObject
	{
		public string id;
		public string title;
		public Sprite icon;
		public Color color;

		public static List<EntityClassData> EntityClass_list = new List<EntityClassData>();

		public static void Load(string folder = "")
		{
			if (EntityClass_list.Count == 0)
				EntityClass_list.AddRange(Resources.LoadAll<EntityClassData>(folder));
		}

		public static EntityClassData Get(string id)
		{
			foreach (EntityClassData EntityClass in GetAll())
			{
				if (EntityClass.id == id)
					return EntityClass;
			}
			return null;
		}

		public static List<EntityClassData> GetAll()
		{
			return EntityClass_list;
		}
	}
}